using System.Text.Json;
using AdventureChat.Server.Models;
using AdventureChat.Server.Services;
using Microsoft.Playwright;
using NUnit.Framework;

namespace AdventureChat.E2ETests;

public class SoloRunHubTests
{
    [Test]
    public async Task SameWorldRunsIsolateProgressAndOnlyAnUnusedValidProofCanResume()
    {
        await using var server = new TestServerFixture(externalWorld: true);
        PrepareSoloWorld(server.TempRoot);
        await server.StartAsync();
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync();
        var first = await Open(browser, server.BaseUrl);
        var second = await Open(browser, server.BaseUrl);
        var probe = await Open(browser, server.BaseUrl);

        var own = await Join(first);
        var other = await Join(second);
        var runId = own.GetProperty("runId").GetString();
        var token = own.GetProperty("resumeToken").GetString();
        Assert.That(other.GetProperty("runId").GetString(), Is.Not.EqualTo(runId));
        foreach (var run in new[] { own, other })
        {
            Assert.That(Snapshot(run).GetProperty("players").GetArrayLength(), Is.EqualTo(1));
            Assert.That(Snapshot(run).GetProperty("players")[0].GetProperty("position").GetProperty("x").GetDouble(), Is.EqualTo(100));
            Assert.That(ChairState(run), Is.EqualTo("table"));
        }

        Assert.That(Success(await Join(probe, runId)), Is.False);
        Assert.That(Success(await Join(probe, runId, "fremd")), Is.False);
        Assert.That(Success(await Join(probe, runId, token)), Is.False, "Eine aktive Verbindung bleibt gebunden.");

        var pickup = await Invoke(first, "RequestObjectAction", new
        {
            roomId = "hall", objectId = "chair", actionId = "pull",
            expectedRevision = Snapshot(own).GetProperty("objectRevision").GetInt64()
        });
        Assert.That(Success(pickup), Is.True);
        await first.WaitForFunctionAsync("() => soloEvents.includes('ObjectStatesChanged') && soloEvents.includes('NpcMovement')");
        Assert.That(Success(await Invoke(first, "SendChatMessage", new { text = "Nur hier", roomId = "hall" })), Is.True);
        Assert.That(Success(await Invoke(first, "ChangeRoom", new { exitId = "next" })), Is.True);
        Assert.That(Success(await Invoke(second, "ChangeRoom", new { exitId = "next" })), Is.True);
        Assert.That(Success(await Invoke(first, "RequestMove", new { target = new { x = 170, y = 300 } })), Is.True);
        var secondReturned = await Invoke(second, "ChangeRoom", new { exitId = "hall" });
        Assert.That(ChairState(secondReturned), Is.EqualTo("table"));
        Assert.That(Snapshot(secondReturned).GetProperty("inventory").GetArrayLength(), Is.Zero);
        Assert.That(Snapshot(secondReturned).GetProperty("recentMessages").GetArrayLength(), Is.Zero);
        Assert.That(Snapshot(secondReturned).GetProperty("room").GetProperty("npcs")[0].GetProperty("position").GetProperty("x").GetDouble(),
            Is.EqualTo(50));
        Assert.That(await second.EvaluateAsync<string[]>("window.soloEvents"), Is.Empty);

        await first.EvaluateAsync("() => soloHub.stop()");
        await probe.EvaluateAsync("""
            async ({ runId, resumeToken }) => {
                const deadline = Date.now() + 5000;
                do {
                    window.resumed = await soloHub.invoke('JoinRoom',
                        { worldId:'interactions', roomId:'hall', displayName:'Probe', runId, resumeToken });
                    if (resumed.success) return;
                    await new Promise(resolve => setTimeout(resolve, 25));
                } while (Date.now() < deadline);
            }
            """, new { runId, resumeToken = token });
        var resumed = await probe.EvaluateAsync<JsonElement>("window.resumed");
        Assert.That(Success(resumed), Is.True);
        Assert.That(resumed.GetProperty("runId").GetString(), Is.EqualTo(runId));
        Assert.That(Snapshot(resumed).GetProperty("roomId").GetString(), Is.EqualTo("hall"));
        Assert.That(ChairState(resumed), Is.EqualTo("pulled"));
        Assert.That(Snapshot(resumed).GetProperty("inventory")[0].GetProperty("id").GetString(), Is.EqualTo("brush"));
        Assert.That(Snapshot(resumed).GetProperty("recentMessages")[0].GetProperty("text").GetString(), Is.EqualTo("Nur hier"));
    }

