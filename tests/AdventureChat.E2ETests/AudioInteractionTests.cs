using Microsoft.Playwright;
using NUnit.Framework;
using static AdventureChat.E2ETests.GameAudioTests;
using static AdventureChat.E2ETests.ReferenceWorkshopTests;

namespace AdventureChat.E2ETests;

public class AudioInteractionTests
{
    [Test]
    public async Task ProcessorFailureDuringPlaybackDisablesAudioAndReleasesResources()
    {
        await using var server = CreateReferenceCopy();
        await server.StartAsync();
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Headless = true });
        var page = await AudioPage(browser);
        await Enter(page, server.BaseUrl);
        await page.ClickAsync("#audio-controls summary");
        await page.CheckAsync("#audio-music");
        await page.WaitForFunctionAsync("players[0].state.status === 'playing'");
        await page.EvaluateAsync("processor.onprocessorerror(new ErrorEvent('processorerror'))");
        await Assertions.Expect(page.Locator("#audio-music")).ToBeDisabledAsync();
        await Assertions.Expect(page.Locator("#audio-status")).ToHaveTextAsync("Audio ist nicht verfügbar.");
        await page.WaitForFunctionAsync("processor.context.state === 'closed'");
        await Assertions.Expect(page.Locator("#chat-input")).ToBeEnabledAsync();
    }

    [Test]
    public async Task RapidScaleChangesDoNotStopMusicOrOccupyAllEffects()
    {
        await using var server = CreateReferenceCopy();
        await server.StartAsync();
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Headless = true });
        var page = await AudioPage(browser);
        await Enter(page, server.BaseUrl);
        await page.ClickAsync("#audio-controls summary");
        await page.CheckAsync("#audio-effects");
        await page.CheckAsync("#audio-music");
        await page.WaitForFunctionAsync("players[0].state.status === 'playing'");
        await page.EvaluateAsync("() => { for (let i=0; i<8; i++) document.getElementById('game-scale').click(); }");
        await page.WaitForFunctionAsync("players[0].state.status !== 'playing' || players[0].state.activeSfx > 0");
        Assert.That(await page.EvaluateAsync<int>("events.filter(e => e[0] === 'playSfx').length"), Is.InRange(1, 3));
        await page.WaitForFunctionAsync("players[0].state.frame > 48000 && peak() > 0.001", options: new() { Timeout = 6000 });
    }

    [Test]
    public async Task EscapeClosesOnlyTheTopmostPanel()
    {
        await using var server = CreateReferenceCopy();
        await server.StartAsync();
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Headless = true });
        var page = await NpcDialogueTests.JoinWorld(browser, server.BaseUrl, "mara");
        await NpcDialogueTests.Speak(page);
        await page.ClickAsync("#audio-controls summary");
        await page.PressAsync("#audio-music", "Escape");
        await Assertions.Expect(page.Locator("#audio-music")).ToBeHiddenAsync();
        await Assertions.Expect(page.Locator("#npc-dialogue")).ToBeVisibleAsync();
        await page.Keyboard.PressAsync("Escape");
        await Assertions.Expect(page.Locator("#npc-dialogue")).ToBeHiddenAsync();
    }

    [Test]
    public async Task SittingAfterApproachMakesOneSoundWhenThePoseIsConfirmed()
    {
        await using var server = CreateReferenceCopy();
        var manifest = Path.Combine(server.TempRoot, "world/world.yaml");
        File.WriteAllText(manifest, File.ReadAllText(manifest).Replace("startRoom: lounge", "startRoom: workshop"));
        await server.StartAsync();
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Headless = true });
        var page = await AudioPage(browser);
        await Enter(page, server.BaseUrl);
        await Verb(page, "Ziehen", ChairAtTable);
        await page.WaitForFunctionAsync("window.__ADVENTURE_GAME__.state.objectStates.get('chair') === 'pulled'");
        await DynamicNavigationTests.ClickCanvas(page, 400, 290);
        await page.WaitForFunctionAsync("window.__ADVENTURE_GAME__.character.position.x > 380");
        await page.ClickAsync("#audio-controls summary");
        await page.CheckAsync("#audio-effects");
        await page.WaitForFunctionAsync("players[0].state.status === 'playing'");
        await Verb(page, "Benutzen", (224, 214));
        await page.WaitForFunctionAsync("window.__ADVENTURE_GAME__.character.state === 'walk'");
        Assert.That(await page.EvaluateAsync<int>("events.filter(e => e[0] === 'playSfx' && !e[1].startsWith('step-')).length"), Is.Zero);
        await page.WaitForFunctionAsync("window.__ADVENTURE_GAME__.character.actorAnimation?.durationMs === null");
        await Verb(page, "Benutzen", (224, 214));
        await Assertions.Expect(page.Locator("#verb-bar [data-verb=walk]")).ToHaveAttributeAsync("aria-pressed", "true");
        Assert.That(await page.EvaluateAsync<string[]>("events.filter(e => e[0] === 'playSfx' && !e[1].startsWith('step-')).map(e => e[1])"),
            Is.EqualTo(new[] { "Seat settles" }));
    }
}
