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
        await page.EvaluateAsync("""
            () => {
                window.sounds = prefix => events.filter(([key, name]) =>
                    key === 'playSfx' && name.startsWith(prefix)).map(e => e[1]);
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
    public async Task SuspendedAudioDoesNotQueueFootstepsOrResumeItself()
    {
        await using var server = CreateReferenceCopy();
        await server.StartAsync();
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Headless = true });
        var page = await Listen(browser, server.BaseUrl);
        await page.EvaluateAsync("processor.context.suspend()");
        await Walk(page, 535, 330);
        Assert.That(await page.EvaluateAsync<string[]>("sounds('step-')"), Is.Empty);
        Assert.That(await page.EvaluateAsync<string>("processor.context.state"), Is.EqualTo("suspended"));
        await page.EvaluateAsync("processor.context.resume()");
        await Walk(page, 180, 320);
        Assert.That(await page.EvaluateAsync<string[]>("sounds('step-')"), Is.Not.Empty);
        await CheckShortEffects(page);
    }

    [Test]
    public async Task ClockAndFootstepsShareTheWorkletWithAnAction()
    {
        await using var server = CreateReferenceCopy();
        await server.StartAsync();
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Headless = true });
        var page = await Listen(browser, server.BaseUrl);
        await Verb(page, "Drücken", (203, 240));
        await page.WaitForFunctionAsync("sounds('The lounge counter bell').length === 1");
        await Walk(page, 210, 234);
        await page.EvaluateAsync("events.length = 0");
        await Walk(page, 435, 234);
        Assert.That(await page.EvaluateAsync<string[]>("sounds('step-')"), Has.Length.GreaterThanOrEqualTo(3));
        Assert.That(await page.EvaluateAsync<string[]>("sounds('clock-')"), Has.Length.EqualTo(1));
        Assert.That(await page.EvaluateAsync<bool>("events.some(e => e[0] === 'playSfx' && e[4] >= 1)"), Is.True);
        await CheckShortEffects(page);
    }

    [Test]
    public async Task RejectedFootstepDoesNotInterruptWalkingOrTheWorklet()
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
                const play = players[0].playSfx.bind(players[0]);
                players[0].playSfx = (...args) => {
                    if (++attempts === 1) return Promise.reject(new Error('Unavailable step'));
                    return play(...args);
                };
            }
            """);
        await DynamicNavigationTests.ClickCanvas(page, 535, 330);
        await page.WaitForFunctionAsync("attempts > 1 && peak() > 0.001", options: new() { Timeout = 4000 });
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
                const times = events.filter(e => e[0] === 'playSfx' && e[1].startsWith('clock-')).map(e => e[2]);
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
        await CheckShortEffects(page);
    }

    private static async Task CheckShortEffects(IPage page)
    {
        await page.WaitForFunctionAsync("players[0].state.activeSfx === 0", options: new() { Timeout = 1200 });
        Assert.That(await page.EvaluateAsync<bool>("""
            () => players.length === 1 && processors.length === 1
                && events.filter(e => e[0] === 'playSfx').every(e => e[3] === 0.1)
            """), Is.True);
        Assert.That(await page.EvaluateAsync<string[]>("diagnostics"), Does.Not.Contain("WORKLET_COMMAND_FAILED"));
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
        await CheckShortEffects(page);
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
        await page.WaitForFunctionAsync("peak() > 0.001", options: new() { Timeout = 4000 });
        await Arrive(page, 535, 330);
        var steps = await page.EvaluateAsync<string[]>("sounds('step-')");
        Assert.That(steps.Length, Is.InRange(4, 12));
        Assert.That(steps, Is.EqualTo(Enumerable.Range(0, steps.Length)
            .Select(i => i % 2 == 0 ? "step-wood-a" : "step-wood-b")));
        Assert.That(await page.EvaluateAsync<bool>("""
            () => events.filter(e => e[0] === 'playSfx').every((e, i, steps) =>
                !i || (e[2]-steps[i-1][2] > 0.25 && e[2]-steps[i-1][2] < 0.75))
            """), Is.True);
        await CheckShortEffects(page);
        Assert.That(await peer.EvaluateAsync<string[]>("sounds('step-')"), Is.Empty);
        await Walk(peer, 360, 330);
        Assert.That(await page.EvaluateAsync<string[]>("sounds('step-')"), Is.EqualTo(steps));
        await page.ClickAsync("#audio-controls summary");
        await page.UncheckAsync("#audio-effects");
        await Walk(page, 180, 320);
        Assert.That(await page.EvaluateAsync<string[]>("sounds('step-')"), Is.EqualTo(steps));
    }
}
