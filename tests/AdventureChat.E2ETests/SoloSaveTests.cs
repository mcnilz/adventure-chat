using Microsoft.Playwright;
using NUnit.Framework;
using static AdventureChat.E2ETests.DynamicNavigationTests;
using static AdventureChat.E2ETests.NightRegattaTests;
using static AdventureChat.E2ETests.ReferenceWorkshopTests;

namespace AdventureChat.E2ETests;

public class SoloSaveTests
{
    private const string Slot = "solo-save:crew";

    [Test]
    public async Task BrowserAndServerRestartRestoreTheTravellerRoomPositionAndProgressAcrossRooms()
    {
        await using var server = new TestServerFixture(externalWorld: true);
        server.CopySampleWorld("crew");
        AddSecondRoom(server);
        await server.StartAsync();
        using var playwright = await Playwright.CreateAsync();
        var profile = Path.Combine(server.TempRoot, "chromium");
        await using (var first = await playwright.Chromium.LaunchPersistentContextAsync(profile))
        {
            var page = first.Pages[0];
            await page.GotoAsync(server.BaseUrl);
            await page.SelectOptionAsync("#character-select", "bruno");
            await page.ClickAsync("#world-enter");
            await Verb(page, "Nimm", Hook);
            await Assertions.Expect(Item(page, "hook")).ToBeVisibleAsync();
            await Travel(page, (150, 150), "pier");
            await ClickCanvas(page, 400, 230);
            await page.WaitForFunctionAsync("""
                () => {
                    const {position, state} = window.__ADVENTURE_GAME__.character;
                    return state === 'idle' && Math.abs(position.x - 400) < 2;
                }
                """);
            await Save(page);
        }

        await server.StopAsync();
        await server.StartAsync();
        await using var reopened = await playwright.Chromium.LaunchPersistentContextAsync(profile);
        var restored = reopened.Pages[0];
        await restored.GotoAsync(server.BaseUrl);
        await Assertions.Expect(restored.Locator("#solo-entry")).ToHaveValueAsync("load");
        await restored.ClickAsync("#world-enter");
        await Assertions.Expect(Item(restored, "hook")).ToBeVisibleAsync();
        await Assertions.Expect(restored.Locator("#game-room")).ToContainTextAsync("Anleger");
        var player = await restored.EvaluateAsync<string>("window.__ADVENTURE_GAME__.character.characterId");
        Assert.That(player, Is.EqualTo("bruno"));
        var position = await restored.EvaluateAsync<double[]>("() => { const p = window.__ADVENTURE_GAME__.character.position; return [p.x,p.y] }");
        Assert.That(position, Is.EqualTo(new[] { 400d, 230d }).Within(2));
        await Travel(restored, (150, 150), "workshop");
        await ExpectState(restored, "boat-hook", "taken");
    }

    private static async Task Save(IPage page)
    {
        await Assertions.Expect(page.Locator("#solo-save")).ToBeVisibleAsync(new() { Timeout = 3000 });
        await page.ClickAsync("#solo-save");
        await Assertions.Expect(page.Locator("#action-feedback")).ToContainTextAsync("Spiel gespeichert");
    }

