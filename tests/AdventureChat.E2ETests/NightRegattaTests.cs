using Microsoft.Playwright;
using NUnit.Framework;
using static AdventureChat.E2ETests.DynamicNavigationTests;
using static AdventureChat.E2ETests.ReferenceWorkshopTests;

namespace AdventureChat.E2ETests;

public class NightRegattaTests
{
    internal static readonly (int X, int Y) Hook = (17, 49);

    [Test]
    public async Task SharedHookSurvivesDisconnectReconnectAndReentry()
    {
        await using var server = CreateReferenceCopy();
        await server.StartAsync();
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Headless = true });
        var finder = await JoinWorkshop(browser, server.BaseUrl, "mara");
        await using var proxy = new InterruptibleProxy(server.BaseUrl);
        var guest = await NpcDialogueTests.JoinWorld(browser, proxy.BaseUrl, "bruno");
        await Travel(guest, (572, 215), "garden");
        await Assertions.Expect(finder.Locator("[data-verb=take]")).ToBeVisibleAsync();
        await Verb(finder, "Nimm", Hook);
        await Assertions.Expect(Item(guest, "hook")).ToBeVisibleAsync();
        await guest.Locator("[data-verb=look]").ClickAsync();
        await Item(guest, "hook").ClickAsync();
        await ExpectRemark(guest, "Schlaufe");
        await Item(guest, "hook").ClickAsync();
        await Assertions.Expect(Item(guest, "hook")).ToHaveAttributeAsync("aria-pressed", "true");
        await guest.Keyboard.PressAsync("Escape");
        await Assertions.Expect(guest.Locator("#verb-bar")).ToHaveAttributeAsync("data-current-verb", "walk");
        await Use(guest, "hook", WorkshopEntrance);
        await ExpectRemark(guest, "Das geht nicht");
        await Assertions.Expect(Item(guest, "hook")).ToBeVisibleAsync();
        await finder.CloseAsync();
        var previousSession = await guest.EvaluateAsync<string>("window.__ADVENTURE_GAME__.sessionId");
        proxy.Interrupt();
        await guest.WaitForFunctionAsync("""
            previous => window.__ADVENTURE_GAME__?.connectionStatus === 'connected'
                && window.__ADVENTURE_GAME__.sessionId !== previous
            """, previousSession);
        await Assertions.Expect(Item(guest, "hook")).ToBeVisibleAsync();
        await guest.CloseAsync();
        var newcomer = await NpcDialogueTests.JoinWorld(browser, server.BaseUrl, "tilda");
        await Assertions.Expect(Item(newcomer, "hook")).ToBeVisibleAsync();
        await FollowGardenRoute(newcomer);
        await ExpectState(newcomer, "boat-hook", "taken");
    }

    internal static ILocator Item(IPage page, string id) => page.Locator($"[data-item-id='{id}']");

    internal static readonly (int X, int Y) Float = (350, 234);
    internal static readonly (int X, int Y) Horn = (578, 218);
    private static readonly (int X, int Y) PierSwitch = (115, 218);

    [Test]
    public async Task TwoPlayers_ReachThePierIndependentlyAndRepairTheHornAcrossRooms()
    {
        await using var server = CreateReferenceCopy();
        await server.StartAsync();
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Headless = true });
        var helper = await NpcDialogueTests.JoinWorld(browser, server.BaseUrl, "bruno");
        await NpcDialogueTests.Speak(helper);
        await helper.GetByRole(AriaRole.Button, new() { Name = "Wer startet die Regatta?" }).ClickAsync();
        await helper.Keyboard.PressAsync(".");
        await Assertions.Expect(helper.Locator("#npc-reply")).ToContainTextAsync("Horn am Kai");
        await helper.Keyboard.PressAsync(".");
        await Assertions.Expect(helper.Locator("#npc-reply")).ToContainTextAsync("Schlüssel");
        await helper.Keyboard.PressAsync("Escape");
        await Travel(helper, (572, 215), "garden");
        await ExpectGardenPaths(helper);

        // The pier can be reached from either direction before finding the key.
        var starter = await JoinWorkshop(browser, server.BaseUrl, "mara");
        await Verb(starter, "Benutze", SwitchPanel);
        await ExpectGate(starter, true);
        await Travel(starter, GateOpening, "harbour");
        await ExpectStairs(starter, true);
        await Verb(starter, "Benutze", PierSwitch);
        await ExpectStairs(starter, false);

        await ActAtHorn(starter, "Benutze", "hiss");
        await ExpectRemark(starter, "Naht");
        await Travel(helper, WorkshopEntrance, "workshop");
        await Verb(helper, "Nimm", Hook);
        await Assertions.Expect(Item(starter, "hook")).ToBeVisibleAsync();
        await Item(helper, "hook").ClickAsync();
        await Use(starter, "hook", Float);
        await Assertions.Expect(Item(helper, "key")).ToBeVisibleAsync();
        await Assertions.Expect(Item(helper, "hook")).ToHaveCountAsync(0);
        await Assertions.Expect(helper.Locator("#verb-bar")).ToHaveAttributeAsync("data-current-verb", "walk");
        await Verb(starter, "Schau an", (368, 274));
        await Assertions.Expect(starter.Locator("#action-text")).ToContainTextAsync("Bootshaken");
        await Travel(helper, ReturnDoor, "garden");
        await Travel(helper, (65, 228), "lounge");
        await Use(helper, "key", (477, 265));
        await ExpectState(helper, "captains-chest", "open");
        await Verb(helper, "Nimm", (497, 249));
        await Assertions.Expect(Item(starter, "wax")).ToBeVisibleAsync();
        await Verb(helper, "Schließe", (477, 265));
        await ExpectState(helper, "captains-chest", "closed");
        await Assertions.Expect(Item(starter, "wax")).ToBeVisibleAsync();
        await Use(starter, "wax", Horn);
        await ExpectState(starter, "foghorn", "patched");
        await Assertions.Expect(Item(helper, "wax")).ToHaveCountAsync(0);
        await ExpectState(helper, "captains-chest", "closed");
        await Verb(helper, "Öffne", (477, 265));
        await ExpectState(helper, "captains-chest", "displayed");
        await Travel(helper, (572, 215), "garden");
        await Travel(helper, WorkshopEntrance, "workshop");
        await ExpectGate(helper, false);

        // The two switches operate the same gate, including across occupied rooms.
        await Verb(starter, "Benutze", PierSwitch);
        await ExpectStairs(starter, true);
        await ExpectGate(helper, true);
        await Verb(helper, "Schließe", GateBeam);
        await ExpectStairs(starter, false);
        await Verb(helper, "Benutze", SwitchPanel);
        await ExpectStairs(starter, true);
        await Travel(helper, GateOpening, "harbour");
        await ExpectState(helper, "foghorn", "patched");
        await ActAtHorn(helper, "Benutze", "sounded");
        await ExpectRemark(helper, "Der Turm leuchtet");
        await ExpectState(starter, "beacon", "lit");
        await Capture(helper, "regatta-harbour");
        await Travel(helper, (65, 176), "workshop");
        await Travel(helper, ReturnDoor, "garden");
        await ExpectGardenPaths(helper);
        await Verb(starter, "Benutze", (468, 135));
        await ExpectState(starter, "beacon", "dark");
        await ExpectState(starter, "floating-key", "afloat");
        await Travel(helper, (65, 228), "lounge");
        await ExpectState(helper, "captains-chest", "locked");
        await Travel(helper, (572, 215), "garden");
        await ExpectGardenPaths(helper);
    }

    internal static async Task FindKey(IPage page)
    {
        await FollowGardenRoute(page);
        await Verb(page, "Benutze", SwitchPanel);
        await ExpectGate(page, true);
        await RetrieveKey(page);
    }

    internal static async Task RetrieveKey(IPage page)
    {
        await Verb(page, "Nimm", Hook);
        await Assertions.Expect(Item(page, "hook")).ToBeVisibleAsync();
        await Capture(page, "regatta-hook");
        await Travel(page, GateOpening, "harbour");
        await Capture(page, "regatta-cork");
        await Use(page, "hook", Float);
        await ExpectState(page, "floating-key", "recovered");
        await Assertions.Expect(Item(page, "hook")).ToHaveCountAsync(0);
        await Assertions.Expect(Item(page, "key")).ToBeVisibleAsync();
        await Capture(page, "regatta-key");
        await Travel(page, (65, 176), "workshop");
        await Travel(page, ReturnDoor, "garden");
    }

    internal static async Task Use(IPage page, string item, (int X, int Y) target)
    {
        await Item(page, item).ClickAsync();
        await ClickCanvas(page, target.X, target.Y);
    }

    internal static async Task Travel(IPage page, (int X, int Y) point, string room)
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

    private static Task ActAtHorn(IPage page, string verb, string state) =>
        Act(page, verb, Horn, "foghorn", state);

    private static async Task Act(IPage page, string verb, (int X, int Y) point, string objectId, string state)
    {
        await Verb(page, verb, point);
        await ExpectState(page, objectId, state);
        await Assertions.Expect(page.Locator("#verb-bar")).ToHaveAttributeAsync("data-current-verb", "walk");
    }

    internal static Task ExpectState(IPage page, string objectId, string state) => page.WaitForFunctionAsync("""
        ({ objectId, state }) => window.__ADVENTURE_GAME__.state.objectStates.get(objectId) === state
        """, new { objectId, state });
}
