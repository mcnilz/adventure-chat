using System.Text.Json;
using Microsoft.Playwright;
using NUnit.Framework;

namespace AdventureChat.E2ETests;

public class ReferenceTourJourneyTests
{
    private static TestServerFixture CreateServer(string startRoom = "tour-map")
    {
        var server = new TestServerFixture(authoring: true, externalWorld: true);
        var source = Path.GetFullPath(Path.Combine(TestContext.CurrentContext.TestDirectory, "../../../../../worlds/reference"));
        foreach (var file in Directory.GetFiles(source, "*", SearchOption.AllDirectories))
        {
            var target = Path.Combine(server.TempRoot, "world", Path.GetRelativePath(source, file));
            Directory.CreateDirectory(Path.GetDirectoryName(target)!);
            File.Copy(file, target);
        }
        var manifest = Path.Combine(server.TempRoot, "world/world.yaml");
        File.WriteAllText(manifest, File.ReadAllText(manifest).Replace("startRoom: lounge", $"startRoom: {startRoom}"));
        return server;
    }

    private static async Task Walk(IPage page, int x, int y)
    {
        Assert.That(await page.EvaluateAsync<bool>(
            "async p => (await window.__ADVENTURE_GAME__.setTarget(p)).accepted", new { x, y }), Is.True);
        await WaitForFootpoint(page, x, y);
    }

    private static Task WaitForFootpoint(IPage page, int x, int y) =>
        page.WaitForFunctionAsync("p => {const c=window.__ADVENTURE_GAME__.character; return c.state==='idle' && Math.hypot(c.position.x-p.x,c.position.y-p.y)<2}", new { x, y });

    private static async Task RejectWalk(IPage page, int x, int y)
    {
        Assert.That(await page.EvaluateAsync<bool>(
            "async p => (await window.__ADVENTURE_GAME__.setTarget(p)).accepted", new { x, y }), Is.False,
            $"Scenery must block the footpoint at ({x}, {y}).");
    }

    private static Task Capture(IPage page, string name) => page.ScreenshotAsync(new()
    {
        Path = Path.Combine(TestContext.CurrentContext.WorkDirectory, "reference-tour-" + name + ".png")
    });

    private static async Task CaptureWalkableArea(IPage page, string name)
    {
        await page.Keyboard.PressAsync("d");
        await Capture(page, name);
        await page.Keyboard.PressAsync("d");
    }

