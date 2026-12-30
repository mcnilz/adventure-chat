using Microsoft.Playwright;
using NUnit.Framework;

namespace AdventureChat.E2ETests;

public class DocumentEditorTests
{
    [Test]
    public async Task SecondWorldCanSaveReopenAndPrivatelyPreviewAPictureAndMultilineText()
    {
        await using var server = new TestServerFixture(authoring: true, multipleWorlds: true);
        await server.StartAsync();
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Headless = true });
        var editor = await OpenEditor(browser, server.BaseUrl, "other");
        await Assertions.Expect(editor.Locator("#input-id")).ToHaveValueAsync("garden");
        await editor.SelectOptionAsync("#world-format", "1.20.0");
        await editor.GetByRole(AriaRole.Button, new() { Name = "Bilddetail anlegen" }).ClickAsync();
        await editor.GetByLabel("Bilddetailname").FillAsync("Gartenbuch");
        await editor.GetByLabel("Bilddetail X").FillAsync("150");
        await editor.GetByLabel("Bilddetail Y").FillAsync("284");
        await editor.GetByLabel("Beschreibung", new() { Exact = true }).FillAsync("Ein Buch im Efeu.");
        var detail = editor.Locator("#room-details");
        var attach = detail.GetByLabel("Dokument zum Lesen");
        await Assertions.Expect(attach).ToHaveCountAsync(0);
        await editor.SelectOptionAsync("#world-format", "1.21.0");
        await attach.CheckAsync();
        await editor.ClickAsync("#btn-validate");
        await Assertions.Expect(detail.GetByRole(AriaRole.Alert)).ToContainTextAsync("Seite 1");
        const string text = "Lieber Gast,\ngeh zur <Laube>!";
        await detail.GetByLabel("Seiten-PNG 1").FillAsync("assets/images/garden.png");
        await detail.GetByRole(AriaRole.Button, new() { Name = "Seite hinzufügen" }).ClickAsync();
        await detail.GetByLabel("Seitentext 2").FillAsync(text);
        await detail.GetByRole(AriaRole.Button, new() { Name = "Seite 2 nach oben" }).ClickAsync();
        await editor.ClickAsync("#btn-validate");
        await Assertions.Expect(editor.Locator("#status-banner")).ToContainTextAsync("Validierung erfolgreich");
        await SaveAndReload(editor);
        var firstPage = detail.GetByLabel("Seitentext 1");
        await Assertions.Expect(firstPage).ToHaveValueAsync(text);
        await Assertions.Expect(detail.GetByLabel("Seiten-PNG 2")).ToHaveValueAsync("assets/images/garden.png");
        await firstPage.FillAsync("Unveröffentlichter Entwurf");
        await StartPreview(editor);
        await editor.SelectOptionAsync("#preview-verb", "look");
        await DynamicNavigationTests.ClickCanvas(editor, 166, 300);
        var reader = editor.GetByRole(AriaRole.Dialog, new() { Name = "Gartenbuch" });
        await Assertions.Expect(reader).ToContainTextAsync("Unveröffentlichter Entwurf");
        await reader.GetByRole(AriaRole.Button, new() { Name = "Weiter" }).ClickAsync();
        await Assertions.Expect(reader.Locator("img")).ToHaveAttributeAsync("src", "/world-assets/other/images/garden.png");
        await editor.WaitForFunctionAsync("() => document.querySelector('dialog[open] img')?.naturalWidth > 0");

        var player = await browser.NewPageAsync();
        await player.GotoAsync(server.BaseUrl);
        await player.SelectOptionAsync("#world-select", "other");
        await player.ClickAsync("#world-enter");
        await player.WaitForFunctionAsync("() => window.__ADVENTURE_GAME__?.connectionStatus === 'connected'");
        await ReferenceWorkshopTests.Verb(player, "Schau an", (166, 300));
        await Assertions.Expect(player.GetByRole(AriaRole.Dialog, new() { Name = "Gartenbuch" }).Locator("p"))
            .ToHaveTextAsync(text);
    }

    [Test]
    public async Task InventoryDocumentCanBeAuthoredAndReadInPreview()
    {
        await using var server = ReferenceWorkshopTests.CreateReferenceCopy();
        var path = Path.Combine(server.TempRoot, "world", "rooms", "harbour.yaml");
        File.WriteAllText(path, File.ReadAllText(path).Replace("initialState: idle", "initialState: wax-ready"));
        await server.StartAsync();
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Headless = true });
        var editor = await OpenEditor(browser, server.BaseUrl, "reference");
        await editor.SelectOptionAsync("#room-select", "harbour");
        await Assertions.Expect(editor.Locator("#input-id")).ToHaveValueAsync("harbour");
        await editor.SelectOptionAsync("#world-format", "1.21.0");
        await editor.SelectOptionAsync("#object-list", "foghorn");
        await editor.GetByLabel("Zustand ansehen").SelectOptionAsync("wax-ready");
        var inventory = editor.Locator("[data-validation-key=inventory-item]");
        await inventory.GetByLabel("Dokument zum Lesen").CheckAsync();
        const string text = "Anleitung zum Abdichten";
        await inventory.GetByLabel("Seitentext 1").FillAsync(text);
        await SaveAndReload(editor);
        await editor.SelectOptionAsync("#room-select", "harbour");
        await Assertions.Expect(editor.Locator("#input-id")).ToHaveValueAsync("harbour");
        await StartPreview(editor);
        await editor.SelectOptionAsync("#preview-verb", "look-item:wax");
        await Assertions.Expect(editor.GetByRole(AriaRole.Dialog, new() { Name = "Bienenwachs" })).ToContainTextAsync(text);
    }

    private static async Task<IPage> OpenEditor(IBrowser browser, string url, string id)
    {
        var editor = await browser.NewPageAsync(new() { ViewportSize = new() { Width = 1500, Height = 940 } });
        await editor.GotoAsync(url + "/editor.html?worldId=" + id);
        return editor;
    }

    private static async Task SaveAndReload(IPage editor)
    {
        await editor.ClickAsync("#btn-save");
        await Assertions.Expect(editor.Locator("#status-banner"))
            .ToContainTextAsync("erfolgreich atomar gespeichert", new() { Timeout = 30000 });
        await editor.ReloadAsync();
        await Assertions.Expect(editor.Locator("#world-format")).ToHaveValueAsync("1.21.0");
    }

    private static Task StartPreview(IPage editor) => editor.RunAndWaitForResponseAsync(
        () => editor.ClickAsync("#btn-toggle-mode"), response => response.Url.Contains("/preview-snapshot") && response.Ok);
}
