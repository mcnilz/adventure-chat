using Microsoft.Playwright;
using NUnit.Framework;
using static AdventureChat.E2ETests.ReferenceWorkshopTests;

namespace AdventureChat.E2ETests;

public class AudioControlsTests
{
    [Test]
    public async Task ControlsRememberIndependentSettingsAndRequireNewGestureAfterReload()
    {
        await using var server = CreateReferenceCopy();
        await server.StartAsync();
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Headless = true });
        var page = await browser.NewPageAsync();
        await page.GotoAsync(server.BaseUrl);
        await page.SetViewportSizeAsync(640, 360);
        await page.ClickAsync("#world-enter");
        await page.Locator("#audio-controls summary").ClickAsync();
        await Assertions.Expect(page.Locator("#audio-music")).ToBeEnabledAsync();
        var image = Path.Combine(TestContext.CurrentContext.WorkDirectory, "audio-small.png");
        await page.ScreenshotAsync(new() { Path = image });
        TestContext.AddTestAttachment(image);
        await Assertions.Expect(page.Locator("#audio-effects-volume")).ToBeInViewportAsync(new() { Ratio = 0.99f });
        await page.Locator("#audio-music").FocusAsync();
        await page.Keyboard.PressAsync("Space");
        await page.Locator("#audio-effects").CheckAsync();
        await page.Locator("#audio-music-volume").FillAsync("25");
        await page.Locator("#audio-effects-volume").FillAsync("65");
        await page.Keyboard.PressAsync("Escape");
        await Assertions.Expect(page.Locator("#audio-controls summary")).ToBeFocusedAsync();
        await Assertions.Expect(page.Locator("#audio-music")).ToBeHiddenAsync();
        await page.ReloadAsync();
        await page.ClickAsync("#world-enter");
        await page.Locator("#audio-controls summary").ClickAsync();
        await Assertions.Expect(page.Locator("#audio-music")).ToBeCheckedAsync();
        await Assertions.Expect(page.Locator("#audio-effects")).ToBeCheckedAsync();
        await Assertions.Expect(page.Locator("#audio-music-volume")).ToHaveValueAsync("25");
        await Assertions.Expect(page.Locator("#audio-effects-volume")).ToHaveValueAsync("65");
        await page.Locator("#audio-activate").ClickAsync();
        await Assertions.Expect(page.Locator("#audio-activate")).ToBeHiddenAsync();
        await page.ClickAsync("#game-room");
        await Assertions.Expect(page.Locator("#audio-effects")).ToBeHiddenAsync();
    }
}
