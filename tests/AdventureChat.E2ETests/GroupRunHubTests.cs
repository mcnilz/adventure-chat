using System.Text.Json;
using AdventureChat.Server.Services;
using Microsoft.Playwright;
using NUnit.Framework;

namespace AdventureChat.E2ETests;

public class GroupRunHubTests
{
    [TestCase("1.21.0", "shared")]
    [TestCase("1.21.0", "solo")]
    [TestCase("1.22.0", null)]
    public async Task EarlierFormatsAndImplicitSharedWorldsDoNotOfferGroups(string version, string? mode)
    {
        await using var server = new TestServerFixture();
        var world = WorldPackage.Load(PrepareWorld(server, version, mode));
        var catalog = CreateCatalog(new TestClock(), world);
        var result = catalog.JoinGroup(world.Id, "first", "Ada", null);
        Assert.That(result.Result.Success, Is.False);
        Assert.That(result.InvitationCode, Is.Null);
        Assert.That(catalog.Find(world.Id)!.Sessions.JoinRoom("first", "hall", "Ada").Success, Is.True);
    }

    [Test]
    public async Task TimeoutStartsWhenLastMemberLeavesAndResetOnlyEndsRunsOfTheSavedWorld()
    {
        await using var server = new TestServerFixture();
        await using var other = new TestServerFixture();
        var world = WorldPackage.Load(PrepareWorld(server, mode: "solo"));
        var root = PrepareWorld(other);
        var manifest = Path.Combine(root, "world.yaml");
        File.WriteAllText(manifest, File.ReadAllText(manifest).Replace("id: interactions", "id: another"));
        var secondWorld = WorldPackage.Load(root);
        var clock = new TestClock();
        var catalog = CreateCatalog(clock, world, secondWorld);
        var first = catalog.JoinGroup(world.Id, "first", "Ada", null);
        var code = first.InvitationCode!;
        Assert.That(catalog.JoinGroup(secondWorld.Id, "other", "Bea", null, code).Result.Success, Is.False);
        var separate = catalog.JoinGroup(secondWorld.Id, "other", "Bea", null);
        Assert.That(catalog.JoinGroup(world.Id, "guest", "Tom", null, code).Result.Success, Is.True);
        catalog.ReleaseRun(first.Runtime!, "first");
        clock.Now += TimeSpan.FromHours(2);
        Assert.That(catalog.JoinGroup(world.Id, "first", "Ada", null, code).Result.Success, Is.True);
        catalog.ReleaseRun(first.Runtime!, "guest");
        catalog.ReleaseRun(first.Runtime!, "first");
        clock.Now += TimeSpan.FromMinutes(29);
        Assert.That(catalog.JoinGroup(world.Id, "first", "Ada", null, code).Result.Success, Is.True);
        catalog.ReleaseRun(first.Runtime!, "first");
        clock.Now += TimeSpan.FromMinutes(30);
        Assert.That(catalog.JoinGroup(world.Id, "first", "Ada", null, code).Result.Success, Is.False);

        var active = catalog.JoinGroup(world.Id, "first", "Ada", null);
        catalog.JoinGroup(world.Id, "guest", "Tom", null, active.InvitationCode);
        var idle = catalog.JoinGroup(world.Id, "idle", "Eva", null);
        catalog.ReleaseRun(idle.Runtime!, "idle");
        Assert.That(catalog.ResetRuns(world.Id), Is.EquivalentTo(new[] { "guest", "first" }));
        Assert.That(active.Runtime!.Sessions.GetPlayer("guest"), Is.Null);
        Assert.That(catalog.JoinGroup(world.Id, "guest", "Tom", null, active.InvitationCode).Result.Success, Is.False);
        Assert.That(catalog.JoinGroup(world.Id, "idle", "Eva", null, idle.InvitationCode).Result.Success, Is.False);
        Assert.That(catalog.JoinGroup(secondWorld.Id, "guest", "Tom", null, separate.InvitationCode).Result.Success, Is.True);
    }

    private static WorldRuntimeCatalog CreateCatalog(TimeProvider clock, params WorldPackage[] worlds)
    {
        var rooms = new RoomService(world: worlds[0]);
        var paths = new PathfindingService();
        return new(worlds, rooms, new RoomSessionManager(rooms, paths), paths, clock);
    }

    private sealed class TestClock : TimeProvider
    {
        public DateTimeOffset Now { get; set; } = DateTimeOffset.UnixEpoch;
        public override DateTimeOffset GetUtcNow() => Now;
    }

