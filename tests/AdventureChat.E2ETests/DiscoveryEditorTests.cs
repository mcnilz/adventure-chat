using Microsoft.Playwright;
using NUnit.Framework;

namespace AdventureChat.E2ETests;

public class DiscoveryEditorTests
{
    [Test]
    public async Task SecondWorldCanAuthorAndPreviewADiscoveryWithoutTeachingTheLiveGame()
    {
        await using var server = new TestServerFixture(authoring: true, multipleWorlds: true);
        await server.StartAsync();
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Headless = true });
        var editor = await browser.NewPageAsync(new() { ViewportSize = new() { Width = 1500, Height = 940 } });
        await editor.GotoAsync(server.BaseUrl + "/editor.html?worldId=other");
        await Assertions.Expect(editor.Locator("#input-id")).ToHaveValueAsync("garden");
        await Assertions.Expect(editor.Locator("#room-details")).ToBeHiddenAsync();
        await editor.SelectOptionAsync("#world-format", "1.19.0");
        await editor.GetByRole(AriaRole.Button, new() { Name = "Bilddetail anlegen" }).ClickAsync();
        const string first = "Der Efeu verdeckt einen Stern.";
        const string known = "Ich erkenne den Gartenstern wieder.";
        await editor.GetByLabel("Bilddetailname").FillAsync("Efeu");
        await editor.GetByLabel("Bilddetail X").FillAsync("150");
        await editor.GetByLabel("Bilddetail Y").FillAsync("284");
        await editor.GetByLabel("Beschreibung", new() { Exact = true }).FillAsync(first);
        await editor.GetByLabel("Erkenntnis festhalten").CheckAsync();
        await editor.GetByLabel("Erkenntnis-ID").FillAsync("gartenstern");
        var followUp = editor.GetByLabel("Folgetext");
        await followUp.FillAsync(first);
        await editor.ClickAsync("#btn-validate");
        await Assertions.Expect(editor.Locator("#room-details [role=alert]")).ToContainTextAsync("unterscheiden");
        await followUp.FillAsync(known);
        await editor.ClickAsync("#btn-validate");
        await Assertions.Expect(editor.Locator("#status-banner")).ToContainTextAsync("Validierung erfolgreich");
        await editor.ClickAsync("#btn-save");
        await Assertions.Expect(editor.Locator("#status-banner")).ToContainTextAsync("erfolgreich atomar gespeichert");
        await editor.ReloadAsync();
        await Assertions.Expect(editor.Locator("#world-format")).ToHaveValueAsync("1.19.0");
        await Assertions.Expect(editor.GetByLabel("Erkenntnis-ID")).ToHaveValueAsync("gartenstern");
        await Assertions.Expect(followUp).ToHaveValueAsync(known);

        var player = await browser.NewPageAsync();
        await player.GotoAsync(server.BaseUrl);
        await player.SelectOptionAsync("#world-select", "other");
        await player.ClickAsync("#world-enter");
        await player.WaitForFunctionAsync("() => window.__ADVENTURE_GAME__?.connectionStatus === 'connected'");
        await StartPreview(editor);
        await InspectPreview(editor, first);
        await InspectPreview(editor, known);
        // Walk across the detail before intentionally examining it.
        await DynamicNavigationTests.ClickCanvas(player, 225, 300);
        await player.WaitForFunctionAsync("() => window.__ADVENTURE_GAME__.character.position.x > 210");
        await ReferenceWorkshopTests.Verb(player, "Schau an", (166, 300));
        await player.WaitForFunctionAsync("text => window.__ADVENTURE_GAME__.character.speechBubble?.text === text", first);
        await editor.ClickAsync("#btn-toggle-mode");
        await StartPreview(editor);
        await InspectPreview(editor, first);
    }

    private static async Task StartPreview(IPage editor)
    {
        await editor.RunAndWaitForResponseAsync(() => editor.ClickAsync("#btn-toggle-mode"),
            response => response.Url.Contains("/preview-snapshot") && response.Ok);
        await editor.SelectOptionAsync("#preview-verb", "look");
    }

    private static async Task InspectPreview(IPage editor, string expected)
    {
        await DynamicNavigationTests.ClickCanvas(editor, 166, 300);
        await Assertions.Expect(editor.Locator("#preview-result")).ToHaveTextAsync(expected);
    }
}