    [Test]
    public async Task StartingOverCancellingAndAWriteFailurePreserveTheLastSave()
    {
        await using var server = new TestServerFixture(externalWorld: true);
        server.CopySampleWorld("crew");
        await server.StartAsync();
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync();
        var page = await browser.NewPageAsync();
        await page.GotoAsync(server.BaseUrl);
        await page.ClickAsync("#world-enter");
        await Verb(page, "Nimm", Hook);
        await Assertions.Expect(Item(page, "hook")).ToBeVisibleAsync();
        await Save(page);
        await page.ClickAsync("#world-leave");
        await page.SelectOptionAsync("#solo-entry", "new");
        await page.ClickAsync("#world-enter");
        await ExpectState(page, "boat-hook", "hanging");
        var replace = false;
        page.Dialog += async (_, dialog) =>
        {
            if (replace) await dialog.AcceptAsync();
            else await dialog.DismissAsync();
        };
        await page.ClickAsync("#solo-save");
        await Assertions.Expect(page.Locator("#action-feedback")).ToContainTextAsync("bleibt erhalten");
        replace = true;
        await page.EvaluateAsync("""
            key => {
                const write = Storage.prototype.setItem;
                Storage.prototype.setItem = function(name, value) {
                    if (this === localStorage && name === key) throw new DOMException('Full', 'QuotaExceededError');
                    write.call(this, name, value);
                };
            }
            """, Slot);
        await page.ClickAsync("#solo-save");
        await Assertions.Expect(page.Locator("#action-feedback")).ToContainTextAsync("Browserspeicher");
        await Load(page);
        await Assertions.Expect(Item(page, "hook")).ToBeVisibleAsync();
        await ExpectState(page, "boat-hook", "taken");
        await page.ClickAsync("#world-leave");
        await page.SelectOptionAsync("#solo-entry", "new");
        await page.ClickAsync("#world-enter");
        await ExpectState(page, "boat-hook", "hanging");
        await Save(page);
        await Load(page);
        await ExpectState(page, "boat-hook", "hanging");
        await Assertions.Expect(Item(page, "hook")).ToHaveCountAsync(0);
    }

    [Test]
    public async Task SharedPlayAndGroupsCannotCreateOrResumeSoloSaves()
    {
        await using var server = new TestServerFixture(externalWorld: true);
        server.CopySampleWorld("crew");
        await server.StartAsync();
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync();
        var page = await browser.NewPageAsync();
        await page.GotoAsync(server.BaseUrl);
        await page.ClickAsync("#world-enter");
        await Save(page);
        await page.ClickAsync("#world-leave");
        await page.SelectOptionAsync("#play-mode", "shared");
        await page.ClickAsync("#world-enter");
        await ExpectState(page, "boat-hook", "hanging");
        await Assertions.Expect(page.Locator("#solo-save")).ToHaveCountAsync(0);
        var violations = await page.EvaluateAsync<string[]>("""
            async key => {
                const hub = new signalR.HubConnectionBuilder().withUrl('/hub/room').build();
                await hub.start();
                const violations = [];
                const {savedGame} = JSON.parse(localStorage.getItem(key));
                const join = fields => hub.invoke('JoinRoom', {
                    roomId:'workshop', worldId:'crew', displayName:'Test', ...fields
                });
                try {
                    for (const playMode of ['shared', 'group']) {
                        if ((await join({playMode, savedGame})).success) violations.push('Laden ' + playMode);
                        if (!(await join({playMode})).success) violations.push('Beitritt ' + playMode);
                        const result = await hub.invoke('SaveSolo');
                        if (result.savedGame || !result.error) violations.push('Speichern ' + playMode);
                        await hub.invoke('LeaveWorld');
                    }
                    for (const field of ['invitationCode', 'runId', 'resumeToken']) {
                        if ((await join({playMode:'solo', savedGame, [field]:'invalid'})).success)
                            violations.push('Ungültiger Beitritt ' + field);
                    }
                } finally { await hub.stop(); }
                return violations;
            }
            """, Slot);
        Assert.That(violations, Is.Empty);
    }

