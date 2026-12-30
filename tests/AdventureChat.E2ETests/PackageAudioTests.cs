using Microsoft.Playwright;
using NUnit.Framework;
using static AdventureChat.E2ETests.ReferenceWorkshopTests;
using static AdventureChat.E2ETests.NightRegattaTests;

namespace AdventureChat.E2ETests;

public class PackageAudioTests
{
    // Observe real playback, including detached Audio elements. Keep native play and decoding intact.
    private const string Observe = """
        window.starts = [];
        const play = HTMLMediaElement.prototype.play;
        HTMLMediaElement.prototype.play = function() {
          this.addEventListener('playing', () => starts.push(this), { once: true });
          return play.call(this);
        };
        """;

    [Test]
    public async Task ConfirmedActionsAreLocalAndNeverReplayedAfterReconnectOrReentry()
    {
        await using var server = new TestServerFixture(externalWorld: true);
        server.CopySampleWorld("chimes");
        await server.StartAsync();
        await using var proxy = new InterruptibleProxy(server.BaseUrl);
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync();
        var player = await Open(browser, proxy.BaseUrl);
        var visitor = await Open(browser, server.BaseUrl);
        await Enter(player);
        await Enter(visitor);
        await Mixer(player);
        await Mixer(visitor);
        await player.CheckAsync("#audio-music");
        await Playing(player, "chimes", "lights");
        await player.CheckAsync("#audio-effects");
        await visitor.CheckAsync("#audio-effects");
        await Playing(player, "chimes", "tide");
        await Playing(visitor, "chimes", "tide");
        await player.Locator("#audio-music-volume").FillAsync("25");
        await player.Locator("#audio-effects-volume").FillAsync("75");
        Assert.That(await player.EvaluateAsync<double[]>("starts.map(a => a.volume)"), Is.EqualTo(new[] { .25, .75 }));
        await Mixer(player);
        await Mixer(visitor);

        var bell = (203, 240);
        await Verb(player, "Drücke", bell);
        await player.WaitForFunctionAsync("window.__ADVENTURE_GAME__.character.speechBubble?.text.includes('Vollmond')");
        await ExpectState(player, "bell", "ready");
        await Verb(player, "Schau an", (496, 34));
        await Verb(player, "Drücke", bell);
        await Playing(player, "chimes", "bell");
        await ExpectState(visitor, "bell", "rung");
        Assert.That(await visitor.EvaluateAsync<int>("starts.length"), Is.EqualTo(1));
        var old = await player.EvaluateAsync<string>("window.__ADVENTURE_GAME__.sessionId");
        proxy.Interrupt();
        await player.WaitForFunctionAsync("""
            old => window.__ADVENTURE_GAME__.connectionStatus === 'connected' &&
              window.__ADVENTURE_GAME__.sessionId !== old
            """, old);
        await ExpectState(player, "bell", "rung");
        Assert.That(await player.EvaluateAsync<int>("starts.length"), Is.EqualTo(3));

        await player.ReloadAsync();
        await Enter(player);
        await ExpectState(player, "bell", "rung");
        Assert.That(await player.EvaluateAsync<int>("starts.length"), Is.Zero);
        await Mixer(player);
        await player.ClickAsync("#audio-activate");
        await Playing(player, "chimes", "lights");
        await Playing(player, "chimes", "tide");
        Assert.That(await player.EvaluateAsync<bool>("starts.every(a => a.loop)"), Is.True);
        await Mixer(player);
        await DynamicNavigationTests.ClickCanvas(player, 65, 200);
        await Playing(player, "chimes", "gears");
        Assert.That(await player.EvaluateAsync<bool>("starts.slice(0, 2).every(a => a.paused)"), Is.True);
    }