    [Test]
    public async Task TwoParticipants_WalkChatScrollAndCompleteTheReferenceTour()
    {
        await using var server = CreateServer();
        await server.StartAsync();
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Headless = true });
        var a = await browser.NewPageAsync(new() { ViewportSize = new() { Width = 1280, Height = 800 } });
        var b = await browser.NewPageAsync(new() { ViewportSize = new() { Width = 800, Height = 700 } });
        foreach (var (page, id) in new[] { (a, "mara"), (b, "bruno") })
        {
            await page.GotoAsync(server.BaseUrl);
            await page.WaitForFunctionAsync("!document.querySelector('#world-enter').disabled");
            await page.FillAsync("#player-name", id);
            await page.SelectOptionAsync("#character-select", id);
            await page.ClickAsync("#world-enter");
            await page.WaitForFunctionAsync("window.__ADVENTURE_GAME__?.connectionStatus==='connected'");
        }
        await a.WaitForFunctionAsync("window.__ADVENTURE_GAME__.remotePlayers.size===1");
        await Capture(a, "map-left");
        await CaptureWalkableArea(a, "map-courtyard");
        await Walk(a, 64, 182);
        await RejectWalk(a, 195, 125);
        await Walk(a, 650, 90);
        await Capture(a, "map-middle");
        await Walk(a, 860, 212);
        await CaptureWalkableArea(a, "map-path");
        await Walk(a, 940, 220);
        await Walk(a, 1220, 180);
        await Capture(a, "map-right");
        await CaptureWalkableArea(a, "map-exit");
        // At the right camera boundary x=640; exercise an actual pointer event after scrolling.
        var canvas = a.Locator("#game-canvas");
        var bounds = (await canvas.BoundingBoxAsync())!;
        await canvas.ClickAsync(new() { Position = new() { X = bounds.Width * 460 / 640, Y = bounds.Height * 165 / 360 } });
        await a.WaitForFunctionAsync("Math.hypot(window.__ADVENTURE_GAME__.character.position.x-1100,window.__ADVENTURE_GAME__.character.position.y-165)<2");
        await a.FillAsync("#chat-input", "Auf dem Waldweg");
        await a.ClickAsync("#chat-send");
        await b.WaitForFunctionAsync("[...window.__ADVENTURE_GAME__.remotePlayers.values()][0].speechBubble?.text==='Auf dem Waldweg'");
        await Walk(a, 1220, 180);
        await DynamicNavigationTests.ClickCanvas(a, 638, 198);
        await WaitForRoom(a, "tour-depth");
        await ExitSignTests.ExpectHillPathSigns(a);
        await Walk(a, 320, 140);
        await Walk(a, 370, 140);
        await RejectWalk(a, 325, 108);
        await Capture(a, "depth-back");
        await CaptureWalkableArea(a, "depth-exits");
        await DynamicNavigationTests.ClickCanvas(a, 570, 285);
        await WaitForFootpoint(a, 570, 285);
        await DynamicNavigationTests.ClickCanvas(a, 638, 270);
        await WaitForRoom(a, "tour-combined");
        await WaitForFootpoint(a, 64, 348);
        await ExitSignTests.ExpectPanoramaSign(a, left: true);
        await Capture(a, "panorama-west");
        await DynamicNavigationTests.ClickCanvas(a, 245, 298);
        await WaitForFootpoint(a, 245, 298);
        await RejectWalk(a, 170, 290);
        await RejectWalk(a, 225, 300);
        await RejectWalk(a, 245, 309);
        await Walk(a, 165, 227);
        await Walk(a, 319, 70);
        await RejectWalk(a, 393, 69);
        await RejectWalk(a, 225, 224);
        await Capture(a, "panorama-left");
        await Walk(a, 600, 325);
        await Capture(a, "panorama-middle");
        await Walk(a, 1090, 300);
        await canvas.ClickAsync(new() { Position = new() { X = bounds.Width * (1060 - 640) / 640, Y = bounds.Height * 222 / 360 } });
        await WaitForFootpoint(a, 1060, 222);
        await Walk(a, 922, 73);
        await RejectWalk(a, 960, 209);
        await RejectWalk(a, 1105, 302);
        await RejectWalk(a, 1130, 300);
        await Capture(a, "panorama-right");
        await Walk(a, 165, 227);
        await DynamicNavigationTests.ClickCanvas(a, 2, 348);
        await WaitForRoom(a, "tour-depth");
        await WaitForFootpoint(a, 570, 285);
        await DynamicNavigationTests.ClickCanvas(a, 638, 270);
        await WaitForRoom(a, "tour-combined");
        await Walk(a, 1090, 300);
        await ExitSignTests.ExpectPanoramaSign(a, left: false);
        await Capture(a, "panorama-east");
        await DynamicNavigationTests.ClickCanvas(a, 638, 348);
        await WaitForRoom(a, "coastal-steps");
        await WaitForFootpoint(a, 43, 135);
        await Capture(a, "coastal-steps");
        var lanternPixels = await UpperLanternPixels(a);
        await DynamicNavigationTests.ClickCanvas(a, 100, 128);
        await WaitForFootpoint(a, 100, 128);
        Assert.That(await UpperLanternPixels(a), Is.EqualTo(lanternPixels));
        await Capture(a, "coastal-lantern-occlusion");
        await RejectWalk(a, 102, 144);
        await RejectWalk(a, 298, 200);
        await RejectWalk(a, 500, 273);
        await DynamicNavigationTests.ClickCanvas(a, 260, 222);
        await WaitForFootpoint(a, 260, 222);
        await CaptureWalkableArea(a, "coastal-walkable");
        await DynamicNavigationTests.ClickCanvas(a, 638, 330);
        await WaitForRoom(a, "harbour");
        await DynamicNavigationTests.ClickCanvas(a, 2, 328);
        await WaitForRoom(a, "coastal-steps");
        await WaitForFootpoint(a, 580, 330);
        await Capture(a, "coastal-pier");
        await DynamicNavigationTests.ClickCanvas(a, 2, 135);
        await WaitForRoom(a, "tour-combined");
        await WaitForFootpoint(a, 1218, 344);
        await Walk(a, 165, 227);
        await DynamicNavigationTests.ClickCanvas(a, 2, 348);
        await WaitForRoom(a, "tour-depth");
        await DynamicNavigationTests.ClickCanvas(a, 2, 267);
        await WaitForRoom(a, "tour-map");
        Assert.That(await a.EvaluateAsync<string>("window.__ADVENTURE_GAME__.character.appearance.id"), Is.EqualTo("mara"));
        await a.WaitForFunctionAsync("window.__ADVENTURE_GAME__.remotePlayers.size===1");
        await Walk(a, 180, 310);
        await DynamicNavigationTests.ClickCanvas(a, 180, 358);
        await a.WaitForFunctionAsync("window.__ADVENTURE_GAME__.room.id==='garden'");
    }

    private static Task WaitForRoom(IPage page, string room) =>
        page.WaitForFunctionAsync("id => window.__ADVENTURE_GAME__.room.id === id", room);

    private static Task<int[]> UpperLanternPixels(IPage page) => page.EvaluateAsync<int[]>("""
        () => {
            const canvas = document.querySelector('#game-canvas');
            const x = canvas.width / 640, y = canvas.height / 360;
            return [...canvas.getContext('2d').getImageData(Math.round(97*x), Math.round(115*y),
                Math.round(9*x), Math.round(8*y)).data];
        }
        """);

    [Test]
    public async Task LoungeGardenAndWorkshop_UseVisibleFloorAndBothWorkshopExits()
    {
        await using var server = CreateServer("lounge");
        await server.StartAsync();
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Headless = true });
        var page = await NpcDialogueTests.JoinWorld(browser, server.BaseUrl, "mara");
        await Walk(page, 203, 289);
        await RejectWalk(page, 202, 269);
        await DynamicNavigationTests.ClickCanvas(page, 572, 215);
        await WaitForRoom(page, "garden");
        await Walk(page, 65, 289);
        await Walk(page, 472, 289);
        await DynamicNavigationTests.ClickCanvas(page, 472, 230);
        await WaitForRoom(page, "workshop");
        await Walk(page, 590, 322);
        await RejectWalk(page, 25, 343);
        await RejectWalk(page, 622, 313);
        await ReferenceWorkshopTests.ExpectGate(page, false);
        await ReferenceWorkshopTests.Verb(page, "Benutze", ReferenceWorkshopTests.SwitchPanel);
        await ReferenceWorkshopTests.ExpectGate(page, true);
        await DynamicNavigationTests.ClickCanvas(page, 370, 80);
        await WaitForRoom(page, "harbour");
        await DynamicNavigationTests.ClickCanvas(page, 65, 176);
        await WaitForRoom(page, "workshop");
        await DynamicNavigationTests.ClickCanvas(page, 49, 80);
        await WaitForRoom(page, "garden");
        await DynamicNavigationTests.ClickCanvas(page, 65, 230);
        await WaitForRoom(page, "lounge");
    }

    [Test]
    public async Task Editor_PreservesTourArtAndGeometryThroughSaveReloadAndPreview()
    {
        await using var server = CreateServer();
        await server.StartAsync();
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Headless = true });
        var page = await browser.NewPageAsync();
        await page.GotoAsync(server.BaseUrl + "/editor.html?worldId=reference");
        await page.WaitForFunctionAsync("window.__ROOM_EDITOR__ !== undefined");
        foreach (var (id, x, y) in new[] { ("tour-map", 330, 220), ("tour-depth", 370, 140), ("tour-combined", 165, 227), ("coastal-steps", 260, 222) })
        {
            await page.EvaluateAsync("id=>window.__ROOM_EDITOR__.loadRoom(id)", id);
            var before = await page.EvaluateAsync<string>("JSON.stringify(window.__ROOM_EDITOR__.getState().getRoom())");
            Assert.That(await page.EvaluateAsync<bool>("window.__ROOM_EDITOR__.saveRoom()"), Is.True);
            await page.ReloadAsync();
            await page.WaitForFunctionAsync("window.__ROOM_EDITOR__ !== undefined");
            await page.EvaluateAsync("id=>window.__ROOM_EDITOR__.loadRoom(id)", id);
            Assert.That(await page.EvaluateAsync<string>("JSON.stringify(window.__ROOM_EDITOR__.getState().getRoom())"), Is.EqualTo(before));
            await page.ClickAsync("#btn-toggle-mode");
            var response = page.WaitForResponseAsync(r => r.Url.Contains("/api/editor/preview-path") && r.Request.Method == "POST");
            var canvas = page.Locator("#editor-canvas");
            var bounds = (await canvas.BoundingBoxAsync())!;
            await canvas.ClickAsync(new() { Position = new() { X = bounds.Width * x / 640, Y = bounds.Height * y / 360 } });
            var pathResponse = await response;
            Assert.That(pathResponse.Ok, Is.True, id);
            using var result = JsonDocument.Parse(await pathResponse.TextAsync());
            Assert.That(result.RootElement.GetProperty("success").GetBoolean(), Is.True, id);
            await Capture(page, "editor-" + id);
            await page.ClickAsync("#btn-toggle-mode");
        }
    }
}
