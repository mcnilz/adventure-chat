using Microsoft.Playwright;
using NUnit.Framework;
using static AdventureChat.E2ETests.DynamicNavigationTests;
using static AdventureChat.E2ETests.ReferenceWorkshopTests;

namespace AdventureChat.E2ETests;

public class CaptainsTreasureTests
{
    private static readonly (int X, int Y) ChestLatch = (477, 266);
    private static readonly (int X, int Y) Nela = (112, 234);

    [Test]
    public async Task IdaDescribesTheLossAndHerDrawingHintsAtTheRepair()
    {
        await using var server = CreateReferenceCopy();
        await server.StartAsync();
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Headless = true });
        var page = await NpcDialogueTests.JoinWorld(browser, server.BaseUrl, "tilda");
        await ClickCanvas(page, 572, 215);
        await page.WaitForFunctionAsync("window.__ADVENTURE_GAME__.room.id === 'garden'");
        await Button(page, "Rede").ClickAsync();
        var ida = await page.EvaluateAsync<double[]>("""
            () => {
              const { position } = window.__ADVENTURE_GAME__.room.npcs.find(npc => npc.id === 'ida');
              return [position.x, position.y - 52];
            }
            """);
        await ClickCanvas(page, ida[0], ida[1]);
        await Button(page, "Wie öffne ich die Kapitänstruhe?").ClickAsync();
        await page.Keyboard.PressAsync(".");
        await Assertions.Expect(page.Locator("#npc-reply")).ToContainTextAsync("Schlüssel am Kai");
        await page.Keyboard.PressAsync(".");
        await Assertions.Expect(page.Locator("#npc-reply")).ToContainTextAsync("Korken");
        await page.Keyboard.PressAsync("Escape");
        await ClickCanvas(page, WorkshopEntrance.X, WorkshopEntrance.Y);
        await page.WaitForFunctionAsync("window.__ADVENTURE_GAME__.room.id === 'workshop'");
        await Verb(page, "Schau an", (141, 154));
        await page.WaitForFunctionAsync("window.__ADVENTURE_GAME__.character.speechBubble?.text.includes('Bauplan')");
        await Verb(page, "Benutze", (141, 154));
        Assert.That(await page.EvaluateAsync<bool>("window.__ADVENTURE_GAME__.character.speechBubble == null"),
            Is.True, "Using the plan clears the private remark so the drawing stays visible.");
        await page.WaitForFunctionAsync("""
            window.__ADVENTURE_GAME__.room.objects.find(object => object.id === 'board').image.endsWith('board-written.png')
            """);
        await Verb(page, "Schau an", (132, 52));
        await page.WaitForFunctionAsync("""
            window.__ADVENTURE_GAME__.character.speechBubble?.text.includes('Rohrnaht')
            """);
    }

    [Test]
    public async Task TwoPlayers_ExchangeTheKeyAndWaxWithoutLosingThePrize()
    {
        await using var server = CreateReferenceCopy();
        await server.StartAsync();
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Headless = true });
        var mara = await NpcDialogueTests.JoinWorld(browser, server.BaseUrl, "mara");
        var bruno = await NpcDialogueTests.JoinWorld(browser, server.BaseUrl, "bruno");
        await mara.WaitForFunctionAsync("window.__ADVENTURE_GAME__.remotePlayers.size === 1");
        await bruno.WaitForFunctionAsync("window.__ADVENTURE_GAME__.remotePlayers.size === 1");

        await ExpectChestForBoth(mara, bruno, "locked");
        Assert.That(await TryWalk(mara, 477, 282), Is.False, "The chest occupies its footprint.");
        await AskNela(mara, "Die Goldene Ente");
        await Verb(mara, "Schau an", ChestLatch);
        await mara.WaitForFunctionAsync("window.__ADVENTURE_GAME__.character.speechBubble?.text.includes('Schloss')");
        await Verb(mara, "Öffne", ChestLatch);
        await mara.WaitForFunctionAsync("window.__ADVENTURE_GAME__.character.speechBubble?.text.includes('verschlossen')");
        await ExpectChestForBoth(mara, bruno, "locked");

        await NightRegattaTests.FindKey(bruno);
        await Assertions.Expect(NightRegattaTests.Item(mara, "key")).ToBeVisibleAsync();
        await NightRegattaTests.Use(mara, "key", ChestLatch);
        await ExpectChest(mara, "wax");
        await Assertions.Expect(NightRegattaTests.Item(bruno, "key")).ToHaveCountAsync(0);
        await NightRegattaTests.Travel(bruno, (65, 228), "lounge");
        await ExpectChestForBoth(mara, bruno, "wax");
        await Verb(bruno, "Schließe", ChestLatch);
        await ExpectChestForBoth(mara, bruno, "locked");
        await Verb(mara, "Öffne", ChestLatch);
        await ExpectChestForBoth(mara, bruno, "wax");
        await Verb(bruno, "Nimm", (497, 249));
        await ExpectChestForBoth(mara, bruno, "open");
        await Assertions.Expect(NightRegattaTests.Item(mara, "wax")).ToBeVisibleAsync();
        Assert.That(await TryWalk(bruno, 477, 282), Is.False, "Opening the lid keeps the footprint blocked.");
        await AskNela(mara, "Die Goldene Ente");
        await ClickCanvas(bruno, 565, 330);
        await bruno.WaitForFunctionAsync("""
            () => {
              const actor = window.__ADVENTURE_GAME__.character;
              return actor.state === 'idle' && Math.hypot(actor.position.x - 565, actor.position.y - 330) < 2;
            }
            """);
        // The duck's ivory cap is visible only once the open sprite has painted on the canvas.
        await mara.WaitForFunctionAsync("""
            () => {
              const context = document.getElementById('game-canvas').getContext('2d');
              const [red, green, blue, alpha] = context.getImageData(477, 224, 1, 1).data;
              return red === 255 && green === 240 && blue === 203 && alpha === 255;
            }
            """);
        await mara.ScreenshotAsync(new()
        {
            Path = Path.Combine(TestContext.CurrentContext.WorkDirectory, "captains-treasure.png")
        });

        await Verb(bruno, "Schau an", ChestLatch);
        await Assertions.Expect(NightRegattaTests.Item(bruno, "wax")).ToBeVisibleAsync();
    }

    private static Task ExpectChestForBoth(IPage mara, IPage bruno, string state) =>
        Task.WhenAll(ExpectChest(mara, state), ExpectChest(bruno, state));

    private static Task ExpectChest(IPage page, string state) => page.WaitForFunctionAsync("""
        state => window.__ADVENTURE_GAME__.room.objects.find(object => object.id === 'captains-chest')
          ?.image.endsWith(`captains-chest-${state}.png`)
        """, state);

    private static async Task AskNela(IPage page, string expectedReply)
    {
        await Verb(page, "Rede", Nela);
        await Button(page, "Was steckt in der Truhe?").ClickAsync();
        await page.Keyboard.PressAsync(".");
        await Assertions.Expect(page.Locator("#npc-reply")).ToContainTextAsync(expectedReply);
        await Button(page, "Gespräch beenden").ClickAsync();
    }

    private static ILocator Button(IPage page, string label) =>
        page.GetByRole(AriaRole.Button, new() { Name = label, Exact = true });
}
