using System.Text.Json;
using Microsoft.Playwright;
using NUnit.Framework;

namespace AdventureChat.E2ETests;

public class SharedInventoryHubTests
{
    [TestCase(false)]
    [TestCase(true)]
    public async Task InventoryIsSharedAcrossRoomsAndReconnectAndCanBeConsumedOnce(bool animate)
    {
        await using var server = new TestServerFixture(externalWorld: true);
        var source = Path.GetFullPath(Path.Combine(TestContext.CurrentContext.TestDirectory, "../../../../../tests/Fixtures/interactions"));
        var root = Path.Combine(server.TempRoot, "world");
        foreach (var file in Directory.GetFiles(source, "*", SearchOption.AllDirectories))
        {
            var destination = Path.Combine(root, Path.GetRelativePath(source, file));
            Directory.CreateDirectory(Path.GetDirectoryName(destination)!);
            File.Copy(file, destination);
        }

        var manifest = Path.Combine(root, "world.yaml");
        File.WriteAllText(manifest, File.ReadAllText(manifest).Replace("1.6.0", "1.17.0"));
        var hall = Path.Combine(root, "rooms", "hall.yaml");
        const string key = "inventoryItem: { id: key, name: Key, description: Brass key, image: assets/images/table.png }, ";
        File.WriteAllText(hall, File.ReadAllText(hall).Replace("{ id: pulled, name:", "{ id: pulled, " + key + "name:"));
        var next = Path.Combine(root, "rooms", "next.yaml");
        var animation = animate ? ", actorAnimation: { point: 0, direction: down, durationMs: 1200 }" : "";
        File.WriteAllText(next, File.ReadAllText(next).Replace(
            "name: Öffnen, from: closed, to: open",
            "name: Öffnen, useItem: key, from: closed, to: open, effects: [{ room: hall, object: chair, state: table }]" + animation));

        await server.StartAsync();
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync();
        var page = await browser.NewPageAsync();
        await page.GotoAsync(server.BaseUrl);
        var result = await page.EvaluateAsync<JsonElement>("""
            async animate => {
                const connection = () => new signalR.HubConnectionBuilder().withUrl('/hub/room').build();
                const a = connection(), b = connection();
                const join = c => c.invoke('JoinRoom', {roomId:'hall', displayName:'Probe', worldId:'interactions'});
                const next = c => c.invoke('ChangeRoom', {exitId:'next'});
                const act = (c, roomId, objectId, actionId, expectedRevision, useItem) =>
                    c.invoke('RequestObjectAction', {roomId, objectId, actionId, expectedRevision, useItem});
                const waitUntil = async predicate => {
                    const deadline = Date.now() + 5000;
                    while (!predicate()) {
                        if (Date.now() > deadline) throw new Error('Expected SignalR event was missing');
                        await new Promise(resolve => setTimeout(resolve, 20));
                    }
                };
                try {
                    await Promise.all([a.start(), b.start()]);
                    const first = (await join(a)).snapshot;
                    await join(b);
                    const remote = (await next(b)).snapshot;
                    let aUpdate, bUpdate, feedback;
                    a.on('ObjectStatesChanged', update => { aUpdate = update; });
                    b.on('ObjectStatesChanged', update => { bUpdate = update; });
                    b.on('ObjectActionFeedback', message => { feedback = message; });
                    const unavailable = await act(b, 'next', 'gate', 'open', remote.objectRevision, 'key');
                    const unexpected = await act(a, 'hall', 'chair', 'pull', first.objectRevision, 'key');
                    const pickup = await act(a, 'hall', 'chair', 'pull', first.objectRevision);
                    await waitUntil(() => aUpdate && bUpdate);
                    const pickedUpA = aUpdate, pickedUpB = bUpdate;
                    await b.stop();
                    await b.start();
                    const rejoined = (await join(b)).snapshot;
                    const returned = (await next(b)).snapshot;
                    const wrong = await act(b, 'next', 'gate', 'open', returned.objectRevision, 'Key');
                    const omitted = await act(b, 'next', 'gate', 'open', returned.objectRevision);
                    let interrupted, withdrawn, gateAfterInterruption, restored;
                    if (animate) {
                        interrupted = await act(b, 'next', 'gate', 'open', returned.objectRevision, 'key');
                        withdrawn = await act(a, 'hall', 'chair', 'push', aUpdate.revision);
                        await waitUntil(() => feedback && bUpdate.inventory.length === 0);
                        gateAfterInterruption = bUpdate.states[0].stateId;
                        restored = await act(a, 'hall', 'chair', 'pull', aUpdate.revision);
                        await waitUntil(() => bUpdate.inventory.length === 1);
                    }
                    const consumed = await act(b, 'next', 'gate', 'open', bUpdate.revision, 'key');
                    await waitUntil(() => bUpdate.states[0].stateId === 'open' && aUpdate.inventory.length === 0);
                    const repeated = await act(b, 'next', 'gate', 'open', bUpdate.revision, 'key');
                    return {first, remote, unavailable, unexpected, pickup, pickedUpA, pickedUpB, rejoined, returned,
                        wrong, omitted, consumed, repeated, aUpdate, bUpdate, interrupted, withdrawn, gateAfterInterruption, restored};
                } finally {
                    await Promise.all([a.stop(), b.stop()]);
                }
            }
            """, animate);

        foreach (var name in new[] { "unavailable", "unexpected", "wrong", "omitted", "repeated" })
            Assert.That(result.GetProperty(name).GetProperty("success").GetBoolean(), Is.False, name);
        foreach (var name in new[] { "pickup", "consumed" })
            Assert.That(result.GetProperty(name).GetProperty("success").GetBoolean(), Is.True, name);
        foreach (var name in new[] { "first", "remote", "aUpdate", "bUpdate" })
            Assert.That(result.GetProperty(name).GetProperty("inventory").GetArrayLength(), Is.Zero, name);
        foreach (var name in new[] { "pickedUpA", "pickedUpB", "rejoined", "returned" })
        {
            var item = result.GetProperty(name).GetProperty("inventory").EnumerateArray().Single();
            Assert.That(item.GetProperty("id").GetString(), Is.EqualTo("key"), name);
            Assert.That(item.GetProperty("name").GetString(), Is.EqualTo("Key"), name);
            Assert.That(item.GetProperty("description").GetString(), Is.EqualTo("Brass key"), name);
            Assert.That(item.GetProperty("image").GetString(), Is.EqualTo("/world-assets/interactions/images/table.png"), name);
        }
        Assert.That(result.GetProperty("pickedUpB").GetProperty("revision").GetInt64(),
            Is.GreaterThan(result.GetProperty("remote").GetProperty("objectRevision").GetInt64()));
        Assert.That(result.GetProperty("aUpdate").GetProperty("states")[0].GetProperty("stateId").GetString(), Is.EqualTo("table"));
        Assert.That(result.GetProperty("bUpdate").GetProperty("states")[0].GetProperty("stateId").GetString(), Is.EqualTo("open"));
        if (animate)
        {
            Assert.That(result.GetProperty("interrupted").GetProperty("pending").GetBoolean(), Is.True);
            Assert.That(result.GetProperty("withdrawn").GetProperty("success").GetBoolean(), Is.True);
            Assert.That(result.GetProperty("gateAfterInterruption").GetString(), Is.EqualTo("closed"));
            Assert.That(result.GetProperty("restored").GetProperty("success").GetBoolean(), Is.True);
            Assert.That(result.GetProperty("consumed").GetProperty("pending").GetBoolean(), Is.True);
        }
    }
}
