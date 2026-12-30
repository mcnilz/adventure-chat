using Microsoft.Playwright;
using NUnit.Framework;

namespace AdventureChat.E2ETests;

public class EditorWorldSelectionTests
{
    [Test]
    public async Task EditorSavesAndReopensThePlayModeForEachWorld()
    {
        await using var server = new TestServerFixture(authoring: true, multipleWorlds: true);
        await server.StartAsync();
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Headless = true });
        var page = await browser.NewPageAsync();
        var format = page.Locator("#world-format");
        var playMode = page.Locator("#world-play-mode");

        foreach (var (world, mode) in new[] { ("other", "solo"), ("reference", "shared") })
        {
            await page.GotoAsync(server.BaseUrl + "/editor.html?worldId=" + world);
            await Assertions.Expect(format).ToHaveValueAsync("1.0.0");
            await Assertions.Expect(playMode).ToBeDisabledAsync();
            await format.SelectOptionAsync("1.18.0");
            await playMode.SelectOptionAsync(mode);
            await Assertions.Expect(page.Locator("#world-format-change")).ToContainTextAsync("Der Spieleinstieg wird mit dem Raum gespeichert.");
            var save = await page.RunAndWaitForResponseAsync(
                () => page.Locator("#btn-save").ClickAsync(),
                response => response.Request.Method == "POST" && response.Url.Contains("/api/editor/rooms/"));
            Assert.That(save.Ok, Is.True, await save.TextAsync());
            await Assertions.Expect(page.Locator("#btn-save")).ToBeEnabledAsync();
            await page.ReloadAsync();
            await Assertions.Expect(format).ToHaveValueAsync("1.18.0");
            await Assertions.Expect(playMode).ToHaveValueAsync(mode);
        }

        var player = await browser.NewPageAsync();
        await player.GotoAsync(server.BaseUrl);
        await Assertions.Expect(player.Locator("#play-mode")).ToHaveValueAsync("shared");
        await player.SelectOptionAsync("#world-select", "other");
        await Assertions.Expect(player.Locator("#play-mode")).ToHaveValueAsync("solo");
        await player.ClickAsync("#world-enter");
        await player.WaitForFunctionAsync("() => window.__ADVENTURE_GAME__?.connectionStatus === 'connected'");
        await page.GotoAsync(server.BaseUrl + "/editor.html?worldId=other");
        await Assertions.Expect(playMode).ToHaveValueAsync("solo");
        var preview = await page.RunAndWaitForResponseAsync(
            () => page.Locator("#btn-toggle-mode").ClickAsync(),
            response => response.Request.Method == "POST" && response.Url.Contains("/api/editor/preview-snapshot?worldId=other"));
        Assert.That(preview.Ok, Is.True, await preview.TextAsync());
        await Assertions.Expect(playMode).ToHaveValueAsync("solo");
        await Assertions.Expect(player.Locator("#world-leave")).ToBeVisibleAsync();
        await page.ClickAsync("#btn-toggle-mode");
        await playMode.SelectOptionAsync("shared");
        await page.ClickAsync("#btn-save");
        await Assertions.Expect(player.Locator(".entrance-notice")).ToContainTextAsync("Die Welt wurde geändert");
        await player.SelectOptionAsync("#world-select", "other");
        await player.SelectOptionAsync("#play-mode", "solo");
        await Assertions.Expect(player.Locator("#solo-entry")).ToHaveValueAsync("new");
    }

    [Test]
    public async Task Editor_SelectedWorld_SaveAndReloadDoesNotChangeOtherWorld()
    {
        await using var server = new TestServerFixture(authoring: true, multipleWorlds: true);
        await server.StartAsync();
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Headless = true });
        var page = await browser.NewPageAsync();
        await page.GotoAsync(server.BaseUrl + "/editor.html");
        await page.Locator("#world-select").SelectOptionAsync("other");
        var editingImage = page.WaitForResponseAsync(r => r.Url.EndsWith("/world-assets/other/images/garden.png") && r.Status == 200);
        await page.Locator("#world-enter").ClickAsync();
        var editingBytes = await (await editingImage).BodyAsync();
        await page.WaitForFunctionAsync("() => window.__ROOM_EDITOR__?.getState().getRoom().id === 'garden'");
        var previewImage = page.WaitForResponseAsync(r => r.Url.EndsWith("/world-assets/other/images/garden.png") && r.Status == 200);
        await page.ClickAsync("#btn-toggle-mode");
        Assert.That(await (await previewImage).BodyAsync(), Is.EqualTo(editingBytes));
        var firstImage = await page.APIRequest.GetAsync(server.BaseUrl + "/world-assets/reference/images/garden.png");
        Assert.That(editingBytes, Is.Not.EqualTo(await firstImage.BodyAsync()));
        await page.ClickAsync("#btn-toggle-mode");
        await page.Locator("#input-name").FillAsync("Nur andere Welt");
        await page.Locator("#btn-save").ClickAsync();
        await page.WaitForFunctionAsync("() => window.__ROOM_EDITOR__?.getState().isDirty() === false");
        await page.ReloadAsync();
        await page.WaitForFunctionAsync("() => window.__ROOM_EDITOR__?.getState().getRoom().name === 'Nur andere Welt'");
        var other = await page.APIRequest.GetAsync(server.BaseUrl + "/api/worlds/other/rooms/garden");
        var first = await page.APIRequest.GetAsync(server.BaseUrl + "/api/worlds/reference/rooms/garden");
        Assert.That(await other.TextAsync(), Does.Contain("Nur andere Welt"));
        Assert.That(await first.TextAsync(), Does.Not.Contain("Nur andere Welt"));
        Assert.That((await page.APIRequest.GetAsync(server.BaseUrl + "/api/editor/rooms?worldId=missing")).Status, Is.EqualTo(404));
    }
}
