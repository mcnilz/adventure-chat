using Microsoft.Playwright;
using NUnit.Framework;
using static AdventureChat.E2ETests.GameAudioTests;
using static AdventureChat.E2ETests.ReferenceWorkshopTests;

namespace AdventureChat.E2ETests;

public class AudioEnvironmentTests
{
    private static async Task<IPage> Listen(IBrowser browser, string url)
    {
        var page = await AudioPage(browser);
        await Enter(page, url);
        await page.ClickAsync("#audio-controls summary");
        await page.CheckAsync("#audio-effects");
        await page.ClickAsync("#audio-controls summary");
        await page.WaitForFunctionAsync("players[0].state.status === 'playing'");
        // Identify the sound that actually starts by comparing its PCM with
        // ChipCadence renders of the published files. No game hooks required.
        await page.EvaluateAsync("""
            async () => {
                const {loadSong, renderSong} = await import('chipcadence');
                const names = ['clock-tick', 'clock-tock', ...['wood','stone','grass','earth']
                    .flatMap(m => ['a','b'].map(v => 'step-'+m+'-'+v))];
                const signature = data => [250, 500, 800, 1000, 1500].map(i => data[i]).join('/');
                const clips = new Map();
                for (const name of names) {
                    const file = await fetch('/js/audio-assets/reference/'+name+'.txt');
                    const song = await loadSong(await file.text());
                    clips.set(signature(renderSong(song.value, {tailSeconds:0.1}).left), name);
                }
                const start = AudioBufferSourceNode.prototype.start;
                AudioBufferSourceNode.prototype.start = function(...args) {
                    const name = clips.get(signature(this.buffer.getChannelData(0)));
                    start.apply(this, args);
                    events.push(['clip', name, this.context.currentTime, this.context === processor.context]);
                };
                window.sounds = prefix => events.filter(([key, name]) =>
                    key === 'clip' && name?.startsWith(prefix)).map(e => e[1]);
            }
            """);
        return page;
    }

    private static async Task Walk(IPage page, int x, int y)
    {
        Assert.That(await page.EvaluateAsync<bool>("""
            async point => (await window.__ADVENTURE_GAME__.setTarget(point)).accepted
            """, new { x, y }), Is.True);
        await Arrive(page, x, y);
    }

    private static async Task Arrive(IPage page, int x, int y)
    {
        await page.WaitForFunctionAsync("""
            ([x,y]) => {
                const {state, position} = window.__ADVENTURE_GAME__.character;
                return state === 'idle' && Math.hypot(position.x-x, position.y-y) < 2;
            }
            """, new[] { x, y });
    }