    [Test]
    public async Task OnlyGroupMembersGetTheInvitationAndTheirOwnChat()
    {
        await using var server = new TestServerFixture(externalWorld: true);
        PrepareWorld(server);
        await server.StartAsync();
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync();
        var page = await browser.NewPageAsync();
        await page.GotoAsync(server.BaseUrl);
        await page.WaitForFunctionAsync("() => window.signalR");
        await page.EvaluateAsync("""
            async () => {
                window.hubs = {};
                window.events = {};
                for (const id of ['first', 'second', 'other', 'solo', 'shared']) {
                    const hub = hubs[id] = new signalR.HubConnectionBuilder().withUrl('/hub/room').build();
                    events[id] = [];
                    for (const name of ['UserJoined', 'ChatMessageReceived'])
                        hub.on(name, message => events[id].push(message));
                    await hub.start();
                }
            }
            """);

        Task<JsonElement> Join(string id, string mode = "group", string? code = null,
            string? runId = null, string? resumeToken = null) =>
            page.EvaluateAsync<JsonElement>("({ id, request }) => hubs[id].invoke('JoinRoom', request)",
                new { id, request = new { roomId = "hall", displayName = id, playMode = mode, invitationCode = code, runId, resumeToken } });

        var first = await Join("first");
        Assert.That(first.GetProperty("success").GetBoolean(), Is.True, first.ToString());
        var code = first.GetProperty("invitationCode").GetString()!;
        Assert.That(code, Does.Match("^[A-F0-9]{32}$"));
        Assert.That(first.GetProperty("runId").GetString(), Is.Null);
        Assert.That(first.GetProperty("resumeToken").GetString(), Is.Null);
        Assert.That(first.GetProperty("snapshot").ToString(), Does.Not.Contain(code));
        Assert.That((await Join("other")).GetProperty("invitationCode").GetString(), Is.Not.EqualTo(code));
        foreach (var mode in new[] { "shared", "solo" })
        {
            AssertRejected(await Join(mode, mode, code));
            Assert.That((await Join(mode, mode)).GetProperty("invitationCode").GetString(), Is.Null);
        }
        AssertRejected(await Join("second", code: ""));
        AssertRejected(await Join("second", code: new string('0', 32)));
        AssertRejected(await Join("second", code: code, runId: "run"));
        AssertRejected(await Join("second", code: code, resumeToken: "token"));
        var second = await Join("second", code: code.ToLowerInvariant());
        Assert.That(second.GetProperty("invitationCode").GetString(), Is.EqualTo(code));
        Assert.That(second.GetProperty("snapshot").GetProperty("players").GetArrayLength(), Is.EqualTo(2));
        await page.EvaluateAsync("() => hubs.first.invoke('SendChatMessage', { text:'Geheim', roomId:'hall' })");
        await page.WaitForFunctionAsync("() => events.first.length === 2 && events.second.length === 1");
        Assert.That(await page.EvaluateAsync<string>("JSON.stringify(events)"), Does.Not.Contain(code));
        Assert.That(await page.EvaluateAsync<int>("events.other.length + events.solo.length + events.shared.length"), Is.Zero);
        await page.EvaluateAsync("() => hubs.second.invoke('LeaveWorld')");
        var fresh = await Join("second");
        Assert.That(fresh.GetProperty("invitationCode").GetString(), Is.Not.EqualTo(code));
        Assert.That(fresh.GetProperty("snapshot").GetProperty("recentMessages").GetArrayLength(), Is.Zero);
        await page.EvaluateAsync("() => hubs.second.invoke('LeaveWorld')");
        var returned = await Join("second", code: code);
        Assert.That(returned.GetProperty("snapshot").GetProperty("recentMessages")[0].GetProperty("text").GetString(), Is.EqualTo("Geheim"));
    }

    private static void AssertRejected(JsonElement result)
    {
        Assert.That(result.GetProperty("success").GetBoolean(), Is.False);
        Assert.That(result.GetProperty("invitationCode").GetString(), Is.Null);
        Assert.That(result.GetProperty("snapshot").ValueKind, Is.EqualTo(JsonValueKind.Null));
    }

    private static string PrepareWorld(TestServerFixture server, string format = "1.22.0", string? mode = "shared")
    {
        var root = server.CopyFixtureWorld("interactions");
        var manifest = Path.Combine(root, "world.yaml");
        File.WriteAllText(manifest, File.ReadAllText(manifest).Replace("1.6.0", format) +
            (mode is null ? "" : $"\nplayMode: {mode}\n"));
        return root;
    }
}
