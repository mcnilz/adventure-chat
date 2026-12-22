using Microsoft.Playwright;
using NUnit.Framework;
using static AdventureChat.E2ETests.ReferenceWorkshopTests;

namespace AdventureChat.E2ETests;

public class InventoryEditorTests
{
    [Test]
    public async Task PreviewInspectionAndHandingWaxToKnut()
    {
        await using var server = CreateReferenceCopy();
        var path = Path.Combine(server.TempRoot, "world", "rooms", "harbour.yaml");
        File.WriteAllText(path, File.ReadAllText(path).Replace("initialState: idle", "initialState: wax-ready"));
        await server.StartAsync();
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Headless = true });
        var editor = await browser.NewPageAsync(new() { ViewportSize = new() { Width = 1500, Height = 940 } });
        await editor.GotoAsync(server.BaseUrl + "/editor.html?worldId=reference");
        await editor.SelectOptionAsync("#room-select", "harbour");
        await editor.SelectOptionAsync("#object-list", "foghorn");
        await editor.GetByLabel("Aktion bearbeiten", new() { Exact = true }).SelectOptionAsync("2");
        await Assertions.Expect(editor.GetByLabel("Übergabe an")).ToHaveValueAsync("knut");
        await editor.RunAndWaitForResponseAsync(() => editor.ClickAsync("#btn-toggle-mode"),
            response => response.Url.Contains("/preview-snapshot") && response.Ok);
        await Preview(editor, "look", 320, 145);
        await Assertions.Expect(editor.Locator("#preview-result")).ToContainTextAsync("Rennboote");
        await Preview(editor, "give:wax", 224, 233);
        await Assertions.Expect(editor.Locator("#preview-verb")).Not.ToContainTextAsync("Bienenwachs", new() { Timeout = 12000 });
        await Preview(editor, "look", 578, 218);
        await Assertions.Expect(editor.Locator("#preview-result")).ToContainTextAsync("Wachs sitzt fest");
    }

    [Test]
    public async Task EditAndPreviewTheSharedHookWithoutTakingItOutOfTheLiveGame()
    {
        await using var server = CreateReferenceCopy();
        await server.StartAsync();
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Headless = true });
        var editor = await browser.NewPageAsync(new() { ViewportSize = new() { Width = 1500, Height = 940 } });
        await editor.GotoAsync(server.BaseUrl + "/editor.html?worldId=reference");
        await editor.SelectOptionAsync("#room-select", "workshop");
        await editor.SelectOptionAsync("#object-list", "boat-hook");
        await editor.GetByLabel("Zustand ansehen", new() { Exact = true }).SelectOptionAsync("taken");
        var name = editor.GetByLabel("Inventarname", new() { Exact = true });
        await Assertions.Expect(name).ToHaveValueAsync("Bootshaken");
        await name.FillAsync("Enterhaken");
        await name.PressAsync("Tab");
        await editor.ClickAsync("#btn-save");
        await Assertions.Expect(editor.Locator("#status-banner")).ToContainTextAsync("erfolgreich atomar gespeichert", new() { Timeout = 30000 });
        await editor.ReloadAsync();
        await editor.SelectOptionAsync("#room-select", "harbour");
        await editor.SelectOptionAsync("#object-list", "floating-key");
        await Assertions.Expect(editor.GetByLabel("Benötigter Gegenstand")).ToHaveValueAsync("hook");
        await editor.SelectOptionAsync("#room-select", "workshop");
        await editor.SelectOptionAsync("#object-list", "boat-hook");
        await editor.RunAndWaitForResponseAsync(() => editor.ClickAsync("#btn-toggle-mode"),
            response => response.Url.Contains("/preview-snapshot") && response.Ok);
        await Preview(editor, "take", 17, 49);
        await Assertions.Expect(editor.Locator("#preview-verb")).ToContainTextAsync("Enterhaken");
        await editor.SelectOptionAsync("#preview-verb", "look-item:hook");
        await Assertions.Expect(editor.Locator("#preview-result")).ToContainTextAsync("Schlaufe erwischen");
        await editor.RunAndWaitForResponseAsync(() => Preview(editor, "use", SwitchPanel.X, SwitchPanel.Y),
            response => response.Url.Contains("/preview-action") && response.Ok);
        await Preview(editor, "walk", GateOpening.X, GateOpening.Y);
        await Assertions.Expect(editor.Locator("#preview-result")).ToContainTextAsync("Hafen", new() { Timeout = 12000 });
        await Preview(editor, "item:hook", 350, 234);
        await Assertions.Expect(editor.Locator("#preview-verb")).ToContainTextAsync("Messingschlüssel", new() { Timeout = 12000 });
        await Assertions.Expect(editor.Locator("#preview-verb")).Not.ToContainTextAsync("Enterhaken");
        var player = await JoinWorkshop(browser, server.BaseUrl, "bruno");
        await Assertions.Expect(NightRegattaTests.Item(player, "key")).ToHaveCountAsync(0);
        await Verb(player, "Nimm", (17, 49));
        await Assertions.Expect(NightRegattaTests.Item(player, "hook")).ToBeVisibleAsync();
    }

    private static async Task Preview(IPage page, string verb, int x, int y)
    {
        await page.SelectOptionAsync("#preview-verb", verb);
        var canvas = page.Locator("#editor-canvas");
        var bounds = (await canvas.BoundingBoxAsync())!;
        await canvas.ClickAsync(new() { Position = new() { X = x * bounds.Width / 640, Y = y * bounds.Height / 360 } });
    }
}
