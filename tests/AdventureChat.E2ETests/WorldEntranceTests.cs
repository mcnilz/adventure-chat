using Microsoft.Playwright;
using NUnit.Framework;

namespace AdventureChat.E2ETests;

public class WorldEntranceTests
{
    [Test]
    public async Task Entrance_ShowsTheSelectedStartRoomAndFigure_AndAdmitsAValidNameWithEnter()
    {
        await using var server = new TestServerFixture(characterWorld: true, multipleWorlds: true);
        await server.StartAsync();
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Headless = true });
        var page = await browser.NewPageAsync(new() { ViewportSize = new() { Width = 1280, Height = 800 } });
        await page.GotoAsync(server.BaseUrl);

        var picker = page.Locator("#world-picker");
        var world = page.Locator("#world-select");
        var previewImage = picker.Locator(".entrance-scene img");
        await Assertions.Expect(picker.GetByRole(AriaRole.Heading, new() { Name = "Adventure Chat" })).ToBeVisibleAsync();
        await world.SelectOptionAsync("characters-a");
        await Assertions.Expect(previewImage).ToHaveAttributeAsync("src", "/world-assets/characters-a/images/background.png");
        await world.SelectOptionAsync("characters-b");
        await Assertions.Expect(previewImage).ToHaveAttributeAsync("src", "/world-assets/characters-b/images/background.png");
        await Assertions.Expect(picker.Locator("figure > figcaption:first-child")).ToHaveTextAsync("hall");

        var bounds = await picker.BoundingBoxAsync();
        Assert.That(bounds!.X + bounds.Width / 2, Is.EqualTo(640).Within(2));
        Assert.That(bounds.Y + bounds.Height / 2, Is.EqualTo(400).Within(2));
        await page.Locator("#character-select").SelectOptionAsync("tall");
        await Assertions.Expect(picker.Locator(".entrance-character-name")).ToHaveTextAsync("Tall Hero");
        await page.WaitForFunctionAsync("""
            () => {
              const preview = document.querySelector('#character-preview');
              const pixel = preview.getContext('2d').getImageData(64, 50, 1, 1).data;
              return pixel[0] === 30 && pixel[1] === 160 && pixel[2] === 50 && pixel[3] === 255;
            }
            """);

        var nickname = page.Locator("#player-name");
        await nickname.FillAsync("   ");
        await nickname.PressAsync("Enter");
        await Assertions.Expect(picker).ToBeVisibleAsync();
        Assert.That(await nickname.EvaluateAsync<string>("input => input.validationMessage"), Is.EqualTo("Bitte einen Namen eingeben."));
        await nickname.FillAsync("Mara");
        await nickname.PressAsync("Enter");
        await Assertions.Expect(picker).ToHaveCountAsync(0);
        await page.WaitForFunctionAsync("window.__ADVENTURE_GAME__?.connectionStatus === 'connected'");
        Assert.That(await page.EvaluateAsync<string>("window.__ADVENTURE_GAME__.character.name"), Is.EqualTo("Mara"));
        Assert.That(await page.EvaluateAsync<string>("window.__ADVENTURE_GAME__.character.appearance.id"), Is.EqualTo("tall"));
    }

    [Test]
    public async Task Entrance_SmallWindowCanJoinWithoutCatalogWhenPreviewImageFails()
    {
        await using var server = new TestServerFixture(externalWorld: true);
        await server.StartAsync();
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Headless = true });
        var page = await browser.NewPageAsync(new() { ViewportSize = new() { Width = 360, Height = 300 } });
        await page.RouteAsync("**/world-assets/reference/images/garden.png", route => route.AbortAsync());
        await page.GotoAsync(server.BaseUrl);

        await Assertions.Expect(page.GetByText("Szene vorübergehend nicht verfügbar.")).ToBeVisibleAsync();
        await Assertions.Expect(page.GetByText("Standardfigur")).ToBeVisibleAsync();
        await Assertions.Expect(page.Locator("#character-select")).ToBeHiddenAsync();
        Assert.That(await page.EvaluateAsync<bool>("document.documentElement.scrollWidth <= innerWidth"), Is.True);
        var enter = page.Locator("#world-enter");
        await enter.ScrollIntoViewIfNeededAsync();
        await Assertions.Expect(enter).ToBeInViewportAsync();
        await enter.ClickAsync();
        await page.WaitForFunctionAsync("window.__ADVENTURE_GAME__?.connectionStatus === 'connected'");
    }

    [Test]
    public async Task Entrance_TopDownRoomWithoutCatalogShowsTheTopDownFigureEvenWhenTheBackdropFails()
    {
        await using var server = new TestServerFixture(mapWorld: true);
        await server.StartAsync();
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Headless = true });
        var page = await browser.NewPageAsync();
        await page.RouteAsync("**/world-assets/map/images/map.png", route => route.AbortAsync());
        await page.GotoAsync(server.BaseUrl);

        await Assertions.Expect(page.GetByText("Szene vorübergehend nicht verfügbar.")).ToBeVisibleAsync();
        await Assertions.Expect(page.GetByText("Standardfigur")).ToBeVisibleAsync();
        await page.WaitForFunctionAsync("""
            () => {
              const preview = document.querySelector('#character-preview');
              const pixel = preview.getContext('2d').getImageData(64, 56, 1, 1).data;
              return pixel[0] === 56 && pixel[1] === 123 && pixel[2] === 135 && pixel[3] === 255;
            }
            """);
        await Assertions.Expect(page.Locator("#world-enter")).ToBeEnabledAsync();
    }
}
