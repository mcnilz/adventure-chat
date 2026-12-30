using Microsoft.Playwright;
using NUnit.Framework;
using static AdventureChat.E2ETests.ObjectTransitionTests;

namespace AdventureChat.E2ETests;

public class TransitionFramesEditorTests
{
    [Test]
    public async Task ReorderedFramesSurviveReloadAndAnimateOnlyInTheEditorsPreview()
    {
        await using var server = DynamicNavigationTests.CreateServer();
        await server.StartAsync();
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Headless = true });
        var editor = await OpenEditor(browser, server.BaseUrl, "navigation");
        await editor.SelectOptionAsync("#object-list", "chair");
        await AddSequence(editor);
        const string alternate = "assets/images/background.png";
        await editor.GetByLabel("Übergang 1 Bild 2 PNG").FillAsync(alternate);
        await editor.GetByLabel("Übergang 1 Bild 2 Dauer (ms)").FillAsync("1500");
        await editor.GetByRole(AriaRole.Button, new() { Name = "Übergang 1 Bild 2 nach oben" }).ClickAsync();
        await SaveAndReload(editor);
        await editor.SelectOptionAsync("#object-list", "chair");
        await Assertions.Expect(editor.GetByLabel("Übergang 1 Bild 1 PNG")).ToHaveValueAsync(alternate);
        await Assertions.Expect(editor.GetByLabel("Übergang 1 Bild 1 Dauer (ms)")).ToHaveValueAsync("1500");
        await Assertions.Expect(editor.GetByLabel("Übergang 1 Bild 2 PNG")).ToHaveValueAsync("assets/images/table.png");
        await Assertions.Expect(editor.GetByText("Bildfolge · 1800 / 5000 ms · danach Zielzustand")).ToBeVisibleAsync();

        var live = await browser.NewPageAsync();
        await live.GotoAsync(server.BaseUrl);
        await live.ClickAsync("#world-enter");
        await ChairAt(live, 150);
        await editor.RunAndWaitForResponseAsync(() => editor.ClickAsync("#btn-toggle-mode"),
            response => response.Url.Contains("/preview-snapshot") && response.Ok);
        await ChairAt(editor, 150);
        await editor.SelectOptionAsync("#preview-verb", "pull");
        await DynamicNavigationTests.ClickCanvas(editor, 155, 197);
        await Assertions.Expect(editor.Locator("#preview-result")).ToHaveTextAsync("Aktion ausgeführt.");
        // The intermediate image deliberately has none of the red chair pixels.
        await ChairAt(editor, -1);
        await ChairAt(editor, 200);
        await ChairAt(live, 150);
    }

    [Test]
    public async Task AttachAThreeColumnActorSheetToTheStationaryWorkshopSwitch()
    {
        await using var server = ReferenceWorkshopTests.CreateReferenceCopy();
        await server.StartAsync();
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Headless = true });
        var editor = await OpenEditor(browser, server.BaseUrl, "reference");
        await editor.SelectOptionAsync("#room-select", "workshop");
        await editor.SelectOptionAsync("#object-list", "switch");
        await AddSequence(editor);
        await editor.GetByRole(AriaRole.Button, new() { Name = "Übergang 1 Bild hinzufügen" }).ClickAsync();
        await editor.GetByRole(AriaRole.Button, new() { Name = "Übergang 1 Figuren-PNG hinzufügen" }).ClickAsync();
        var actor = editor.GetByLabel("Übergang 1 Figuren-ID 1");
        var sheet = editor.GetByLabel("Übergang 1 Figuren-PNG 1");
        const string image = "assets/images/workshop-mara-gesture.png";
        await actor.FillAsync("mara");
        await sheet.FillAsync(image);
        await SaveAndReload(editor);
        await editor.SelectOptionAsync("#room-select", "workshop");
        await editor.SelectOptionAsync("#object-list", "switch");
        await Assertions.Expect(actor).ToHaveValueAsync("mara");
        await Assertions.Expect(sheet).ToHaveValueAsync(image);
        await Assertions.Expect(editor.GetByLabel("Übergang 1 Bild 3 PNG")).ToHaveValueAsync("assets/images/v2-workshop-switch-on.png");
    }

    private static async Task<IPage> OpenEditor(IBrowser browser, string url, string id)
    {
        var editor = await browser.NewPageAsync(new() { ViewportSize = new() { Width = 1500, Height = 940 } });
        await editor.GotoAsync(url + "/editor.html?worldId=" + id);
        return editor;
    }

    private static async Task AddSequence(IPage editor)
    {
        await editor.GetByRole(AriaRole.Button, new() { Name = "Übergang hinzufügen", Exact = true }).ClickAsync();
        var sequence = editor.GetByLabel("Übergang 1 mit Bildfolge");
        await Assertions.Expect(sequence).ToHaveCountAsync(0);
        await editor.SelectOptionAsync("#world-format", "1.24.0");
        await sequence.CheckAsync();
    }

    private static async Task SaveAndReload(IPage editor)
    {
        await editor.ClickAsync("#btn-validate");
        await Assertions.Expect(editor.Locator("#status-banner")).ToContainTextAsync("Validierung erfolgreich");
        await editor.ClickAsync("#btn-save");
        await Assertions.Expect(editor.Locator("#status-banner"))
            .ToContainTextAsync("erfolgreich atomar gespeichert", new() { Timeout = 30000 });
        await editor.ReloadAsync();
        await Assertions.Expect(editor.Locator("#world-format")).ToHaveValueAsync("1.24.0");
    }
}
