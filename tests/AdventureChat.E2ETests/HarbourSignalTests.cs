using Microsoft.Playwright;
using NUnit.Framework;
using static AdventureChat.E2ETests.ReferenceWorkshopTests;
using static AdventureChat.E2ETests.NightRegattaTests;

namespace AdventureChat.E2ETests;

public class HarbourSignalTests
{

    [Test]
    public async Task SoloPlayerCanInvestigateTheLeakFirstAndStartTheRegattaWhileChatting()
    {
        await using var server = CreateReferenceCopy();
        var manifest = Path.Combine(server.TempRoot, "world/world.yaml");
        File.WriteAllText(manifest, File.ReadAllText(manifest).Replace("startRoom: lounge", "startRoom: harbour"));
        await server.StartAsync();
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Headless = true });
        var page = await NpcDialogueTests.JoinWorld(browser, server.BaseUrl, "joris");
        await page.WaitForFunctionAsync("window.__ADVENTURE_GAME__.room.id === 'harbour'");

        await AskKnut(page, "Wann beginnt die Regatta?",
            "zwei Boote", "gibt sie mit dem Licht den Start frei", "zischt");
        await AskKnut(page, "Wie funktioniert das Nebelhorn?", "Luft ins Rohr", "Naht");
        await Verb(page, "Schau an", Horn);
        await ExpectRemark(page, "Haarriss");
        await ActAtHorn(page, "Benutze", "hiss");
        await ExpectRemark(page, "Spalt");
        await ExpectState(page, "beacon", "dark");
        await Verb(page, "Nimm", Float);
        await ExpectRemark(page, "Arme");
        await ExpectState(page, "floating-key", "adrift");
        await Verb(page, "Benutze", (115, 218));
        await ExpectState(page, "stair-switch", "on");
        await Travel(page, (65, 176), "workshop");
        await RetrieveKey(page);
        await Travel(page, (65, 228), "lounge");
        await Use(page, "key", (477, 265));
        await ExpectState(page, "captains-chest", "open");
        await Verb(page, "Nimm", (497, 249));
        await Assertions.Expect(Item(page, "wax")).ToBeVisibleAsync();
        await FollowGardenRoute(page);
        await Travel(page, GateOpening, "harbour");
        await Verb(page, "Benutze", Horn);
        await ExpectRemark(page, "Naht");
        await Assertions.Expect(Item(page, "wax")).ToBeVisibleAsync();
        await Use(page, "wax", Horn);
        await ExpectState(page, "foghorn", "patched");
        await ExpectState(page, "beacon", "dark");
        await page.FillAsync("#chat-input", "Jetzt geht es los!");
        await page.PressAsync("#chat-input", "Enter");
        await ExpectRemark(page, "Jetzt geht es los!");
        await ActAtHorn(page, "Benutze", "sounded");
        await ExpectState(page, "beacon", "lit");
        Assert.That(await page.EvaluateAsync<string>("window.__ADVENTURE_GAME__.character.speechBubble?.text"),
            Is.EqualTo("Jetzt geht es los!"));
        await ExpectBeaconLight(page);

        await AskKnut(page, "Wann beginnt die Regatta?", "um die Mole", "Wink der Wärterin");
        await Verb(page, "Benutze", (468, 135));
        await ExpectState(page, "beacon", "dark");
        await ExpectState(page, "foghorn", "idle");
        await page.WaitForFunctionAsync("""
            () => document.getElementById('game-canvas').getContext('2d').getImageData(468, 135, 1, 1).data[0] < 100
            """);
        await ActAtHorn(page, "Benutze", "hiss");
    }

    private static async Task AskKnut(IPage page, string question, params string[] lines)
    {
        await NpcDialogueTests.Speak(page, 224, 233, "Knut");
        await page.GetByRole(AriaRole.Button, new() { Name = question, Exact = true }).ClickAsync();
        foreach (var line in lines)
        {
            await page.Keyboard.PressAsync(".");
            await Assertions.Expect(page.Locator("#npc-reply")).ToContainTextAsync(line);
        }
        await page.Keyboard.PressAsync("Escape");
    }

    private static async Task ActAtHorn(IPage page, string verb, string state)
    {
        await Verb(page, verb, Horn);
        await ExpectState(page, "foghorn", state);
        await Assertions.Expect(page.Locator("#verb-bar")).ToHaveAttributeAsync("data-current-verb", "walk");
    }

    private static Task ExpectBeaconLight(IPage page) => page.WaitForFunctionAsync("""
        () => {
          const context = document.getElementById('game-canvas').getContext('2d');
          const [red, green, blue, alpha] = context.getImageData(468, 135, 1, 1).data;
          return red === 255 && green === 245 && blue === 191 && alpha === 255;
        }
        """);

    private static Task ExpectRemark(IPage page, string text) => page.WaitForFunctionAsync(
        "text => window.__ADVENTURE_GAME__.character.speechBubble?.text.includes(text)", text);

}
