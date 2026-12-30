using Microsoft.Playwright;
using NUnit.Framework;
using static AdventureChat.E2ETests.DynamicNavigationTests;

namespace AdventureChat.E2ETests;

public class PackageAudioEditorTests
{
    [Test]
    public async Task IsolatedPreviewUsesTheDraftAndLeavesTheLiveMixerAndSoundsUnchanged()
    {
        await using var server = CreateServer();
        var resources = Directory.CreateDirectory(Path.Combine(server.TempRoot, "world", "assets", "audio"));
        var bell = Path.GetFullPath(Path.Combine(TestContext.CurrentContext.TestDirectory,
            "../../../../../worlds/chimes/assets/audio/bell.wav"));
        foreach (var name in new[] { "hall", "wind", "chair", "draft" })
            File.Copy(bell, Path.Combine(resources.FullName, name + ".wav"));
        await server.StartAsync();
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Headless = true });
        await using var context = await browser.NewContextAsync(new() { ViewportSize = new() { Width = 1500, Height = 940 } });
        await context.AddInitScriptAsync("""
            // Observe actual browser playback while leaving loading, decoding and playback intact.
            window.played = [];
            const play = HTMLMediaElement.prototype.play;
            HTMLMediaElement.prototype.play = function() {
              this.addEventListener('playing', () => window.played.push(this), { once: true });
              return play.call(this);
            };
            """);
        var editor = await context.NewPageAsync();
        await editor.GotoAsync(server.BaseUrl + "/editor.html?worldId=navigation");
        await Assertions.Expect(editor.Locator("#room-select")).ToHaveValueAsync("hall");
        await Assertions.Expect(editor.Locator("#room-audio")).ToBeHiddenAsync();
        await editor.SelectOptionAsync("#world-format", "1.25.0");
        var music = editor.GetByLabel("Musik-WAV");
        var ambience = editor.GetByLabel("Umgebungs-WAV");
        var action = editor.GetByLabel("Aktions-WAV");
        await music.FillAsync("assets/audio/hall.wav");
        await ambience.FillAsync("assets/audio/wind.wav");
        await editor.GetByRole(AriaRole.Button, new() { Name = "Aktionsklang hinzufügen" }).ClickAsync();
        await editor.GetByLabel("Klangobjekt").SelectOptionAsync("chair");
        await editor.GetByLabel("Klangaktion").SelectOptionAsync("pull");
        await action.FillAsync("assets/audio/../chair.wav");
        await editor.ClickAsync("#btn-validate");
        await Assertions.Expect(editor.Locator("#room-audio [role=alert]")).ToContainTextAsync("WAV-Pfad");
        await action.FillAsync("assets/audio/chair.wav");
        await editor.ClickAsync("#btn-validate");
        await Assertions.Expect(editor.Locator("#status-banner")).ToContainTextAsync("Validierung erfolgreich");
        await editor.ClickAsync("#btn-save");
        await Assertions.Expect(editor.Locator("#status-banner")).ToContainTextAsync("erfolgreich atomar gespeichert");
        await editor.ReloadAsync();
        await Assertions.Expect(editor.Locator("#world-format")).ToHaveValueAsync("1.25.0");
        await Assertions.Expect(music).ToHaveValueAsync("assets/audio/hall.wav");
        await Assertions.Expect(ambience).ToHaveValueAsync("assets/audio/wind.wav");
        await Assertions.Expect(action).ToHaveValueAsync("assets/audio/chair.wav");

        await action.FillAsync("assets/audio/draft.wav");
        await editor.RunAndWaitForResponseAsync(() => editor.ClickAsync("#btn-toggle-mode"),
            response => response.Url.Contains("/preview-snapshot") && response.Ok);
        await editor.ClickAsync("#audio-controls summary");
        await editor.CheckAsync("#audio-music");
        await editor.CheckAsync("#audio-effects");
        await editor.WaitForFunctionAsync("() => played.filter(a => a.loop && !a.paused).length === 2");
        await editor.ClickAsync("#audio-controls summary");
        await editor.SelectOptionAsync("#preview-verb", "pull");
        await ClickCanvas(editor, 155, 197);
        await ExpectSound(editor, "draft");
        await editor.ClickAsync("#btn-toggle-mode");
        await Assertions.Expect(editor.Locator("#audio-controls")).ToHaveCountAsync(0);
        await editor.WaitForFunctionAsync("() => played.every(a => a.paused)");

        var live = await context.NewPageAsync();
        await live.GotoAsync(server.BaseUrl);
        await live.ClickAsync("#world-enter");
        await ObjectTransitionTests.ChairAt(live, 150);
        await live.ClickAsync("#audio-controls summary");
        await Assertions.Expect(live.Locator("#audio-music")).Not.ToBeCheckedAsync();
        await Assertions.Expect(live.Locator("#audio-effects")).Not.ToBeCheckedAsync();
        await live.CheckAsync("#audio-effects");
        await live.ClickAsync("#audio-controls summary");
        await live.ClickAsync("#verb-bar [data-verb=pull]");
        await ClickCanvas(live, 155, 197);
        await ExpectSound(live, "chair");
    }

    private static async Task ExpectSound(IPage page, string name)
    {
        await page.WaitForFunctionAsync("() => played.some(a => !a.loop)");
        var paths = await page.EvaluateAsync<string[]>("played.filter(a => !a.loop).map(a => new URL(a.src).pathname)");
        Assert.That(paths, Is.EqualTo(new[] { $"/world-assets/navigation/audio/{name}.wav" }));
    }
}
