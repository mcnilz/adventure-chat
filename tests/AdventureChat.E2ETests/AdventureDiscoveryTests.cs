using Microsoft.Playwright;
using NUnit.Framework;
using static AdventureChat.E2ETests.DynamicNavigationTests;
using static AdventureChat.E2ETests.ReferenceWorkshopTests;

namespace AdventureChat.E2ETests;

public class AdventureDiscoveryTests
{
    private const string PlayerAndWorldState = """
        () => {
          const game = window.__ADVENTURE_GAME__;
          return JSON.stringify({
            room: game.room.id, position: game.character.position, motion: game.character.state,
            revision: game.state.objectRevision, chatCount: game.chatMessages.length
          });
        }
        """;

    private const string MarkerPixels = """
        () => {
          const context = document.getElementById('game-canvas').getContext('2d');
          const count = (x, y, color) => {
            const pixels = context.getImageData(x - 13, y - 13, 27, 27).data;
            let matches = 0;
            for (let i = 0; i < pixels.length; i += 4) {
              if (pixels[i] === color[0] && pixels[i + 1] === color[1] &&
                  pixels[i + 2] === color[2] && pixels[i + 3] === 255) matches++;
            }
            return matches;
          };
          return [count(112, 131, [255, 207, 115]),
                  count(203, 214, [255, 207, 115]),
                  count(573, 82, [126, 244, 220])];
        }
        """;