    [Test]
    public async Task AnotherBrowserAndADamagedSlotReturnToTheWorldPicker()
    {
        await using var server = new TestServerFixture(externalWorld: true);
        server.CopySampleWorld("crew");
        await server.StartAsync();
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync();
        var owner = await browser.NewPageAsync();
        await owner.GotoAsync(server.BaseUrl);
        await owner.ClickAsync("#world-enter");
        await Save(owner);
        var slot = await owner.EvaluateAsync<string>("key => localStorage.getItem(key)", Slot);
        var other = await browser.NewPageAsync();
        await other.GotoAsync(server.BaseUrl);
        await other.EvaluateAsync("([key, value]) => localStorage.setItem(key, value)", new[] { Slot, slot });
        await other.ReloadAsync();
        await other.ClickAsync("#world-enter");
        await Rejected(other, "Browserprofil");
        await owner.EvaluateAsync("""
            key => {
                const slot = JSON.parse(localStorage.getItem(key));
                slot.savedGame = 'abcd' + slot.savedGame.slice(4);
                localStorage.setItem(key, JSON.stringify(slot));
            }
            """, Slot);
        await Load(owner);
        await Rejected(owner, "beschädigt");
        await owner.EvaluateAsync("key => localStorage.setItem(key, '{')", Slot);
        await owner.ReloadAsync();
        await owner.SelectOptionAsync("#solo-entry", "load");
        await owner.ClickAsync("#world-enter");
        await Rejected(owner, "beschädigt");
        await owner.SelectOptionAsync("#solo-entry", "new");
        await owner.ClickAsync("#world-enter");
        await ExpectState(owner, "boat-hook", "hanging");
    }

    [TestCase("id: crew", "id: another", "anderen Welt")]
    [TestCase("contentVersion: 1.0.0", "contentVersion: 1.0.1", "Inhalts- oder Formatversion")]
    [TestCase("formatVersion: 1.22.0", "formatVersion: 1.21.0", "Inhalts- oder Formatversion")]
    [TestCase("name: Bootswerkstatt", "name: Werkstatt", "Räume wurden")]
    public async Task AChangedWorldCannotSilentlyUseTheOldSlot(string before, string after, string reason)
    {
        await using var server = new TestServerFixture(externalWorld: true);
        server.CopySampleWorld("crew");
        await server.StartAsync();
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync();
        var page = await browser.NewPageAsync();
        await page.GotoAsync(server.BaseUrl);
        await page.ClickAsync("#world-enter");
        await Save(page);
        if (before == "id: crew")
            await page.EvaluateAsync("key => localStorage.setItem('solo-save:another', localStorage.getItem(key))", Slot);
        await page.ClickAsync("#world-leave");
        await Assertions.Expect(page.Locator("#world-enter")).ToBeEnabledAsync();
        await server.StopAsync();
        var file = Path.Combine(server.TempRoot, "world", before.StartsWith("name:") ? "rooms/workshop.yaml" : "world.yaml");
        var yaml = File.ReadAllText(file);
        Assert.That(yaml, Does.Contain(before));
        File.WriteAllText(file, yaml.Replace(before, after));
        await server.StartAsync();
        await page.ReloadAsync();
        await page.SelectOptionAsync("#solo-entry", "load");
        await page.ClickAsync("#world-enter");
        await Rejected(page, reason);
    }

    private static async Task Load(IPage page)
    {
        await page.ClickAsync("#world-leave");
        await page.SelectOptionAsync("#solo-entry", "load");
        await page.ClickAsync("#world-enter");
    }

    private static async Task Rejected(IPage page, string message)
    {
        await Assertions.Expect(page.Locator(".entrance-notice")).ToContainTextAsync(message);
        await Assertions.Expect(page.Locator("#world-enter")).ToBeEnabledAsync();
        await Assertions.Expect(page.Locator("#game-container")).ToBeHiddenAsync();
    }

    private static void AddSecondRoom(TestServerFixture server)
    {
        var rooms = Path.Combine(server.TempRoot, "world", "rooms");
        var workshop = Path.Combine(rooms, "workshop.yaml");
        var definition = File.ReadAllText(workshop);
        const string exit = "exits: [{ id: door, label: Weiter, position: { x: 150, y: 150 }, radius: 25, target: { room: pier, spawn: entry } }]";
        File.WriteAllText(workshop, definition.Replace("exits: []", exit));
        var pier = definition[..definition.IndexOf("exits:", StringComparison.Ordinal)]
            .Replace("id: workshop", "id: pier").Replace("name: Bootswerkstatt", "name: Anleger");
        File.WriteAllText(Path.Combine(rooms, "pier.yaml"), pier + exit.Replace("room: pier", "room: workshop"));
    }
}
