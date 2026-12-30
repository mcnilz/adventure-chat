using Microsoft.Playwright;
using NUnit.Framework;

namespace AdventureChat.E2ETests;

public class RequirementEditorTests
{
    [Test]
    public async Task AuthorConditionsAndUseAnAlternativeInAnIsolatedPreview()
    {
        await using var server = new TestServerFixture(authoring: true, externalWorld: true);
        var root = server.CopyFixtureWorld("interactions");
        var manifest = Path.Combine(root, "world.yaml");
        File.WriteAllText(manifest, File.ReadAllText(manifest).Replace("1.6.0", "1.19.0"));
        var hall = Path.Combine(root, "rooms", "hall.yaml");
        const string item = "inventoryItem: { id: token, name: Marke, description: Messingmarke, image: assets/images/table.png }";
        File.WriteAllText(hall, File.ReadAllText(hall).Replace("{ id: on, name:", "{ id: on, " + item + ", name:") + """

            details:
              - { name: Pfeil, x: 150, y: 120, width: 40, height: 40, description: Nach links!, discovery: { id: arrow, knownDescription: Der bekannte Pfeil. } }
            """);
        await server.StartAsync();
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Headless = true });
        var editor = await browser.NewPageAsync(new() { ViewportSize = new() { Width = 1500, Height = 940 } });
        await editor.GotoAsync(server.BaseUrl + "/editor.html?worldId=interactions");
        await editor.SelectOptionAsync("#object-list", "switch");
        var add = editor.GetByRole(AriaRole.Button, new() { Name = "Voraussetzung hinzufügen" });
        await Assertions.Expect(add).ToHaveCountAsync(0);
        await editor.SelectOptionAsync("#world-format", "1.20.0");
        await editor.GetByLabel("Erkenntnis-ID bei Erfolg").FillAsync("power");
        await editor.GetByLabel("Erkenntnis-ID bei Erfolg").BlurAsync();
        await editor.SelectOptionAsync("#object-list", "chair");
        const string firstHint = "Schalte zuerst den Strom an.";
        const string secondHint = "Suche die Richtung.";
        await AddGroup(1, firstHint, "discovery:power");
        await AddGroup(2, secondHint, "discovery:arrow");
        await AddGroup(3, "Schließe das Tor oder finde die Marke.", "next/gate");
        await editor.GetByLabel("Erforderlicher Zustand 3.1").SelectOptionAsync("closed");
        await editor.GetByRole(AriaRole.Button, new() { Name = "Alternative für Gruppe 3 hinzufügen" }).ClickAsync();
        await editor.GetByLabel("Möglichkeit 3.2").SelectOptionAsync("item:token");
        await editor.ClickAsync("#btn-validate");
        await Assertions.Expect(editor.Locator("#status-banner")).ToContainTextAsync("Validierung erfolgreich");
        await editor.ClickAsync("#btn-save");
        await Assertions.Expect(editor.Locator("#status-banner")).ToContainTextAsync("erfolgreich atomar gespeichert");
        await editor.ReloadAsync();
        await editor.SelectOptionAsync("#object-list", "chair");
        await Assertions.Expect(editor.Locator("#world-format")).ToHaveValueAsync("1.20.0");
        await Assertions.Expect(editor.GetByLabel("Möglichkeit 3.1")).ToHaveValueAsync("next/gate");
        await Assertions.Expect(editor.GetByLabel("Möglichkeit 3.2")).ToHaveValueAsync("item:token");

        var player = await browser.NewPageAsync();
        await player.GotoAsync(server.BaseUrl);
        await player.ClickAsync("#world-enter");
        await player.WaitForFunctionAsync("() => window.__ADVENTURE_GAME__?.connectionStatus === 'connected'");
        await editor.RunAndWaitForResponseAsync(() => editor.ClickAsync("#btn-toggle-mode"),
            response => response.Url.Contains("/preview-snapshot") && response.Ok);
        await Preview("pull", 230, 230, firstHint);
        await Preview("use", 370, 220, "Aktion ausgeführt.");
        await Preview("pull", 230, 230, secondHint);
        await Preview("look", 170, 140, "Nach links!");
        // The switch opened the gate, so only the token can satisfy the last group.
        await Preview("pull", 230, 230, "Aktion ausgeführt.");
        await Preview("look", 300, 230, "Zurückgeschoben");
        await ReferenceWorkshopTests.Verb(player, "Ziehe", (230, 230));
        await player.WaitForFunctionAsync("hint => window.__ADVENTURE_GAME__.character.speechBubble?.text === hint", firstHint);

        async Task AddGroup(int number, string hint, string target)
        {
            await add.ClickAsync();
            var field = editor.GetByLabel($"Hinweis {number}", new() { Exact = true });
            await field.FillAsync(hint);
            await field.BlurAsync();
            await editor.GetByLabel($"Möglichkeit {number}.1").SelectOptionAsync(target);
        }

        async Task Preview(string verb, int x, int y, string expected)
        {
            await editor.SelectOptionAsync("#preview-verb", verb);
            await DynamicNavigationTests.ClickCanvas(editor, x, y);
            await Assertions.Expect(editor.Locator("#preview-result")).ToHaveTextAsync(expected);
        }
    }
}