    [Test]
    public async Task BrokenClipDoesNotInterruptWalkingOrTheWorklet()
    {
        await using var server = CreateReferenceCopy();
        await server.StartAsync();
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Headless = true });
        var page = await Listen(browser, server.BaseUrl);
        var errors = new List<string>();
        page.PageError += (_, error) => errors.Add(error);
        await page.EvaluateAsync("""
            () => {
                window.attempts = 0;
                AudioBufferSourceNode.prototype.start = function() {
                    attempts++;
                    throw new DOMException('Unavailable source', 'InvalidStateError');
                };
            }
            """);
        await DynamicNavigationTests.ClickCanvas(page, 535, 330);
        await page.WaitForFunctionAsync("attempts > 0", options: new() { Timeout = 4000 });
        await page.WaitForFunctionAsync("window.__ADVENTURE_GAME__.character.position.x > 520",
            options: new() { Timeout = 6000 });
        Assert.That(errors, Is.Empty);
        Assert.That(await page.EvaluateAsync<string>("players[0].state.status"), Is.EqualTo("playing"));
    }

    [Test]
    public async Task PendulumTicksOnlyNearTheClockAndObeysTheEffectsSwitch()
    {
        await using var server = CreateReferenceCopy();
        await server.StartAsync();
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Headless = true });
        var page = await Listen(browser, server.BaseUrl);
        await Walk(page, 288, 240);
        await page.WaitForFunctionAsync("sounds('clock-').length >= 2", options: new() { Timeout = 5000 });
        Assert.That(await page.EvaluateAsync<string[]>("sounds('clock-').slice(0,2)"),
            Is.EqualTo(new[] { "clock-tick", "clock-tock" }));
        Assert.That(await page.EvaluateAsync<double>("""
            () => {
                const times = events.filter(e => e[0] === 'clip' && e[1]?.startsWith('clock-')).map(e => e[2]);
                return times[1]-times[0];
            }
            """), Is.InRange(0.8, 1.2));
        await page.ClickAsync("#audio-controls summary");
        await page.UncheckAsync("#audio-effects");
        await page.EvaluateAsync("events.length = 0");
        await page.WaitForTimeoutAsync(1300);
        Assert.That(await page.EvaluateAsync<string[]>("sounds('clock-')"), Is.Empty);
        await page.CheckAsync("#audio-effects");
        await Walk(page, 530, 252);
        await page.EvaluateAsync("events.length = 0");
        await page.WaitForTimeoutAsync(1300);
        Assert.That(await page.EvaluateAsync<string[]>("sounds('clock-')"), Is.Empty);
        // Walk past the clock without stopping underneath it.
        await Walk(page, 435, 234);
        await Walk(page, 195, 234);
        Assert.That(await page.EvaluateAsync<string[]>("sounds('clock-')"), Has.Length.EqualTo(1));
    }

    [TestCase("tour-map", 1068, 175, 1068, 80, "stone", "grass")]
    [TestCase("tour-depth", 70, 282, 320, 180, "earth", "stone")]
    public async Task FootfallsChangeOnOneContinuousWalk(string room, int x, int y, int endX, int endY,
        string from, string to)
    {
        await using var server = CreateReferenceCopy();
        var manifest = Path.Combine(server.TempRoot, "world/world.yaml");
        File.WriteAllText(manifest, File.ReadAllText(manifest).Replace("startRoom: lounge", $"startRoom: {room}"));
        await server.StartAsync();
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Headless = true });
        var page = await Listen(browser, server.BaseUrl);
        await Walk(page, x, y);
        await page.EvaluateAsync("events.length = 0");
        await DynamicNavigationTests.ClickCanvas(page, room == "tour-map" ? endX - 640 : endX, endY);
        await Arrive(page, endX, endY);
        var steps = await page.EvaluateAsync<string[]>("sounds('step-')");
        Assert.That(steps.FirstOrDefault(), Does.StartWith($"step-{from}-"));
        Assert.That(steps.LastOrDefault(), Does.StartWith($"step-{to}-"));
        Assert.That(await page.EvaluateAsync<string[]>("sounds('clock-')"), Is.Empty);
    }

    [TestCase("lounge")]
    [TestCase("workshop")]
    public async Task OnlyLocalWalkingProducesSpacedAlternatingStepsAndStoppingEndsThem(string room)
    {
        await using var server = CreateReferenceCopy();
        var manifest = Path.Combine(server.TempRoot, "world/world.yaml");
        File.WriteAllText(manifest, File.ReadAllText(manifest).Replace("startRoom: lounge", $"startRoom: {room}"));
        await server.StartAsync();
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Headless = true });
        var page = await Listen(browser, server.BaseUrl);
        var peer = await Listen(browser, server.BaseUrl);
        await DynamicNavigationTests.ClickCanvas(page, 535, 330);
        await Arrive(page, 535, 330);
        var steps = await page.EvaluateAsync<string[]>("sounds('step-')");
        Assert.That(steps.Length, Is.InRange(4, 12));
        Assert.That(steps, Is.EqualTo(Enumerable.Range(0, steps.Length)
            .Select(i => i % 2 == 0 ? "step-wood-a" : "step-wood-b")));
        Assert.That(await page.EvaluateAsync<bool>("""
            () => events.filter(e => e[0] === 'clip').every((e, i, clips) =>
                e[3] && (!i || (e[2]-clips[i-1][2] > 0.25 && e[2]-clips[i-1][2] < 0.75)))
            """), Is.True);
        Assert.That(await peer.EvaluateAsync<string[]>("sounds('step-')"), Is.Empty);
        await Walk(peer, 360, 330);
        Assert.That(await page.EvaluateAsync<string[]>("sounds('step-')"), Is.EqualTo(steps));
        await page.ClickAsync("#audio-controls summary");
        await page.UncheckAsync("#audio-effects");
        await Walk(page, 180, 320);
        Assert.That(await page.EvaluateAsync<string[]>("sounds('step-')"), Is.EqualTo(steps));
    }
}
