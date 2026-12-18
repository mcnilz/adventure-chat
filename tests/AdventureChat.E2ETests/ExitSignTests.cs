using Microsoft.Playwright;
using NUnit.Framework;
using static AdventureChat.E2ETests.DynamicNavigationTests;
using static AdventureChat.E2ETests.ReferenceWorkshopTests;

namespace AdventureChat.E2ETests;

public class ExitSignTests
{
    private static readonly int[] Resting = [88, 214, 195];
    private static readonly int[] Highlighted = [126, 244, 220];

    private const string HasArrowPixels = """
        ({ x, y, radius, color }) => {
          const canvas = document.getElementById('game-canvas');
          const left = Math.max(0, x - radius);
          const top = Math.max(0, y - radius);
          const width = Math.min(canvas.width, x + radius + 1) - left;
          const height = Math.min(canvas.height, y + radius + 1) - top;
          const pixels = canvas.getContext('2d').getImageData(left, top, width, height).data;
          let matches = 0;
          for (let i = 0; i < pixels.length; i += 4) {
            if (pixels[i] === color[0] && pixels[i + 1] === color[1] &&
                pixels[i + 2] === color[2] && pixels[i + 3] === 255) matches++;
          }
          return matches >= 12;
        }
        """;

    [Test]
    public async Task SignsShowTheRouteFromTheLoungeAcrossTheGardenAndScrolledMap()
    {
        await using var server = CreateReferenceCopy();
        await server.StartAsync();
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Headless = true });
        var page = await NpcDialogueTests.JoinWorld(browser, server.BaseUrl, "mara");
        var canvas = page.Locator("#game-canvas");

        await ExpectArrow(page, 573, 82, 13, Resting);
        await canvas.FocusAsync();
        await page.Keyboard.DownAsync("Space");
        await ExpectArrow(page, 573, 82, 13, Highlighted);
        await page.Keyboard.UpAsync("Space");
        await ExpectArrow(page, 573, 82, 13, Resting);

        await HoverCanvas(page, 573, 82);
        await Assertions.Expect(page.Locator("#action-text")).ToHaveTextAsync("Gehe zu Tavernen-Garten");
        await ExpectArrow(page, 573, 82, 13, Highlighted);
        await ClickCanvas(page, 573, 82);
        await ExpectRoom(page, "Tavernen-Garten");
        await ExpectArrow(page, 540, 330, 20, Resting);
        await ClickCanvas(page, 540, 330);
        await ExpectRoom(page, "Kartenweg");
        await ExpectArrow(page, 140, 322, 8, Resting);

        Assert.That(await TryWalk(page, 1100, 165), Is.True);
        await ExpectArrow(page, 580, 180, 20, Resting);
        await HoverCanvas(page, 580, 180);
        await Assertions.Expect(page.Locator("#action-text")).ToHaveTextAsync("Gehe zu Hügelpfad");
        await ExpectArrow(page, 580, 180, 20, Highlighted);
        await page.ScreenshotAsync(new()
        {
            Path = Path.Combine(TestContext.CurrentContext.WorkDirectory, "reference-exit-sign-scrolled.png")
        });

        Assert.That(await TryWalk(page, 180, 310), Is.True);
        await ExpectArrow(page, 140, 322, 8, Resting);
        await HoverCanvas(page, 140, 322);
        await Assertions.Expect(page.Locator("#action-text")).ToHaveTextAsync("Gehe zu Tavernen-Garten");
        await ClickCanvas(page, 140, 322);
        await ExpectRoom(page, "Tavernen-Garten");
        await ExpectArrow(page, 540, 330, 20, Resting);
    }

    [Test]
    public async Task WorkshopSignsAppearOnlyAtOpenPassages()
    {
        await using var server = CreateReferenceCopy();
        await server.StartAsync();
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Headless = true });
        var page = await JoinWorkshop(browser, server.BaseUrl, "bruno");
        await ExpectArrow(page, 49, 26, 13, Resting);

        Assert.That(await page.EvaluateAsync<bool>(HasArrowPixels,
            new { x = 370, y = 22, radius = 13, color = Resting }), Is.False);
        await page.Locator("#game-canvas").FocusAsync();
        await page.Keyboard.DownAsync("Space");
        await ExpectArrow(page, 49, 26, 13, Highlighted);
        Assert.That(await page.EvaluateAsync<bool>(HasArrowPixels,
            new { x = 370, y = 22, radius = 13, color = Highlighted }), Is.False);
        await page.Keyboard.UpAsync("Space");

        await Verb(page, "Benutzen", SwitchPanel);
        await ExpectArrow(page, 370, 22, 13, Resting);
        await HoverCanvas(page, 370, 22);
        await Assertions.Expect(page.Locator("#action-text")).ToHaveTextAsync("Gehe zu Gartentor");
        await ExpectArrow(page, 370, 22, 13, Highlighted);
        await ClickCanvas(page, 370, 22);
        await ExpectRoom(page, "Tavernen-Garten");
    }

    private static Task ExpectArrow(IPage page, int x, int y, int radius, int[] color) =>
        page.WaitForFunctionAsync(HasArrowPixels, new { x, y, radius, color });

    private static Task ExpectRoom(IPage page, string room) =>
        Assertions.Expect(page.Locator("#game-room")).ToHaveTextAsync(room, new() { Timeout = 15000 });

    private static async Task HoverCanvas(IPage page, int x, int y)
    {
        var canvas = page.Locator("#game-canvas");
        var box = (await canvas.BoundingBoxAsync())!;
        await canvas.HoverAsync(new() { Position = new() { X = box.Width * x / 640, Y = box.Height * y / 360 } });
    }
}