    [Test]
    public async Task PendingNpcSheetDoesNotFlashASolidTile()
    {
        await using var server = CreateReferenceCopy();
        await server.StartAsync();
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Headless = true });
        var page = await browser.NewPageAsync();
        var sheet = new TaskCompletionSource<IRoute>(TaskCreationOptions.RunContinuationsAsynchronously);
        await page.RouteAsync("**/images/nela.png", route => sheet.TrySetResult(route));
        await page.GotoAsync(server.BaseUrl);
        await using var render = await page.EvaluateHandleAsync("""
            async () => {
              const { CharacterRenderer } = await import('/js/rendering/character-renderer.js');
              const { characters } = await (await fetch('/api/worlds/reference/characters')).json();
              const appearance = characters.find(c => c.id === 'nela');
              const renderer = new CharacterRenderer();
              const canvas = document.createElement('canvas');
              canvas.width = canvas.height = 128;
              const ctx = canvas.getContext('2d');
              renderer.preload(appearance.imageUrl);
              return async wait => {
                if (wait) await renderer.prepare(appearance.imageUrl);
                ctx.clearRect(0, 0, 128, 128);
                renderer.drawCharacter(ctx, { appearance, position: { x: 64, y: 128 },
                  facing: 'down', state: 'idle' }, false, { actorHeight: 128 }, false);
                return ctx.getImageData(0, 0, 128, 128).data.filter((value, i) => i % 4 === 3 && value > 0).length;
              };
            }
            """);
        var request = await sheet.Task.WaitAsync(TimeSpan.FromSeconds(5));
        var pendingPixels = await render.EvaluateAsync<int>("draw => draw(false)");
        await request.ContinueAsync();
        Assert.That(pendingPixels, Is.Zero);
        Assert.That(await render.EvaluateAsync<int>("draw => draw(true)"), Is.InRange(500, 128 * 128 - 1));
    }

    [Test]
    public async Task Look_ShowsObjectStateAndPrivateObservationsWithoutMoving()
    {
        await using var server = CreateReferenceCopy();
        await server.StartAsync();
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Headless = true });
        var mara = await NpcDialogueTests.JoinWorld(browser, server.BaseUrl, "mara");
        var bruno = await NpcDialogueTests.JoinWorld(browser, server.BaseUrl, "bruno");
        await mara.WaitForFunctionAsync("window.__ADVENTURE_GAME__.remotePlayers.size === 1");
        await bruno.WaitForFunctionAsync("window.__ADVENTURE_GAME__.remotePlayers.size === 1");
        var originalState = await mara.EvaluateAsync<string>(PlayerAndWorldState);
        var observerChat = bruno.Locator("#chat-messages");
        var originalChat = await observerChat.InnerTextAsync();

        await Look(mara, (203, 240), "Sieh Klingel an", "Eine Messingklingel. Ob Nela auch kommt, wenn ich nur mal drücke?");
        await Look(mara, (112, 234), "Sieh Nela an", "Nela weiß bestimmt mehr über diesen Ort. Ich könnte nachfragen.");
        await Look(mara, (572, 215), "Sieh Tavernen-Garten an",
            "„Tavernen-Garten“ steht am Ausgang. Mal sehen, was dahinter liegt.");
        await Look(mara, (330, 258), "Sieh an", "Hier fällt mir nichts Besonderes auf.");
        await Look(mara, (600, 340), "Sieh an", "Hier fällt mir nichts Besonderes auf.");
        Assert.That(await mara.EvaluateAsync<string>(PlayerAndWorldState), Is.EqualTo(originalState));
        Assert.That(await bruno.EvaluateAsync<bool>("""
            [...window.__ADVENTURE_GAME__.remotePlayers.values()].every(player => !player.speechBubble)
            """), Is.True);
        await Assertions.Expect(observerChat).ToHaveTextAsync(originalChat);
    }

    [Test]
    public async Task Talk_OnlyOffersNpcsAndRejectsOtherTargets()
    {
        await using var server = CreateReferenceCopy();
        await server.StartAsync();
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Headless = true });
        var page = await NpcDialogueTests.JoinWorld(browser, server.BaseUrl, "mara");
        var talk = page.GetByRole(AriaRole.Button, new() { Name = "Spreche mit", Exact = true });
        var walk = page.GetByRole(AriaRole.Button, new() { Name = "Gehe zu", Exact = true });
        var canvas = page.Locator("#game-canvas");
        var action = page.Locator("#action-text");
        var feedback = page.Locator("#action-feedback");

        foreach (var point in new (int X, int Y)[] { (203, 240), (572, 215) })
        {
            await talk.ClickAsync();
            await HoverCanvas(page, point);
            await Assertions.Expect(action).ToHaveTextAsync("Spreche mit");
            await Assertions.Expect(canvas).ToHaveCSSAsync("cursor", "default");
            await ClickCanvas(page, point.X, point.Y);
            await Assertions.Expect(feedback).ToHaveTextAsync("Das geht nicht.");
            await Assertions.Expect(walk).ToHaveAttributeAsync("aria-pressed", "true");
        }

        await talk.ClickAsync();
        await HoverCanvas(page, (112, 234));
        await Assertions.Expect(action).ToHaveTextAsync("Spreche mit Nela");
        await Assertions.Expect(canvas).ToHaveCSSAsync("cursor", "pointer");
        await ClickCanvas(page, 112, 234);
        await Assertions.Expect(page.Locator("#npc-dialogue-name")).ToHaveTextAsync("Nela");
        await Assertions.Expect(page.Locator("#npc-dialogue")).ToBeVisibleAsync();
    }

    [Test]
    public async Task RoomChangeClosesThePreviousDialogueBeforeNotifyingListeners()
    {
        await using var server = CreateReferenceCopy();
        await server.StartAsync();
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Headless = true });
        var page = await NpcDialogueTests.JoinWorld(browser, server.BaseUrl, "mara");
        await NpcDialogueTests.Speak(page);
        var dialogue = page.Locator("#npc-dialogue");
        await Assertions.Expect(dialogue).ToBeVisibleAsync();

        // Use the public navigation methods so a canvas click cannot dismiss the panel first.
        Assert.That(await TryWalk(page, 572, 244), Is.True);
        await page.WaitForFunctionAsync("""
            () => {
              const { position, state } = window.__ADVENTURE_GAME__.character;
              return state === 'idle' && position.x > 570;
            }
            """);
        await Assertions.Expect(dialogue).ToBeVisibleAsync();
        var closedOnArrival = await page.EvaluateAsync<bool>("""
            async () => {
              const game = window.__ADVENTURE_GAME__;
              const notify = game.onRoomChanged;
              let closed = false;
              game.onRoomChanged = room => {
                closed = room.id === 'garden' && document.querySelector('#npc-dialogue').hidden;
                notify?.(room);
              };
              return await game.changeRoom('to-garden') && closed;
            }
            """);
        Assert.That(closedOnArrival, Is.True);
    }

    [Test]
    public async Task Space_ShowsCanvasHintsUntilReleaseOrFocusChangeAndPreservesTyping()
    {
        await using var server = CreateReferenceCopy();
        await server.StartAsync();
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Headless = true });
        var page = await NpcDialogueTests.JoinWorld(browser, server.BaseUrl, "mara");
        var canvas = page.Locator("#game-canvas");
        var chatInput = page.Locator("#chat-input");
        await canvas.FocusAsync();
        await NextPaint(page);
        var baseline = await page.EvaluateAsync<int[]>(MarkerPixels);

        await page.Keyboard.DownAsync("Space");
        await ExpectMarkerPixels(page, baseline, visible: true);
        await page.ScreenshotAsync(new()
        {
            Path = Path.Combine(TestContext.CurrentContext.WorkDirectory, "reference-treasure-hints.png")
        });
        await page.Keyboard.UpAsync("Space");
        await ExpectMarkerPixels(page, baseline, visible: false);

        await canvas.EvaluateAsync("element => element.blur()");
        await Assertions.Expect(page.Locator("body")).ToBeFocusedAsync();
        await page.Keyboard.DownAsync("Space");
        await ExpectMarkerPixels(page, baseline, visible: true);
        await chatInput.FocusAsync();
        await ExpectMarkerPixels(page, baseline, visible: false);
        await page.Keyboard.UpAsync("Space");
        await chatInput.FillAsync("Hallo");
        await page.Keyboard.PressAsync("Space");
        await page.Keyboard.TypeAsync("Nela");
        await Assertions.Expect(chatInput).ToHaveValueAsync("Hallo Nela");
        await NextPaint(page);
        Assert.That(await page.EvaluateAsync<int[]>(MarkerPixels), Is.EqualTo(baseline));

        var look = page.GetByRole(AriaRole.Button, new() { Name = "Ansehen", Exact = true });
        await look.FocusAsync();
        await page.Keyboard.DownAsync("Space");
        await NextPaint(page);
        Assert.That(await page.EvaluateAsync<int[]>(MarkerPixels), Is.EqualTo(baseline));
        await page.Keyboard.UpAsync("Space");
        await Assertions.Expect(look).ToHaveAttributeAsync("aria-pressed", "true");
        await Assertions.Expect(look).ToBeFocusedAsync();

        await look.ClickAsync();
        await Assertions.Expect(canvas).ToBeFocusedAsync();
        await page.Keyboard.DownAsync("Space");
        await ExpectMarkerPixels(page, baseline, visible: true);
        await page.Keyboard.UpAsync("Space");
        await Assertions.Expect(look).ToHaveAttributeAsync("aria-pressed", "true");
    }

    private static Task ExpectMarkerPixels(IPage page, int[] baseline, bool visible) =>
        page.WaitForFunctionAsync($$"""
            ({ baseline, visible }) => {
              const counts = ({{MarkerPixels}})();
              return counts.every((count, index) => visible ? count > baseline[index] : count === baseline[index]);
            }
            """, new { baseline, visible });

    private static Task NextPaint(IPage page) => page.EvaluateAsync("""
        () => new Promise(resolve => requestAnimationFrame(() => requestAnimationFrame(resolve)))
        """);

    private static async Task Look(IPage page, (int X, int Y) point, string hoverText, string observation)
    {
        await page.GetByRole(AriaRole.Button, new() { Name = "Ansehen", Exact = true }).ClickAsync();
        await HoverCanvas(page, point);
        await Assertions.Expect(page.Locator("#action-text")).ToHaveTextAsync(hoverText);
        await ClickCanvas(page, point.X, point.Y);
        await page.WaitForFunctionAsync("text => window.__ADVENTURE_GAME__.character.speechBubble?.text === text", observation);
        await Assertions.Expect(page.Locator("#verb-bar [data-verb=walk]")).ToHaveAttributeAsync("aria-pressed", "true");
    }

    private static async Task HoverCanvas(IPage page, (int X, int Y) point)
    {
        var canvas = page.Locator("#game-canvas");
        var box = (await canvas.BoundingBoxAsync())!;
        await canvas.HoverAsync(new()
        {
            Position = new() { X = point.X * box.Width / 640, Y = point.Y * box.Height / 360 }
        });
    }
}