    [Test]
    public async Task ADelayedGestureOnlySoundsWhenItsActionCompletes()
    {
        await using var server = new TestServerFixture(externalWorld: true);
        server.CopySampleWorld("chimes");
        var room = Path.Combine(server.TempRoot, "world/rooms/quay.yaml");
        var source = Path.GetFullPath(Path.Combine(TestContext.CurrentContext.TestDirectory,
            "../../../../../worlds/reference/assets/images/workshop-mara-gesture.png"));
        File.Copy(source, Path.Combine(server.TempRoot, "world/assets/images/gesture.png"));
        File.WriteAllText(room, File.ReadAllText(room).Replace("          to: rung", """
                      to: rung
                      actorAnimation:
                        point: 0
                        direction: up
                        durationMs: 1500
                        sprites: { mara: assets/images/gesture.png }
            """));
        await server.StartAsync();
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync();
        var page = await Open(browser, server.BaseUrl);
        await page.SelectOptionAsync("#character-select", "mara");
        await Enter(page);
        await Mixer(page);
        await page.CheckAsync("#audio-effects");
        await Playing(page, "chimes", "tide");
        await Mixer(page);
        await Verb(page, "Schau an", (496, 34));
        await Verb(page, "Drücke", (203, 240));
        await page.WaitForFunctionAsync("window.__ADVENTURE_GAME__.character.actorAnimation?.durationMs === 1500");
        Assert.That(await page.EvaluateAsync<int>("starts.length"), Is.EqualTo(1));
        await Playing(page, "chimes", "bell");
        await ExpectState(page, "bell", "rung");
        Assert.That(await page.EvaluateAsync<int>("starts.length"), Is.EqualTo(2));
    }

    [Test]
    public async Task SameRoomAndFilenameInTwoWorldsResolveToTheirOwnRecordings()
    {
        await using var server = new TestServerFixture(multipleWorlds: true);
        server.CopySampleWorld("chimes");
        var source = Path.Combine(server.TempRoot, "world");
        var other = Path.Combine(server.TempRoot, "other");
        foreach (var file in Directory.GetFiles(source, "*", SearchOption.AllDirectories))
        {
            var destination = Path.Combine(other, Path.GetRelativePath(source, file));
            Directory.CreateDirectory(Path.GetDirectoryName(destination)!);
            File.Copy(file, destination);
        }
        var manifest = Path.Combine(other, "world.yaml");
        File.WriteAllText(manifest, File.ReadAllText(manifest).Replace("id: chimes", "id: echo"));
        File.Copy(Path.Combine(other, "assets/audio/bell.wav"), Path.Combine(other, "assets/audio/lights.wav"), true);
        await server.StartAsync();
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync();
        var page = await Open(browser, server.BaseUrl);
        await page.SelectOptionAsync("#world-select", "chimes");
        await Enter(page);
        await Mixer(page);
        await page.CheckAsync("#audio-music");
        await Playing(page, "chimes", "lights");
        Assert.That(await page.EvaluateAsync<double>("starts[0].duration"), Is.EqualTo(12).Within(.01));
        await Mixer(page);
        await page.ClickAsync("#world-leave");
        await page.SelectOptionAsync("#world-select", "echo");
        await Enter(page);
        await Mixer(page);
        await page.ClickAsync("#audio-activate");
        await Playing(page, "echo", "lights");
        Assert.That(await page.EvaluateAsync<double>("starts[0].duration"), Is.EqualTo(1.6).Within(.01));
    }

    [Test]
    public async Task PlaybackDenialDoesNotBlockTheGame()
    {
        await using var server = new TestServerFixture(externalWorld: true);
        server.CopySampleWorld("chimes");
        await server.StartAsync();
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync();
        var page = await browser.NewPageAsync();
        await page.AddInitScriptAsync("""
            HTMLMediaElement.prototype.play = () => Promise.reject(new DOMException('Denied', 'NotAllowedError'));
            """);
        var errors = new List<string>();
        page.PageError += (_, error) => errors.Add(error);
        await page.GotoAsync(server.BaseUrl);
        await Enter(page);
        await Mixer(page);
        await page.CheckAsync("#audio-music");
        await page.CheckAsync("#audio-effects");
        await Mixer(page);
        await Verb(page, "Schau an", (496, 34));
        await Verb(page, "Drücke", (203, 240));
        await ExpectState(page, "bell", "rung");
        Assert.That(errors, Is.Empty);
    }

    private static async Task<IPage> Open(IBrowser browser, string url)
    {
        var page = await browser.NewPageAsync();
        await page.AddInitScriptAsync(Observe);
        await page.GotoAsync(url);
        return page;
    }

    private static async Task Enter(IPage page)
    {
        await page.ClickAsync("#world-enter");
        await page.WaitForFunctionAsync("window.__ADVENTURE_GAME__?.connectionStatus === 'connected'");
    }

    private static Task Mixer(IPage page) => page.ClickAsync("#audio-controls summary");

    private static Task Playing(IPage page, string world, string name) =>
        page.WaitForFunctionAsync("path => starts.some(a => a.src.endsWith(path) && !a.paused)",
            $"/world-assets/{world}/audio/{name}.wav", new() { Timeout = 8000 });
}
