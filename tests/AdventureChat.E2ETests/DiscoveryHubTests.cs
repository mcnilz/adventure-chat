using System.Text.Json;
using Microsoft.Playwright;
using NUnit.Framework;

namespace AdventureChat.E2ETests;

public class DiscoveryHubTests
{
    [Test]
    public async Task OnlyOneFirstObservationPerRunEvenAcrossRoomsAndConcurrentRequests()
    {
        await using var server = new TestServerFixture(externalWorld: true);
        var root = server.CopyFixtureWorld("interactions");
        var manifest = Path.Combine(root, "world.yaml");
        File.WriteAllText(manifest, File.ReadAllText(manifest).Replace("1.6.0", "1.19.0") + "\nplayMode: shared\n");
        foreach (var room in new[] { "hall", "next" })
            File.AppendAllText(Path.Combine(root, "rooms", room + ".yaml"), $$"""

                details:
                  - name: Wappen
                    x: 30
                    y: 30
                    width: 40
                    height: 40
                    description: Ein roter Fuchs.
                    discovery: { id: fox, knownDescription: Bekanntes Wappen in {{room}}. }
                """);

        await server.StartAsync();
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync();
        var page = await browser.NewPageAsync();
        await page.GotoAsync(server.BaseUrl);
        var result = await page.EvaluateAsync<JsonElement>("""
            async () => {
                const clients = Array.from({length: 3}, () =>
                    new signalR.HubConnectionBuilder().withUrl('/hub/room').build());
                const [a, b, solo] = clients;
                const examine = (c, room = 'hall', id = 'fox') => c.invoke('ExamineDetail', room, id);
                try {
                    await Promise.all(clients.map(c => c.start()));
                    const beforeJoin = await examine(a);
                    for (const c of clients) {
                        const join = await c.invoke('JoinRoom', {worldId:'interactions', roomId:'hall',
                            displayName:'Probe', playMode:c === solo ? 'solo' : 'shared'});
                        if (!join.success) throw Error(join.error);
                    }
                    const wrongRoom = await examine(a, 'next');
                    const unknown = await examine(a, 'hall', 'wolf');
                    const race = await Promise.all([examine(a), examine(b)]);
                    const repeat = await examine(a);
                    const change = await b.invoke('ChangeRoom', {exitId:'next'});
                    if (!change.success) throw Error(change.error);
                    return {beforeJoin, wrongRoom, unknown, race, repeat,
                        next:await examine(b, 'next'), separate:await examine(solo)};
                } finally {
                    await Promise.all(clients.map(c => c.stop()));
                }
            }
            """);
        foreach (var rejected in new[] { "beforeJoin", "wrongRoom", "unknown" })
            Assert.That(result.GetProperty(rejected).ValueKind, Is.EqualTo(JsonValueKind.Null), rejected);
        Assert.That(result.GetProperty("race").EnumerateArray().Select(value => value.GetString()),
            Is.EquivalentTo(new[] { "Ein roter Fuchs.", "Bekanntes Wappen in hall." }));
        Assert.That(result.GetProperty("repeat").GetString(), Is.EqualTo("Bekanntes Wappen in hall."));
        Assert.That(result.GetProperty("next").GetString(), Is.EqualTo("Bekanntes Wappen in next."));
        Assert.That(result.GetProperty("separate").GetString(), Is.EqualTo("Ein roter Fuchs."));
    }
}
