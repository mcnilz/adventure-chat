using System.Text.Json;
using AdventureChat.Server.Models;
using AdventureChat.Server.Services;
using Microsoft.Playwright;
using NUnit.Framework;

namespace AdventureChat.E2ETests;

public class RequirementHubTests
{
    [TestCase(false)]
    [TestCase(true)]
    public async Task RemoteChangeCanVetoConsumptionAndOnlyOneVisitorCanCommit(bool delayed)
    {
        await using var server = new TestServerFixture(externalWorld: true);
        PrepareWorld(server.CopyFixtureWorld("interactions"), delayed);
        await server.StartAsync();
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync();
        var page = await browser.NewPageAsync();
        await page.GotoAsync(server.BaseUrl);
        var result = await page.EvaluateAsync<JsonElement>("""
            async delayed => {
                const clients = Array.from({length:3}, () =>
                    new signalR.HubConnectionBuilder().withUrl('/hub/room').build());
                const [operator, a, b] = clients;
                const act = (c, roomId, objectId, actionId, expectedRevision) =>
                    c.invoke('RequestObjectAction', {roomId, objectId, actionId, expectedRevision});
                const gate = (c, rev) => act(c, 'next', 'gate', 'open', rev);
                let hall, next, feedback;
                operator.on('ObjectStatesChanged', view => hall = view);
                a.on('ObjectStatesChanged', view => next = view);
                a.on('ObjectActionFeedback', event => feedback = event.message);
                const power = id => act(operator, 'hall', 'switch', id, hall?.revision ?? 0);
                const wait = async predicate => {
                    const deadline = Date.now() + 7000;
                    while (!predicate()) {
                        if (Date.now() > deadline) throw Error(JSON.stringify({hall, next, feedback}));
                        await new Promise(resolve => setTimeout(resolve, 20));
                    }
                };
                try {
                    for (const c of clients) {
                        await c.start();
                        const join = await c.invoke('JoinRoom', {worldId:'interactions', roomId:'hall', displayName:'Test'});
                        if (!join.success) throw Error(join.error);
                        if (c !== operator) await c.invoke('ChangeRoom', {exitId:'next'});
                    }
                    const missing = await gate(a, 0);
                    await act(operator, 'hall', 'chair', 'pull', 0);
                    await wait(() => next?.inventory.length === 1 && hall?.inventory.length === 1);
                    const noPower = await gate(a, next.revision);
                    await power('switch-on');
                    const stale = await gate(a, 0);
                    let interrupted;
                    if (delayed) {
                        const started = await gate(a, next.revision);
                        if (!started.pending) throw Error(JSON.stringify(started));
                        await power('switch-off');
                        await wait(() => feedback && !next.players.some(p => p.actorAnimation));
                        interrupted = {feedback, state:next.states[0].stateId, count:hall.inventory.length};
                        await power('switch-on');
                    }
                    const before = await power('check');
                    const rev = next.revision;
                    const race = await Promise.all([gate(a, rev), gate(b, rev)]);
                    await wait(() => next.states[0].stateId === 'open' && hall.inventory.length === 0);
                    const after = await power('check');
                    const indirect = await power('indirect');
                    return {missing, noPower, stale, interrupted, before, race, after, indirect,
                        chair:hall.states.find(s => s.objectId === 'chair').stateId};
                } finally {
                    await Promise.all(clients.map(c => c.stop()));
                }
            }
            """, delayed);
        string? Error(string name) => result.GetProperty(name).GetProperty("error").GetString();
        Assert.That(Error("missing"), Is.EqualTo("Die Marke fehlt."));
        Assert.That(Error("noPower"), Is.EqualTo("Strom fehlt."));
        Assert.That(Error("stale"), Does.Contain("geändert"));
        Assert.That(Error("before"), Is.EqualTo("Noch keine Freigabe."));
        if (delayed)
        {
            var interrupted = result.GetProperty("interrupted");
            Assert.That(interrupted.GetProperty("feedback").GetString(), Is.EqualTo("Strom fehlt."));
            Assert.That(interrupted.GetProperty("state").GetString(), Is.EqualTo("closed"));
            Assert.That(interrupted.GetProperty("count").GetInt32(), Is.EqualTo(1));
        }
        Assert.That(result.GetProperty("race").EnumerateArray().Count(r => r.GetProperty("success").GetBoolean()), Is.EqualTo(1));
        Assert.That(result.GetProperty("chair").GetString(), Is.EqualTo("table"));
        Assert.That(result.GetProperty("after").GetProperty("success").GetBoolean(), Is.True);
        Assert.That(Error("indirect"), Is.EqualTo("Nicht von Hand zurückgeschoben."));
    }

    private static void PrepareWorld(string root, bool delayed)
    {
        var manifest = Path.Combine(root, "world.yaml");
        File.WriteAllText(manifest, File.ReadAllText(manifest).Replace("1.6.0", "1.20.0"));
        var serializer = new RoomYamlSerializer();
        var hallFile = Path.Combine(root, "rooms/hall.yaml");
        var hall = serializer.Deserialize(File.ReadAllText(hallFile));
        var chair = hall.Objects!.Single(o => o.Id == "chair").Interaction!;
        chair.States.Single(s => s.Id == "pulled").InventoryItem = new("token", "Marke", "Messing", "assets/images/table.png");
        chair.Actions.Single(a => a.Id == "push").GrantDiscovery = "pushed";
        var power = hall.Objects!.Single(o => o.Id == "switch").Interaction!;
        foreach (var action in power.Actions) action.Effects = null;
        power.Actions.Add(new() { Id = "check", Name = "Benutzen", From = "on", To = "on",
            Requirements = [new() { Hint = "Noch keine Freigabe.", AnyOf = [new() { Discovery = "approved" }] }] });
        power.Actions.Add(new() { Id = "indirect", Name = "Drücken", From = "on", To = "on",
            Requirements = [new() { Hint = "Nicht von Hand zurückgeschoben.", AnyOf = [new() { Discovery = "pushed" }] }] });
        File.WriteAllText(hallFile, serializer.Serialize(hall));

        var gateFile = Path.Combine(root, "rooms/next.yaml");
        var next = serializer.Deserialize(File.ReadAllText(gateFile));
        var open = next.Objects!.Single().Interaction!.Actions.Single(a => a.Id == "open");
        open.Requirements = [
            new() { Hint = "Die Marke fehlt.", AnyOf = [new() { Item = "token" }] },
            new() { Hint = "Strom fehlt.", AnyOf = [new() { Room = "hall", Object = "switch", State = "on" }] }
        ];
        open.Effects = [new() { Room = "hall", Object = "chair", State = "table" }];
        open.GrantDiscovery = "approved";
        if (delayed) open.ActorAnimation = new() { Point = 0, Direction = "down", DurationMs = 1200 };
        File.WriteAllText(gateFile, serializer.Serialize(next));
    }
}
