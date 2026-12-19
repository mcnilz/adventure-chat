using Microsoft.Playwright;
using NUnit.Framework;
using static AdventureChat.E2ETests.ReferenceWorkshopTests;

namespace AdventureChat.E2ETests;

public class HarbourSignalTests
{
    private static readonly (int X, int Y) Horn = (557, 248);

    [Test]
    public async Task HornStartsTheRegattaAfterTheRightSequenceAndPreservesChat()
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
            "zwei Boote", "gibt sie mit dem Licht den Start frei", "Ida hat den Brief mit der Tonfolge");
        await AskKnut(page, "Wie funktioniert das Nebelhorn?", "Mach zuerst den Trichter auf",
            "Für einen kurzen Ton ziehst du einmal am Griff, für einen langen zweimal");

        await Verb(page, "Ansehen", Horn);
        await ExpectRemark(page, "Ein Schutzkorken im Trichter");
        await ActAtHorn(page, "Öffnen", "uncorked");
        await ActAtHorn(page, "Ziehen", "first-short");
        await ActAtHorn(page, "Ziehen", "first-long");
        await ActAtHorn(page, "Drücken", "wrong-first");
        await ExpectRemark(page, "Der Turm bleibt dunkel");
        await ExpectState(page, "beacon", "dark");
        await AskKnut(page, "Wie funktioniert das Nebelhorn?", "Der erste Ton war zu lang");

        await ActAtHorn(page, "Ziehen", "first-short");
        await ActAtHorn(page, "Benutzen", "awaiting-long");
        await ExpectRemark(page, "Der erste Ton war kurz");
        await ActAtHorn(page, "Ziehen", "second-short");
        await ActAtHorn(page, "Drücken", "wrong-second");
        await ExpectRemark(page, "Zwei kurze Töne");
        await ExpectState(page, "beacon", "dark");

        await ActAtHorn(page, "Ziehen", "first-short");
        await ActAtHorn(page, "Drücken", "awaiting-long");
        await ActAtHorn(page, "Ziehen", "second-short");
        await ActAtHorn(page, "Ziehen", "second-long");
        await page.FillAsync("#chat-input", "Jetzt geht es los!");
        await page.PressAsync("#chat-input", "Enter");
        await ExpectRemark(page, "Jetzt geht es los!");
        await ActAtHorn(page, "Benutzen", "sounded");
        await ExpectState(page, "beacon", "lit");
        Assert.That(await page.EvaluateAsync<string>("window.__ADVENTURE_GAME__.character.speechBubble?.text"),
            Is.EqualTo("Jetzt geht es los!"));
        await ExpectBeaconLight(page);

        await ActAtHorn(page, "Schließen", "stowed");
        await ExpectState(page, "beacon", "lit");
        await ExpectBeaconLight(page);
        await AskKnut(page, "Wann beginnt die Regatta?", "um die Mole", "Wink der Wärterin");
        await Verb(page, "Benutzen", (468, 135));
        await ExpectState(page, "beacon", "dark");
        await ExpectState(page, "foghorn", "idle");
        await page.WaitForFunctionAsync("""
            () => document.getElementById('game-canvas').getContext('2d').getImageData(468, 135, 1, 1).data[0] < 100
            """);
        await ActAtHorn(page, "Öffnen", "uncorked");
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
        await Assertions.Expect(page.Locator("#verb-bar [data-verb=walk]")).ToHaveAttributeAsync("aria-pressed", "true");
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

    private static Task ExpectState(IPage page, string objectId, string state) => page.WaitForFunctionAsync("""
        ({ objectId, state }) => window.__ADVENTURE_GAME__.state.objectStates.get(objectId) === state
        """, new { objectId, state });
}
