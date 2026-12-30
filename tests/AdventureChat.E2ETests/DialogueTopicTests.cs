using Microsoft.Playwright;
using NUnit.Framework;
using static AdventureChat.E2ETests.NpcDialogueTests;
using static AdventureChat.E2ETests.NightRegattaTests;

namespace AdventureChat.E2ETests;

public class DialogueTopicTests
{
    private const string Directions = "Wie komme ich zur Kartenstube?";
    private const string Crossing = "Wann fährt die Nachtfähre?";
    private const string Upstairs = "Was finde ich dort oben?";

    [Test]
    public async Task TwoTravellersCanAskFollowUpsReturnAndFinishIndependently()
    {
        await using var server = new TestServerFixture(externalWorld: true);
        server.CopySampleWorld("ferry");
        await server.StartAsync();
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync();
        var mara = await JoinWorld(browser, server.BaseUrl, "mara");
        var bruno = await JoinWorld(browser, server.BaseUrl, "bruno");
        await Talk(mara);
        await Talk(bruno);
        await Choice(mara, Directions).ClickAsync();
        var line = mara.Locator("#npc-advance");
        await Line(mara, "Du", Directions);
        await mara.Keyboard.PressAsync(".");
        await Line(mara, "Knut", "Siehst du die Treppe");
        await DynamicNavigationTests.ClickCanvas(mara, 320, 175);
        await Line(mara, "Du", "knarrenden Stufen");
        await line.ClickAsync();
        await Line(mara, "Knut", "direkt hinauf");
        await line.ClickAsync();
        await Assertions.Expect(Choice(mara, Upstairs)).ToBeVisibleAsync();
        await Assertions.Expect(Choice(mara, Crossing)).ToHaveCountAsync(0);
        await Assertions.Expect(Choice(bruno, Directions)).ToBeVisibleAsync();
        await ChooseAndRead(bruno, Crossing, 2);
        await Assertions.Expect(Choice(bruno, "Was kostet die Überfahrt?")).ToBeVisibleAsync();

        await mara.SetViewportSizeAsync(640, 360);
        await Choice(mara, Upstairs).ClickAsync();
        await Read(mara, 4);
        await Line(mara, "Knut", "Die anderen sechs Arme");
        await line.ClickAsync();
        await Line(mara, "Knut", "abgelegt hat.");
        await line.ClickAsync();
        await ChooseAndRead(mara, "Ich wollte noch etwas anderes fragen.", 2);
        await ChooseAndRead(mara, Crossing, 2);
        await ChooseAndRead(mara, "Was kostet die Überfahrt?", 4);
        await Assertions.Expect(mara.Locator("#npc-dialogue")).ToBeHiddenAsync();
        await Assertions.Expect(mara.Locator("#verb-bar")).ToBeVisibleAsync();
        await Assertions.Expect(Choice(bruno, "Was kostet die Überfahrt?")).ToBeVisibleAsync();
        await Assertions.Expect(bruno.Locator("#chat-messages")).Not.ToContainTextAsync("knarrenden Stufen");
    }

    [Test]
    public async Task EscapeTravelAndNewConversationAlwaysReturnToTheFirstTopic()
    {
        await using var server = new TestServerFixture(externalWorld: true);
        server.CopySampleWorld("ferry");
        await server.StartAsync();
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync();
        var page = await JoinWorld(browser, server.BaseUrl, "mara");
        await Talk(page);
        await Choice(page, Directions).ClickAsync();
        await Line(page, "Du", Directions);
        await page.Keyboard.PressAsync("Escape");
        await Assertions.Expect(page.Locator("#npc-dialogue")).ToBeHiddenAsync();
        await Talk(page);
        await ChooseAndRead(page, Directions, 4);
        await Assertions.Expect(Choice(page, Upstairs)).ToBeVisibleAsync();
        await Travel(page, (64, 190), "office");
        await Assertions.Expect(page.Locator("#npc-dialogue")).ToBeHiddenAsync();
        await Travel(page, (49, 56), "quay");
        await Talk(page);
        await ChooseAndRead(page, "Gute Nacht, Knut!", 2);
        await Talk(page);
    }

    private static async Task Talk(IPage page)
    {
        await Speak(page, 224, 233, "Knut");
        await Assertions.Expect(Choice(page, Directions)).ToBeVisibleAsync();
    }

    private static ILocator Choice(IPage page, string text) =>
        page.GetByRole(AriaRole.Button, new() { Name = text, Exact = true });

    private static async Task Line(IPage page, string speaker, string text)
    {
        var line = page.Locator("#npc-advance");
        await Assertions.Expect(line.Locator("strong")).ToHaveTextAsync(speaker);
        await Assertions.Expect(line).ToContainTextAsync(text);
    }

    private static async Task ChooseAndRead(IPage page, string text, int pages)
    {
        await Choice(page, text).ClickAsync();
        await Read(page, pages);
    }

    private static async Task Read(IPage page, int pages)
    {
        for (var i = 0; i < pages; i++)
            await page.Locator("#npc-advance").ClickAsync(new() { Timeout = 5000 });
    }
}