    [Test]
    public async Task ARemoteActionCannotBlockTheSoloReturnPoint()
    {
        await using var fixture = new TestServerFixture();
        var root = PrepareSoloWorld(fixture.TempRoot);
        var hall = Path.Combine(root, "rooms", "hall.yaml");
        var serializer = new RoomYamlSerializer();
        var room = serializer.Deserialize(File.ReadAllText(hall));
        room.Spawns.Add(new() { Id = "other", Position = new() { X = 300, Y = 300 } });
        room.Objects!.Single(o => o.Id == "switch").Interaction!.States.Single(s => s.Id == "on").Obstacles =
        [
            new() { Id = "barrier", Points = [new() { X = 80, Y = 280 }, new() { X = 120, Y = 280 },
                new() { X = 120, Y = 320 }, new() { X = 80, Y = 320 }] }
        ];
        File.WriteAllText(hall, serializer.Serialize(room));
        var next = Path.Combine(root, "rooms", "next.yaml");
        File.WriteAllText(next, File.ReadAllText(next).Replace("to: open }",
            "to: open, effects: [{ room: hall, object: switch, state: on }] }"));
        var world = WorldPackage.Load(root);
        var rooms = new RoomService(world: world);
        var paths = new PathfindingService();
        var catalog = new WorldRuntimeCatalog([world], rooms, new RoomSessionManager(rooms, paths), paths);
        var joined = catalog.JoinSolo(world.Id, "first", "Probe", null);
        var runtime = joined.Runtime!;
        var arrival = runtime.Sessions.ChangeRoom("first", "next");
        var revision = arrival.Snapshot!.ObjectRevision;
        var result = runtime.Sessions.RequestObjectAction("first", new("next", "gate", "open", revision));
        Assert.That(result.Success, Is.False);
        Assert.That(result.Error, Does.Contain("Startpunkt"));
        Assert.That(runtime.Sessions.GetSnapshot("first")!.ObjectRevision, Is.EqualTo(revision));
        catalog.ReleaseSolo(runtime, "first");
        Assert.That(catalog.JoinSolo(world.Id, "second", "Probe", null, runtime.RunId, joined.ResumeToken).Result.Success, Is.True);
    }

    [Test]
    public async Task DetachedRunsExpireAtThirtyMinutesAndActiveRunsSurvive()
    {
        await using var fixture = new TestServerFixture();
        var world = WorldPackage.Load(PrepareSoloWorld(fixture.TempRoot));
        var clock = new TestClock();
        var rooms = new RoomService(world: world);
        var pathfinder = new PathfindingService();
        var catalog = new WorldRuntimeCatalog([world], rooms, new RoomSessionManager(rooms, pathfinder, clock), pathfinder, clock);
        var first = catalog.JoinSolo(world.Id, "first", "Probe", null);
        var active = catalog.JoinSolo(world.Id, "active", "Probe", null);
        Assert.That(first.Result.Success && active.Result.Success, Is.True);
        Assert.That(first.Runtime!.Sessions.SendChatMessage("first", "Fortschritt").Success, Is.True);
        catalog.ReleaseSolo(first.Runtime, "first");
        clock.Now += TimeSpan.FromMinutes(30) - TimeSpan.FromMilliseconds(1);
        var resumed = catalog.JoinSolo(world.Id, "second", "Probe", null, first.Runtime.RunId, first.ResumeToken);
        Assert.That(resumed.Result.Success, Is.True);
        Assert.That(resumed.Result.Snapshot!.RecentMessages.Single().Text, Is.EqualTo("Fortschritt"));
        catalog.ReleaseSolo(resumed.Runtime!, "second");
        clock.Now += TimeSpan.FromMinutes(30);
        Assert.That(catalog.JoinSolo(world.Id, "third", "Probe", null, first.Runtime.RunId, first.ResumeToken).Result.Success, Is.False);

        catalog.ReleaseSolo(active.Runtime!, "active");
        var afterLongSession = catalog.JoinSolo(world.Id, "fourth", "Probe", null, active.Runtime!.RunId, active.ResumeToken);
        Assert.That(afterLongSession.Result.Success, Is.True);
        Assert.That(catalog.ResetSolo(world.Id), Is.EqualTo(new[] { "fourth" }));
        Assert.That(afterLongSession.Runtime!.Sessions.GetPlayer("fourth"), Is.Null);
        Assert.That(catalog.JoinSolo(world.Id, "fifth", "Probe", null, active.Runtime.RunId, active.ResumeToken).Result.Success, Is.False);
    }

