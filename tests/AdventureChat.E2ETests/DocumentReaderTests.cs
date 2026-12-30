using Microsoft.Playwright;
using NUnit.Framework;
using static AdventureChat.E2ETests.DynamicNavigationTests;
using static AdventureChat.E2ETests.ReferenceWorkshopTests;

namespace AdventureChat.E2ETests;

public class DocumentReaderTests
{
    [Test]
    public async Task ReadersPageAndZoomIndependentlyAndReturnToPlay()
    {
        await using var server = new TestServerFixture(externalWorld: true);
        server.CopySampleWorld("post");
        await server.StartAsync();
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync();
        var mara = await NpcDialogueTests.JoinWorld(browser, server.BaseUrl, "mara");
        var bruno = await NpcDialogueTests.JoinWorld(browser, server.BaseUrl, "bruno");
        var start = await Position(mara);
        await Verb(mara, "Schau an", (278, 64));
        await Verb(bruno, "Schau an", (278, 64));
        var reader = mara.GetByRole(AriaRole.Dialog);
        await mara.WaitForFunctionAsync("document.querySelector('dialog img')?.naturalWidth > 0");
        await mara.SetViewportSizeAsync(360, 480);
        await reader.GetByText("Weiter").ClickAsync();
        await Assertions.Expect(reader).ToContainTextAsync("Nachtzustellung");
        await Assertions.Expect(bruno.GetByRole(AriaRole.Dialog)).ToContainTextAsync("Postweg");
        var larger = reader.GetByRole(AriaRole.Button, new() { Name = "Vergrößern" });
        for (var i = 0; i < 4; i++) await larger.ClickAsync();
        await Assertions.Expect(larger).ToBeDisabledAsync();
        await Assertions.Expect(reader.Locator("p")).ToHaveCSSAsync("font-size", "36px");
        Assert.That(await reader.Locator("article").EvaluateAsync<bool>(
            "el => el.scrollWidth <= el.clientWidth && el.scrollHeight > el.clientHeight"), Is.True);
        await reader.GetByText("Zurück").ClickAsync();
        await Assertions.Expect(reader).ToContainTextAsync("Postweg");
        await mara.Keyboard.PressAsync("Escape");
        await Assertions.Expect(reader).ToBeHiddenAsync();
        Assert.That(await Position(mara), Is.EqualTo(start));
        await mara.SetViewportSizeAsync(1280, 800);
        await Verb(mara, "Schau an", (278, 64));
        await Assertions.Expect(reader).ToContainTextAsync("100 %");
        await reader.GetByText("Schließen").ClickAsync();
        await NightRegattaTests.Travel(mara, (49, 56), "quay");
        await Assertions.Expect(bruno.GetByRole(AriaRole.Dialog)).ToBeVisibleAsync();
    }

    [Test]
    public async Task LetterClosesOnTravelAndWhenAnotherPlayerReturnsIt()
    {
        await using var server = new TestServerFixture(externalWorld: true);
        server.CopySampleWorld("post");
        await server.StartAsync();
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync();
        var mara = await NpcDialogueTests.JoinWorld(browser, server.BaseUrl, "mara");
        var bruno = await NpcDialogueTests.JoinWorld(browser, server.BaseUrl, "bruno");
        await Verb(mara, "Nimm", (516, 171));
        var letter = bruno.Locator("[data-item-id=letter]");
        var reader = bruno.GetByRole(AriaRole.Dialog);
        await Assertions.Expect(letter).ToBeVisibleAsync();
        await ClickCanvas(bruno, 49, 56);
        await letter.ClickAsync(new() { Button = MouseButton.Right });
        await Assertions.Expect(reader).ToContainTextAsync("Heringe");
        await Assertions.Expect(bruno.Locator("#game-room")).ToHaveTextAsync("Kai", new() { Timeout = 10000 });
        await Assertions.Expect(reader).ToBeHiddenAsync();
        await bruno.Locator("[data-verb=look]").ClickAsync();
        await letter.ClickAsync();
        await reader.GetByText("Weiter").ClickAsync();
        await Assertions.Expect(reader).ToContainTextAsync("Käthe");
        await mara.Locator("[data-item-id=letter]").ClickAsync();
        await ClickCanvas(mara, 516, 171);
        await Assertions.Expect(letter).ToHaveCountAsync(0);
        await Assertions.Expect(reader).ToBeHiddenAsync();
    }

    private static Task<string> Position(IPage page) =>
        page.EvaluateAsync<string>("JSON.stringify(window.__ADVENTURE_GAME__.character.position)");
}
