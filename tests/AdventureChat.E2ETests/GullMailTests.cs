using Microsoft.Playwright;
using NUnit.Framework;
using static AdventureChat.E2ETests.DynamicNavigationTests;
using static AdventureChat.E2ETests.ReferenceWorkshopTests;

namespace AdventureChat.E2ETests;

public class GullMailTests
{
    private static readonly (int X, int Y) Gull = (578, 255);
    private static readonly (int X, int Y) Horn = (557, 248);
    private static readonly (int X, int Y) PierSwitch = (115, 218);

    [Test]
    public async Task TwoPlayers_ReadTheSignalAndReachThePierIndependentlyOfTheLetter()
    {
        await using var server = CreateReferenceCopy();
        await server.StartAsync();
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Headless = true });
        var reader = await NpcDialogueTests.JoinWorld(browser, server.BaseUrl, "bruno");
        await NpcDialogueTests.Speak(reader);
        await reader.GetByRole(AriaRole.Button, new() { Name = "Wer startet die Regatta?" }).ClickAsync();
        await reader.Keyboard.PressAsync(".");
        await Assertions.Expect(reader.Locator("#npc-reply")).ToContainTextAsync("Horn am Kai");
        await reader.Keyboard.PressAsync(".");
        await Assertions.Expect(reader.Locator("#npc-reply")).ToContainTextAsync("Brief vom Turm");
        await reader.Keyboard.PressAsync("Escape");
        await Travel(reader, (572, 215), "garden");
        await ExpectGardenPaths(reader);
        await ExpectState(reader, "post-gull", "parcel");

        // The pier can be reached before anyone touches the letter.
        var starter = await JoinWorkshop(browser, server.BaseUrl, "mara");
        await Verb(starter, "Benutzen", SwitchPanel);
        await ExpectGate(starter, true);
        await Travel(starter, GateOpening, "harbour");
        await ExpectStairs(starter, true);
        await Verb(starter, "Benutzen", PierSwitch);
        await ExpectStairs(starter, false);

        await ActAtGull(reader, "Öffnen", "gulp");
        await ExpectRemark(reader, "Nachschub");
        await ActAtGull(reader, "Drücken", "parcel");
        await ActAtGull(reader, "Ziehen", "extended");
        await ActAtGull(reader, "Öffnen", "free");
        await ActAtGull(reader, "Öffnen", "letter");
        await Verb(reader, "Ansehen", Gull);
        await ExpectRemark(reader, "erst einen kurzen Ton, dann einen langen");
        await ExpectGardenPaths(reader);
        await Capture(reader, "regatta-letter");
        await ActAtGull(reader, "Schließen", "free");
        await ExpectGardenPaths(reader);
        await Travel(reader, WorkshopEntrance, "workshop");
        await ExpectGate(reader, false);

        // The two switches operate the same gate, including across occupied rooms.
        await Verb(starter, "Benutzen", PierSwitch);
        await ExpectStairs(starter, true);
        await ExpectGate(reader, true);
        await Verb(reader, "Schließen", GateBeam);
        await ExpectStairs(starter, false);
        await Verb(reader, "Benutzen", SwitchPanel);
        await ExpectStairs(starter, true);
        await Travel(reader, GateOpening, "harbour");
        await ActAtHorn(starter, "Öffnen", "uncorked");
        await ActAtHorn(starter, "Ziehen", "first-short");
        await ActAtHorn(starter, "Drücken", "awaiting-long");
        await ExpectState(reader, "foghorn", "awaiting-long");
        await ActAtHorn(reader, "Ziehen", "second-short");
        await ActAtHorn(reader, "Ziehen", "second-long");
        await ActAtHorn(reader, "Drücken", "sounded");
        await ExpectRemark(reader, "Der Turm leuchtet");
        await ExpectState(starter, "beacon", "lit");
        await Capture(reader, "regatta-harbour");
        await Travel(reader, (65, 176), "workshop");
        await Travel(reader, ReturnDoor, "garden");
        await ExpectState(reader, "post-gull", "free");
        await ExpectGardenPaths(reader);
    }

    private static async Task Travel(IPage page, (int X, int Y) point, string room)
    {
        await ClickCanvas(page, point.X, point.Y);
        await page.WaitForFunctionAsync("id => window.__ADVENTURE_GAME__.room.id === id", room);
    }

    private static async Task ExpectGardenPaths(IPage page)
    {
        var destinations = await page.EvaluateAsync<string[]>("window.__ADVENTURE_GAME__.room.exits.map(exit => exit.label)");
        Assert.That(destinations, Is.EquivalentTo(new[] { "Lounge", "Werkstatt", "Waldweg" }));
    }

    private static Task ExpectStairs(IPage page, bool open) => page.WaitForFunctionAsync("""
        open => {
          const exits = window.__ADVENTURE_GAME__.room.exits;
          return exits.some(exit => exit.id === 'to-workshop') === open && exits.some(exit => exit.id === 'to-panorama');
        }
        """, open);

    private static Task ExpectRemark(IPage page, string text) => page.WaitForFunctionAsync(
        "text => window.__ADVENTURE_GAME__.character.speechBubble?.text.includes(text)", text);

    private static Task ActAtGull(IPage page, string verb, string state) =>
        Act(page, verb, Gull, "post-gull", state);

    private static Task ActAtHorn(IPage page, string verb, string state) =>
        Act(page, verb, Horn, "foghorn", state);

    private static async Task Act(IPage page, string verb, (int X, int Y) point, string objectId, string state)
    {
        await Verb(page, verb, point);
        await ExpectState(page, objectId, state);
        await Assertions.Expect(page.Locator("#verb-bar [data-verb=walk]")).ToHaveAttributeAsync("aria-pressed", "true");
    }

    private static Task ExpectState(IPage page, string objectId, string state) => page.WaitForFunctionAsync("""
        ({ objectId, state }) => window.__ADVENTURE_GAME__.state.objectStates.get(objectId) === state
        """, new { objectId, state });
}