    private static async Task<IPage> Open(IBrowser browser, string url)
    {
        var page = await browser.NewPageAsync();
        await page.GotoAsync(url);
        await page.WaitForFunctionAsync("() => window.signalR");
        await page.EvaluateAsync("""
            async () => {
                window.soloEvents = [];
                window.soloHub = new signalR.HubConnectionBuilder().withUrl('/hub/room').build();
                for (const name of ['UserJoined', 'ChatMessageReceived', 'PlayerMoved', 'ObjectStatesChanged'])
                    soloHub.on(name, () => soloEvents.push(name));
                soloHub.on('NpcMovement', ({ npcs }) => {
                    if (npcs.some(npc => npc.position.x > 50 || npc.motion?.route.length > 1))
                        soloEvents.push('NpcMovement');
                });
                await soloHub.start();
            }
            """);
        return page;
    }

    private static Task<JsonElement> Join(IPage page, string? runId = null, string? resumeToken = null) =>
        Invoke(page, "JoinRoom", new { worldId = "interactions", roomId = "hall", displayName = "Probe", runId, resumeToken });

    private static Task<JsonElement> Invoke(IPage page, string method, object request) =>
        page.EvaluateAsync<JsonElement>("({ method, request }) => soloHub.invoke(method, request)", new { method, request });

    private static bool Success(JsonElement result) => result.GetProperty("success").GetBoolean();
    private static JsonElement Snapshot(JsonElement result) => result.GetProperty("snapshot");
    private static string? ChairState(JsonElement result) =>
        Snapshot(result).GetProperty("objectStates").EnumerateArray()
            .Single(state => state.GetProperty("objectId").GetString() == "chair").GetProperty("stateId").GetString();

    private static string PrepareSoloWorld(string tempRoot)
    {
        var source = Path.GetFullPath(Path.Combine(TestContext.CurrentContext.TestDirectory, "../../../../../tests/Fixtures/interactions"));
        var world = Path.Combine(tempRoot, "world");
        foreach (var file in Directory.GetFiles(source, "*", SearchOption.AllDirectories))
        {
            var destination = Path.Combine(world, Path.GetRelativePath(source, file));
            Directory.CreateDirectory(Path.GetDirectoryName(destination)!);
            File.Copy(file, destination);
        }

        var manifest = Path.Combine(world, "world.yaml");
        File.WriteAllText(manifest, File.ReadAllText(manifest).Replace("1.6.0", "1.18.0", StringComparison.Ordinal) + "\nplayMode: solo\n");
        var hall = Path.Combine(world, "rooms", "hall.yaml");
        var serializer = new RoomYamlSerializer();
        const string brush = "inventoryItem: { id: brush, name: Pinsel, description: Ein letzter Pinsel, image: assets/images/table.png }, ";
        var room = serializer.Deserialize(File.ReadAllText(hall).Replace("{ id: pulled, name:", "{ id: pulled, " + brush + "name:",
            StringComparison.Ordinal));
        room.Npcs = [new("guard", "Wache", "hero", new(50, 300), new(70, 300),
            [new("hello", "Hallo", "Guten Tag"), new("bye", "Tschüss", "Auf Wiedersehen")])];
        room.Objects!.Single(obj => obj.Id == "chair").Interaction!.Actions.Single(action => action.Id == "pull")
            .NpcReaction = new ObjectNpcReaction("guard", new(500, 300));
        File.WriteAllText(hall, serializer.Serialize(room));
        return world;
    }

    private sealed class TestClock : TimeProvider
    {
        public DateTimeOffset Now { get; set; } = DateTimeOffset.UnixEpoch;
        public override DateTimeOffset GetUtcNow() => Now;
    }
}
