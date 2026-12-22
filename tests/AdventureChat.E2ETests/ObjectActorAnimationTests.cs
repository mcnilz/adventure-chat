using Microsoft.Playwright;
using NUnit.Framework;
using static AdventureChat.E2ETests.DynamicNavigationTests;
using static AdventureChat.E2ETests.ReferenceWorkshopTests;

namespace AdventureChat.E2ETests;

public class ObjectActorAnimationTests
{
    private const string MaraSeated = """
        () => {
          const { remotePlayers } = window.__ADVENTURE_GAME__;
          return [...remotePlayers.values()].some(actor => actor.name === 'mara' && actor.facing === 'down'
            && actor.position.x === 218 && actor.position.y === 246 && actor.actorAnimation?.durationMs === null);
        }
        """;
    private const string MaraGestures = """
        () => [...window.__ADVENTURE_GAME__.remotePlayers.values()].some(actor => actor.name === 'mara'
          && actor.facing === 'up' && actor.position.x === 175 && actor.position.y === 130
          && actor.actorAnimation?.durationMs === 1500)
        """;

    [Test]
    public async Task SitAndGesture_AreVisibleToOthersAndRespectOccupancyCancellationAndArrival()
    {
        await using var server = CreateReferenceCopy();
        await server.StartAsync();
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Headless = true });
        var mara = await JoinWorkshop(browser, server.BaseUrl, "mara");
        var bruno = await JoinWorkshop(browser, server.BaseUrl, "bruno");

        await Act(mara, "Benutze", 169, 194);
        await mara.WaitForFunctionAsync("window.__ADVENTURE_GAME__.character.speechBubble?.text === 'Das geht nicht.'");
        await ObjectShows(mara, "chair", "workshop-chair.png", 148);
        await Act(mara, "Ziehe", 169, 194);
        await ObjectShows(bruno, "chair", "workshop-chair.png", 204);
        await Sit(mara);
        await bruno.WaitForFunctionAsync(MaraSeated);
        await Assertions.Expect(mara.Locator("#action-choices")).ToHaveCountAsync(0);
        await HasPixel(bruno, 224, 200, 1, 1, 247, 203, 167);
        await Capture(bruno, "held-pose");
        await Sit(bruno);
        await bruno.WaitForFunctionAsync("window.__ADVENTURE_GAME__.character.speechBubble?.text.includes('bereits belegt')");
        await bruno.WaitForFunctionAsync(MaraSeated);

        await Act(bruno, "Drücke", 224, 214);
        await ObjectShows(mara, "chair", "workshop-chair.png", 148);
        await mara.WaitForFunctionAsync("!window.__ADVENTURE_GAME__.character.actorAnimation");
        await Act(mara, "Ziehe", 169, 194);
        await ObjectShows(bruno, "chair", "workshop-chair.png", 204);
        await Sit(mara);
        await bruno.WaitForFunctionAsync(MaraSeated);
        await Sit(mara);
        await bruno.WaitForFunctionAsync(MaraSeated);
        await Assertions.Expect(mara.Locator("#verb-bar")).ToHaveAttributeAsync("data-current-verb", "walk");
        await ClickCanvas(mara, 247, 260);
        await WaitAt(mara, 247, 260);
        await Sit(bruno);
        await bruno.WaitForFunctionAsync("window.__ADVENTURE_GAME__.character.actorAnimation?.durationMs === null");

        await Act(mara, "Benutze", 132, 52);
        await mara.WaitForFunctionAsync("window.__ADVENTURE_GAME__.character.state === 'walk'");
        await Act(mara, "Benutze", 256, 280);
        await WaitAt(mara, 175, 130);
        await Task.Delay(1600);
        await ObjectShows(bruno, "board", "empty.png", 125);

        await mara.Keyboard.PressAsync("Escape");
        await ClickCanvas(mara, 248, 154);
        await WaitAt(mara, 248, 154);
        await Act(mara, "Benutze", 132, 52);
        await bruno.WaitForFunctionAsync(MaraGestures);
        await ObjectShows(bruno, "board", "empty.png", 125);
        await ClickCanvas(mara, 250, 152);
        await WaitAt(mara, 250, 152);
        await Task.Delay(1600);
        await ObjectShows(bruno, "board", "empty.png", 125);

        await Act(mara, "Benutze", 132, 52);
        await bruno.WaitForFunctionAsync(MaraGestures);
        await HasPixel(bruno, 197, 70, 1, 2, 254, 244, 198);
        await Capture(bruno, "raised-hand");
        await ObjectShows(bruno, "board", "written.png", 125);
        await Capture(bruno, "board-written");
        await bruno.CloseAsync();
        var late = await JoinWorkshop(browser, server.BaseUrl, "bruno");
        await ObjectShows(late, "board", "written.png", 125);
        await Sit(late);
        await late.WaitForFunctionAsync("window.__ADVENTURE_GAME__.character.actorAnimation?.durationMs === null");
    }

    [Test]
    public async Task DrawingOnTheBoardDoesNotWaitForAnotherCharactersSprite()
    {
        await using var server = CreateReferenceCopy();
        await server.StartAsync();
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Headless = true });
        var mara = await NpcDialogueTests.JoinWorld(browser, server.BaseUrl, "mara");
        var otherSprite = new TaskCompletionSource<IRoute>(TaskCreationOptions.RunContinuationsAsynchronously);
        await mara.RouteAsync("**/images/workshop-joris-gesture.png", route => otherSprite.TrySetResult(route));
        await FollowGardenRoute(mara);
        var delayed = await otherSprite.Task.WaitAsync(TimeSpan.FromSeconds(5));
        try
        {
            await Verb(mara, "Benutze", (132, 52));
            await HasPixel(mara, 197, 70, 1, 2, 254, 244, 198);
            await ObjectShows(mara, "board", "written.png", 125);
        }
        finally
        {
            await delayed.ContinueAsync();
        }
    }

    [Test]
    public async Task TildaAndJorisUseTheirOwnWorkshopPoses()
    {
        await using var server = CreateReferenceCopy();
        await server.StartAsync();
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Headless = true });
        var tilda = await JoinWorkshop(browser, server.BaseUrl, "tilda");
        var joris = await JoinWorkshop(browser, server.BaseUrl, "joris");

        await Verb(tilda, "Ziehe", ChairAtTable);
        await ExpectObjectX(joris, "chair", 204);
        await Sit(tilda);
        await joris.WaitForFunctionAsync("""
            [...window.__ADVENTURE_GAME__.remotePlayers.values()].some(actor => actor.name === 'tilda'
                && actor.actorAnimation?.image?.endsWith('/workshop-tilda-seated.png')
                && actor.actorAnimation.durationMs === null)
            """);

        await Verb(joris, "Benutze", (132, 52));
        await tilda.WaitForFunctionAsync("""
            [...window.__ADVENTURE_GAME__.remotePlayers.values()].some(actor => actor.name === 'joris'
                && actor.actorAnimation?.image?.endsWith('/workshop-joris-gesture.png')
                && actor.actorAnimation.durationMs === 1500)
            """);
        // Joris' chalk must touch the slate during the final gesture frame.
        await HasPixel(tilda, 199, 69, 1, 2, 254, 244, 198);
        await ObjectShows(tilda, "board", "written.png", 125);
        await ClickCanvas(joris, 331, 163);
        await WaitAt(joris, 331, 163);
        await ClickCanvas(joris, 331, 249);
        await tilda.WaitForFunctionAsync("""
            [...window.__ADVENTURE_GAME__.remotePlayers.values()].some(actor => actor.name === 'joris'
                && actor.state === 'idle' && actor.facing === 'down' && Math.abs(actor.position.y - 249) < 2 && !actor.actorAnimation)
            """);
        await Capture(tilda, "crew");
    }

    [Test]
    public async Task Editor_SavesReloadsAndPreviewsAnAnimationAtTheSelectedPoint()
    {
        await using var server = CreateReferenceCopy();
        await server.StartAsync();
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Headless = true });
        var editor = await browser.NewPageAsync(new() { ViewportSize = new() { Width = 1280, Height = 1000 } });
        await editor.GotoAsync(server.BaseUrl + "/editor.html?worldId=reference");
        await editor.SelectOptionAsync("#room-select", "workshop");
        await Assertions.Expect(editor.Locator("#status-banner")).ToContainTextAsync("'Werkstatt' geladen");
        await editor.SelectOptionAsync("#object-list", "board");
        var duration = editor.GetByLabel("Gestendauer (ms)", new() { Exact = true });
        await duration.FillAsync("75");
        await duration.PressAsync("Tab");
        await editor.ClickAsync("#btn-save");
        await Assertions.Expect(editor.Locator("#error-list")).ToContainTextAsync("200–5000");
        await duration.FillAsync("1800");
        await duration.PressAsync("Tab");
        var saved = await editor.RunAndWaitForResponseAsync(() => editor.ClickAsync("#btn-save"),
            response => response.Request.Method == "POST" && new Uri(response.Url).AbsolutePath == "/api/editor/rooms/workshop");
        Assert.That(saved.Ok, Is.True, await saved.TextAsync());
        await Assertions.Expect(editor.Locator("#status-banner")).ToContainTextAsync("erfolgreich atomar gespeichert");
        await editor.ReloadAsync();
        await editor.SelectOptionAsync("#room-select", "workshop");
        await Assertions.Expect(editor.Locator("#status-banner")).ToContainTextAsync("'Werkstatt' geladen");
        await editor.SelectOptionAsync("#object-list", "board");
        await Assertions.Expect(duration).ToHaveValueAsync("1800");
        await Assertions.Expect(editor.GetByLabel("Blickrichtung der Animation")).ToHaveValueAsync("up");

        await editor.RunAndWaitForResponseAsync(() => editor.ClickAsync("#btn-toggle-mode"),
            response => response.Url.Contains("/preview-snapshot") && response.Ok);
        await editor.GetByLabel("Vorschauverb").SelectOptionAsync("use");
        await ClickCanvas(editor, 495, 77);
        // The brass rivet at (83,18) reaches y=150 only when the lift is fully raised.
        await HasPixel(editor, 548, 150, 1, 1, 160, 101, 49);
        await editor.GetByLabel("Vorschauverb").SelectOptionAsync("pull");
        await ClickCanvas(editor, 169, 194);
        await Assertions.Expect(editor.Locator("#preview-result")).ToHaveTextAsync("Aktion ausgeführt.");
        await editor.GetByLabel("Vorschauverb").SelectOptionAsync("use");
        await ClickCanvas(editor, 224, 214);
        await HasPixel(editor, 224, 200, 1, 1, 247, 203, 167);
        await ClickCanvas(editor, 132, 52);
        await HasPixel(editor, 197, 70, 1, 2, 254, 244, 198);
        await HasPixel(editor, 147, 38, 38, 21, 215, 198, 162);
    }

    private static async Task Act(IPage page, string verb, int x, int y)
    {
        await page.GetByRole(AriaRole.Button, new() { Name = verb, Exact = true }).ClickAsync();
        await ClickCanvas(page, x, y);
    }

    private static async Task Sit(IPage page)
    {
        await Act(page, "Benutze", 224, 214);
    }

    private static Task ObjectShows(IPage page, string id, string image, int x) => page.WaitForFunctionAsync("""
        ([id, image, x]) => {
          const object = window.__ADVENTURE_GAME__.room.objects.find(candidate => candidate.id === id);
          return object?.image.endsWith(image) && object.position.x === x;
        }
        """, new object[] { id, image, x });

    private static Task WaitAt(IPage page, int x, int y) => page.WaitForFunctionAsync("""
        ([x, y]) => {
          const actor = window.__ADVENTURE_GAME__.character;
          return actor.state === 'idle' && !actor.actorAnimation && Math.hypot(actor.position.x - x, actor.position.y - y) < 2;
        }
        """, new[] { x, y });

    private static Task HasPixel(IPage page, int x, int y, int width, int height, int red, int green, int blue) =>
        page.WaitForFunctionAsync("""
            ([x, y, w, h, r, g, b]) => {
              const canvas = document.querySelector('canvas');
              const pixels = canvas.getContext('2d').getImageData(x, y, w, h).data;
              for (let i = 0; i < pixels.length; i += 4)
                if (pixels[i] === r && pixels[i + 1] === g && pixels[i + 2] === b) return true;
              return false;
            }
            """, new[] { x, y, width, height, red, green, blue }, new() { Timeout = 8000 });
}
