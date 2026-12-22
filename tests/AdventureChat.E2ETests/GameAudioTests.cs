using Microsoft.Playwright;
using NUnit.Framework;
using static AdventureChat.E2ETests.ReferenceWorkshopTests;

namespace AdventureChat.E2ETests;

public class GameAudioTests
{
    [Test]
    public async Task EffectsPlayIndependentlyWithMissingBellAndMutedMusic()
    {
        await using var server = CreateReferenceCopy();
        await server.StartAsync();
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Headless = true });
        var page = await AudioPage(browser);
        await page.RouteAsync("**/bell.txt", r => r.AbortAsync());
        await Enter(page, server.BaseUrl);
        await page.ClickAsync("#audio-controls summary");
        await page.FillAsync("#audio-effects-volume", "75");
        await page.CheckAsync("#audio-effects");
        await page.WaitForFunctionAsync("players[0].state.frame > 8000");
        Assert.That(await page.EvaluateAsync<double>("peak()"), Is.Zero);
        Assert.That(await page.EvaluateAsync<double>("events.filter(e => e[0] === 'setSfxGain').at(-1)[1]"),
            Is.EqualTo(0.75));
        await page.ClickAsync("#game-scale");
        await page.WaitForFunctionAsync("peak() > 0.001");
        await page.ClickAsync("#audio-controls summary");
        await page.UncheckAsync("#audio-effects");
        await page.WaitForFunctionAsync("peak() === 0");
        await page.ClickAsync("#game-scale");
        Assert.That(await page.EvaluateAsync<int>("events.filter(e => e[0] === 'playSfx').length"), Is.EqualTo(1));
    }

    [Test]
    public async Task OnlyTheVisitorOpeningTheChestHearsTheCueAndTheMixerHonoursMute()
    {
        await using var server = CreateReferenceCopy();
        await server.StartAsync();
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Headless = true });
        var player = await AudioPage(browser);
        var peer = await AudioPage(browser);
        foreach (var page in new[] { player, peer })
        {
            await Enter(page, server.BaseUrl);
            await page.ClickAsync("#audio-controls summary");
            await page.CheckAsync("#audio-music");
            await page.WaitForFunctionAsync("players[0].state.status === 'playing' && peak() > 0.001");
        }
        await player.UncheckAsync("#audio-music");
        await player.WaitForFunctionAsync("peak() === 0");
        await player.CheckAsync("#audio-music");
        await player.FillAsync("#audio-music-volume", "30");
        await player.WaitForFunctionAsync("peak() > 0.001");
        Assert.That(await player.EvaluateAsync<double>("events.filter(e => e[0] === 'setMusicGain').at(-1)[1]"),
            Is.EqualTo(0.3));
        await player.ClickAsync("#audio-controls summary");
        await peer.CheckAsync("#audio-effects");
        await peer.ClickAsync("#audio-controls summary");
        foreach (var (verb, state) in new[] { ("Ziehen", "one"), ("Drücken", "two"), ("Ziehen", "ready"), ("Öffnen", "open") })
        {
            await Verb(player, verb, (477, 266));
            await peer.WaitForFunctionAsync("s => window.__ADVENTURE_GAME__.state.objectStates.get('captains-chest') === s", state);
            await Assertions.Expect(player.Locator("#verb-bar [data-verb=walk]")).ToHaveAttributeAsync("aria-pressed", "true");
        }
        await player.WaitForFunctionAsync("players[0].state.cue === 'treasure'");
        await player.WaitForFunctionAsync("!players[0].state.cue && players[0].state.scene === 'lounge'");
        Assert.That(await player.EvaluateAsync<int>("events.filter(e => e[0] === 'playSfx').length"), Is.Zero);
        await DynamicNavigationTests.ClickCanvas(player, 572, 215);
        await player.WaitForFunctionAsync("players[0].state.scene === 'garden' && !players[0].state.bridge");
        Assert.That(await peer.EvaluateAsync<string>("players[0].state.scene"), Is.EqualTo("lounge"));
        Assert.That(await peer.EvaluateAsync<int>("events.filter(e => ['playCue','playSfx'].includes(e[0])).length"), Is.Zero);
    }

    [TestCase("missing")]
    [TestCase("invalid")]
    [TestCase("unsupported")]
    [TestCase("module")]
    [TestCase("worklet")]
    public async Task GameKeepsChatAndMovementWhenAudioFails(string failure)
    {
        await using var server = CreateReferenceCopy();
        await server.StartAsync();
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Headless = true });
        var page = await browser.NewPageAsync();
        var errors = new List<string>();
        page.PageError += (_, error) => errors.Add(error);
        if (failure == "unsupported")
            await page.AddInitScriptAsync("window.AudioWorkletNode = undefined");
        else if (failure == "module")
            await page.RouteAsync("**/chipcadence/browser/index.js", r => r.AbortAsync());
        else if (failure == "worklet")
            File.Delete(Path.Combine(server.TempRoot, "wwwroot/js/lib/chipcadence/browser/worklet.js"));
        else
            await page.RouteAsync("**/rooms.txt", r => r.FulfillAsync(new()
            {
                Status = failure == "missing" ? 404 : 200, Body = "kind: broken", ContentType = "text/plain"
            }));
        await Enter(page, server.BaseUrl);
        await page.ClickAsync("#audio-controls summary");
        if (failure == "worklet") await page.CheckAsync("#audio-music");
        await Assertions.Expect(page.Locator("#audio-status")).ToHaveTextAsync("Audio ist nicht verfügbar.");
        await Assertions.Expect(page.Locator("#audio-music")).ToBeDisabledAsync();
        await page.FillAsync("#chat-input", "Noch da?");
        await page.PressAsync("#chat-input", "Enter");
        await Assertions.Expect(page.Locator("#chat-messages")).ToContainTextAsync("Noch da?");
        await DynamicNavigationTests.ClickCanvas(page, 572, 215);
        await page.WaitForFunctionAsync("window.__ADVENTURE_GAME__.room.id === 'garden'");
        Assert.That(errors, Is.Empty);
    }

    [Test]
    public async Task EarlierReferenceReleaseDoesNotLoadAudioDespiteMatchingRoomAndWorldIds()
    {
        await using var server = new TestServerFixture(externalWorld: true);
        await server.StartAsync();
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Headless = true });
        var page = await browser.NewPageAsync();
        var requests = new List<string>();
        page.Request += (_, request) => requests.Add(request.Url);
        await Enter(page, server.BaseUrl);
        await Assertions.Expect(page.Locator("#audio-controls")).ToHaveCountAsync(0);
        Assert.That(requests.Any(url => url.Contains("/audio-assets/") || url.Contains("/chipcadence/")), Is.False);
    }

    [Test]
    public async Task BellMixesWithMusicOnceAndReconnectDoesNotReplayIt()
    {
        await using var server = CreateReferenceCopy();
        await server.StartAsync();
        await using var proxy = new InterruptibleProxy(server.BaseUrl);
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Headless = true });
        var page = await AudioPage(browser);
        await Enter(page, proxy.BaseUrl);
        await page.ClickAsync("#audio-controls summary");
        await page.CheckAsync("#audio-music");
        await page.CheckAsync("#audio-effects");
        await page.WaitForFunctionAsync("players[0].state.status === 'playing'");
        await page.ClickAsync("#audio-controls summary");
        await Verb(page, "Drücken", (203, 240));
        await page.WaitForFunctionAsync("events.some(e => e[1] === 'The lounge counter bell') && players[0].state.activeSfx > 0 && players[0].state.status === 'playing'",
            options: new() { Timeout = 8000 });
        var oldSession = await page.EvaluateAsync<string>("window.__ADVENTURE_GAME__.sessionId");
        proxy.Interrupt();
        await page.WaitForFunctionAsync("""
            old => window.__ADVENTURE_GAME__.connectionStatus === 'connected'
                && window.__ADVENTURE_GAME__.sessionId !== old
                && window.__ADVENTURE_GAME__.state.objectStates.get('bell') === 'rung'
            """, oldSession);
        Assert.That(await page.EvaluateAsync<string[]>("events.filter(e => e[0] === 'playSfx' && !e[1].startsWith('step-')).map(e => e[1])"),
            Is.EqualTo(new[] { "The lounge counter bell" }));
        Assert.That(await page.EvaluateAsync<bool>("events.some(e => e[1] === 'The lounge counter bell' && e[3] === undefined)"), Is.True);
        Assert.That(await page.EvaluateAsync<int>("events.filter(e => e[0] === 'setScene').length"), Is.EqualTo(1));
    }

    // Observe the library's public browser boundary. The original player and worklet still render.
    internal static async Task<IPage> AudioPage(IBrowser browser)
    {
        var page = await browser.NewPageAsync();
        await page.AddInitScriptAsync("""
            window.processors = [];
            window.AudioWorkletNode = class extends AudioWorkletNode {
                constructor(context, name, options) {
                    super(context, name, options);
                    window.processor = this;
                    const meter = context.createAnalyser();
                    this.connect(meter);
                    window.processors.push(meter);
                }
            };
            window.peak = () => {
                const samples = new Float32Array(2048);
                processors[0].getFloatTimeDomainData(samples);
                return Math.max(...samples.map(Math.abs));
            };
            """);
        await page.RouteAsync("**/js/lib/chipcadence/browser/index.js", route => route.FulfillAsync(new()
        {
            ContentType = "text/javascript",
            Body = """
                import { createPlayer as original } from './index.js?original';
                window.players = [];
                window.events = [];
                window.diagnostics = [];
                export function createPlayer(options) {
                    const player = original({...options, onDiagnostic(d) {
                        diagnostics.push(d.code);
                        options.onDiagnostic?.(d);
                    }});
                    window.players.push(player);
                    return new Proxy(player, {
                        get(target, key) {
                            if (!['setScene', 'playCue', 'playSfx', 'setMusicGain', 'setSfxGain'].includes(key))
                                return target[key];
                            return (...args) => {
                                window.events.push(key === 'playSfx'
                                    ? [key, args[0].title, processor.context.currentTime, args[1]?.tailSeconds, player.state.activeSfx]
                                    : [key, args[0]]);
                                return target[key](...args);
                            };
                        }
                    });
                }
                """
        }));
        return page;
    }

    internal static async Task Enter(IPage page, string url)
    {
        await page.GotoAsync(url);
        await page.FillAsync("#player-name", "Toni");
        await page.ClickAsync("#world-enter");
        await page.WaitForFunctionAsync("window.__ADVENTURE_GAME__?.connectionStatus === 'connected'");
    }

    [Test]
    public async Task MusicStartsByGestureAndFollowsTheLastSnapshotWithoutRestarting()
    {
        await using var server = CreateReferenceCopy();
        await server.StartAsync();
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Headless = true });
        var page = await AudioPage(browser);
        await Enter(page, server.BaseUrl);
        await Assertions.Expect(page.Locator("#audio-controls")).ToBeVisibleAsync();
        await page.ClickAsync("#audio-controls summary");
        await Assertions.Expect(page.Locator("#audio-music")).ToBeEnabledAsync();
        Assert.That(await page.EvaluateAsync<int>("processors.length"), Is.Zero);
        await page.CheckAsync("#audio-music");
        await page.WaitForFunctionAsync("players[0].state.scene === 'lounge' && players[0].state.frame > 1000");
        await page.WaitForFunctionAsync("peak() > 0.001");
        var frame = await page.EvaluateAsync<int>("players[0].state.frame");
        await page.EvaluateAsync("""
            async () => {
                const game = window.__ADVENTURE_GAME__;
                const rooms = await Promise.all(['garden','workshop','harbour','tour-map','tour-depth','tour-combined','lounge']
                  .map(id => fetch('/api/worlds/reference/rooms/'+id).then(r => r.json())));
                window.visit = id => game.applyRoomSnapshot({roomId:id, room:rooms.find(r => r.id === id),
                    players:[], yourSessionId:game.sessionId, objectStates:[]});
                for (const id of ['lounge','garden','garden','workshop','lounge','harbour']) visit(id);
            }
            """);
        await page.WaitForFunctionAsync("players[0].state.scene === 'harbour' && !players[0].state.bridge");
        Assert.That(await page.EvaluateAsync<string[]>("events.filter(e => e[0] === 'setScene').map(e => e[1])"),
            Is.EqualTo(new[] { "lounge", "garden", "workshop", "lounge", "harbour" }));
        await page.EvaluateAsync("visit('lounge')");
        await page.WaitForFunctionAsync("players[0].state.scene === 'lounge' && !players[0].state.bridge");
        Assert.That(await page.EvaluateAsync<int>("players[0].state.frame"), Is.GreaterThan(frame));
        Assert.That(await page.EvaluateAsync<int>("processors.length"), Is.EqualTo(1));
        Assert.That(await page.EvaluateAsync<int>("players.length"), Is.EqualTo(1));
        await page.EvaluateAsync("window.__ADVENTURE_GAME__.stop()");
        await page.WaitForFunctionAsync("players[0].state.status === 'disposed'");
    }

    [Test]
    public async Task GameServesLocalNativeModulesLicenseAndWorklet()
    {
        await using var server = CreateReferenceCopy();
        await server.StartAsync();
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Headless = true });
        var page = await browser.NewPageAsync();
        await page.GotoAsync(server.BaseUrl);
        Assert.That(await page.EvaluateAsync<string>("""
            async () => {
                const { LIBRARY_VERSION, FORMAT_VERSION } = await import('chipcadence');
                const { createPlayer } = await import('chipcadence/browser');
                const license = await fetch('/js/lib/chipcadence/LICENSE.txt');
                const worklet = await fetch('/js/lib/chipcadence/browser/worklet.js');
                if (!worklet.ok || !license.ok || !(await license.text()).includes('MIT License')) return 'assets missing';
                return [LIBRARY_VERSION, FORMAT_VERSION, typeof createPlayer].join('/');
            }
            """), Is.EqualTo("0.3.1/1.1.0/function"));
    }
}
