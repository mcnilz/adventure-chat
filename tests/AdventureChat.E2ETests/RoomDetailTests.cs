using Microsoft.Playwright;
using NUnit.Framework;
using static AdventureChat.E2ETests.ReferenceWorkshopTests;

namespace AdventureChat.E2ETests;

public class RoomDetailTests
{
    [Test]
    public async Task VisitorsShareKnowledgeButOnlyTheObserverSpeaksAndObjectsStayUnchanged()
    {
        await using var server = CreateReferenceCopy();
        await server.StartAsync();
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Headless = true });
        var page = await NpcDialogueTests.JoinWorld(browser, server.BaseUrl, "mara");
        var other = await NpcDialogueTests.JoinWorld(browser, server.BaseUrl, "bruno");
        var position = await page.EvaluateAsync<string>("JSON.stringify(window.__ADVENTURE_GAME__.character.position)");
        var revision = await page.EvaluateAsync<int>("window.__ADVENTURE_GAME__.state.objectRevision");
        await Verb(page, "Nimm", (285, 90));
        await page.WaitForFunctionAsync("() => window.__ADVENTURE_GAME__.character.speechBubble?.text.includes('abgehängt')");
        await Verb(page, "Ziehe", (285, 90));
        await page.WaitForFunctionAsync("() => window.__ADVENTURE_GAME__.character.speechBubble?.text === 'Ich kann das nicht ziehen.'");
        await Verb(page, "Schau an", (285, 90));
        await page.WaitForFunctionAsync("() => window.__ADVENTURE_GAME__.character.speechBubble?.text.includes('Pendel tickt')");
        Assert.That(await page.EvaluateAsync<string>("JSON.stringify(window.__ADVENTURE_GAME__.character.position)"), Is.EqualTo(position));
        Assert.That(await page.EvaluateAsync<int>("window.__ADVENTURE_GAME__.state.objectRevision"), Is.EqualTo(revision));
        Assert.That(await other.EvaluateAsync<string?>("window.__ADVENTURE_GAME__.character.speechBubble?.text ?? null"), Is.Null);
        await Verb(other, "Schau an", (285, 90));
        await other.WaitForFunctionAsync("() => window.__ADVENTURE_GAME__.character.speechBubble?.text.includes('jedem vierten Schlag')");
    }
}
