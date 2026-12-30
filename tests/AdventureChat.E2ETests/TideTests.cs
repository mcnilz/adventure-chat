using Microsoft.Playwright;
using NUnit.Framework;
using static AdventureChat.E2ETests.ReferenceWorkshopTests;
using static AdventureChat.E2ETests.NightRegattaTests;

namespace AdventureChat.E2ETests;

public class TideTests
{
    [TestCase(true)]
    [TestCase(false)]
    public async Task GateAcceptsEitherObservationAndBothValveOrders(bool clockFirst)
    {
        await using var server = new TestServerFixture(externalWorld: true);
        server.CopySampleWorld("tide");
        await server.StartAsync();
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync();
        var page = await NpcDialogueTests.JoinWorld(browser, server.BaseUrl, "mara");
        var gate = (370, 74);
        var inside = (262, 68);
        await Verb(page, "Öffne", gate);
        await ExpectText("Ist schon Hochwasser?");
        if (clockFirst)
        {
            await Verb(page, "Schau an", (495, 38));
            await ExpectText("silbernen Welle");
            await Verb(page, "Öffne", gate);
            await ExpectText("Innenventil");
            await Verb(page, "Öffne", inside);
            await ExpectState(page, "valve", "open");
            await Verb(page, "Öffne", gate);
            await ExpectText("Außenventil");
        }
        await Travel(page, (49, 56), "quay");
        await Verb(page, "Öffne", (115, 218));
        await ExpectState(page, "valve", "open");
        if (!clockFirst)
        {
            await Verb(page, "Schau an", (496, 34));
            await ExpectText("über dem Leuchtturm");
        }
        await Travel(page, (64, 190), "station");
        if (!clockFirst)
        {
            await Verb(page, "Öffne", inside);
            await ExpectState(page, "valve", "open");
        }
        await Verb(page, "Öffne", gate);
        await ExpectState(page, "gate", "open");
        await Travel(page, (370, 60), "quay");
        await Verb(page, "Benutze", (468, 135));
        await ExpectState(page, "beacon", "lit");

        Task ExpectText(string text) => page.WaitForFunctionAsync(
            "text => window.__ADVENTURE_GAME__.character.speechBubble?.text.includes(text)", text);
    }
}
