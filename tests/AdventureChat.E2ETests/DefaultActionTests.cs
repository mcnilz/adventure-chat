using Microsoft.Playwright;
using NUnit.Framework;
using static AdventureChat.E2ETests.ReferenceWorkshopTests;
using static AdventureChat.E2ETests.NightRegattaTests;

namespace AdventureChat.E2ETests;

public class DefaultActionTests
{
    [Test]
    public async Task RightClickFollowsTheHighlightedVerbWithoutTakingOrConsumingItems()
    {
        await using var server = CreateReferenceCopy();
        await server.StartAsync();
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Headless = true });
        var page = await NpcDialogueTests.JoinWorld(browser, server.BaseUrl, "mara");
        var canvas = page.Locator("#game-canvas");
        var bounds = (await canvas.BoundingBoxAsync())!;
        var look = page.Locator("[data-verb=look]");
        var talk = page.Locator("[data-verb=talk]");
        var normal = await look.EvaluateAsync<string>("el => getComputedStyle(el).color");
        var point = new Position();
        async Task Hover(int x, int y)
        {
            point = new() { X = x * bounds.Width / 640, Y = y * bounds.Height / 360 };
            await canvas.HoverAsync(new() { Position = point });
        }
        Task RightClick() => canvas.ClickAsync(new() { Position = point, Button = MouseButton.Right });

        await Hover(288, 84);
        await Assertions.Expect(look).Not.ToHaveCSSAsync("color", normal);
        await Assertions.Expect(look).ToHaveAttributeAsync("aria-pressed", "false");
        await Assertions.Expect(page.Locator("#action-text")).ToHaveTextAsync("Gehe zu Pendeluhr");
        var updates = await page.Locator("#action-text").EvaluateAsync<int>("""
            async line => {
              let changed = 0;
              const observer = new MutationObserver(() => changed++);
              observer.observe(line, { childList: true, characterData: true, subtree: true });
              for (let frame = 0; frame < 4; frame++) await new Promise(requestAnimationFrame);
              observer.disconnect();
              return changed;
            }
            """);
        Assert.That(updates, Is.Zero, "A stationary pointer must not keep re-announcing the same command.");
        await RightClick();
        await page.WaitForFunctionAsync("() => window.__ADVENTURE_GAME__.character.speechBubble?.text.includes('Pendel tickt')");
        await Hover(600, 340);
        await Assertions.Expect(look).ToHaveCSSAsync("color", normal);
        await Hover(477, 265);
        await Assertions.Expect(look).Not.ToHaveCSSAsync("color", normal);
        await RightClick();
        await page.WaitForFunctionAsync("() => window.__ADVENTURE_GAME__.character.speechBubble?.text.includes('Wanderpokal')");
        await ExpectState(page, "captains-chest", "locked");
        await Hover(112, 234);
        await Assertions.Expect(talk).Not.ToHaveCSSAsync("color", normal);
        await Assertions.Expect(look).ToHaveCSSAsync("color", normal);
        await RightClick();
        await Assertions.Expect(page.Locator("#npc-dialogue-name")).ToHaveTextAsync("Nela");
        await page.Keyboard.PressAsync("Escape");
        await FollowGardenRoute(page);
        await Verb(page, "Nimm", Hook);
        var item = Item(page, "hook");
        await item.HoverAsync();
        await Assertions.Expect(look).Not.ToHaveCSSAsync("color", normal);
        await item.ClickAsync(new() { Button = MouseButton.Right });
        await page.WaitForFunctionAsync("() => window.__ADVENTURE_GAME__.character.speechBubble?.text.includes('Schlaufe')");
        await Assertions.Expect(item).ToHaveAttributeAsync("aria-pressed", "false");
        await Assertions.Expect(page.Locator("#verb-bar")).ToHaveAttributeAsync("data-current-verb", "walk");
        await page.Locator("[data-verb=give]").HoverAsync();
        await Assertions.Expect(look).ToHaveCSSAsync("color", normal);
    }
}
