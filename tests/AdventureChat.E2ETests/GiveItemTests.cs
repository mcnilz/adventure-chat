using Microsoft.Playwright;
using NUnit.Framework;
using static AdventureChat.E2ETests.DynamicNavigationTests;
using static AdventureChat.E2ETests.NightRegattaTests;
using static AdventureChat.E2ETests.ReferenceWorkshopTests;

namespace AdventureChat.E2ETests;

public class GiveItemTests
{
    [Test]
    public async Task KnutRefusesHookAndUsesWaxFromPartnerInLounge()
    {
        await using var server = CreateReferenceCopy();
        await server.StartAsync();
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Headless = true });
        var partner = await NpcDialogueTests.JoinWorld(browser, server.BaseUrl, "bruno");
        var player = await JoinWorkshop(browser, server.BaseUrl, "mara");
        var verbs = player.Locator("#verb-bar > button[data-verb]");
        Assert.That(await verbs.AllTextContentsAsync(), Is.EqualTo(new[]
            { "Gib", "Öffne", "Ziehe", "Schau an", "Schließe", "Drücke", "Nimm", "Rede", "Benutze" }));
        await Verb(player, "Nimm", Hook);
        await Assertions.Expect(Item(player, "hook")).ToBeVisibleAsync();
        await Verb(player, "Benutze", SwitchPanel);
        await ExpectGate(player, true);
        await Travel(player, GateOpening, "harbour");

        await player.Locator("[data-verb=give]").ClickAsync();
        await Item(player, "hook").ClickAsync();
        await ClickCanvas(player, 224, 233);
        await player.WaitForFunctionAsync("() => window.__ADVENTURE_GAME__.character.speechBubble?.text.includes('Knut braucht das nicht')");
        await Assertions.Expect(Item(partner, "hook")).ToBeVisibleAsync();
        await Item(player, "hook").ClickAsync();
        await Assertions.Expect(player.Locator("#action-bar")).ToHaveTextAsync("Benutze Bootshaken mit …");
        var canvas = player.Locator("#game-canvas");
        var bounds = (await canvas.BoundingBoxAsync())!;
        await canvas.HoverAsync(new() { Position = new() { X = Float.X * bounds.Width / 640, Y = Float.Y * bounds.Height / 360 } });
        await Assertions.Expect(player.Locator("#action-bar")).ToHaveTextAsync("Benutze Bootshaken mit Roter Korken");
        await Capture(player, "regatta-command");
        await ClickCanvas(player, Float.X, Float.Y);
        await Assertions.Expect(Item(partner, "key")).ToBeVisibleAsync();
        await Use(partner, "key", (477, 265));
        await ExpectState(partner, "captains-chest", "open");
        await Verb(partner, "Nimm", (497, 249));
        await Item(player, "wax").ClickAsync();
        await Verb(player, "Gib", (224, 233));
        await ExpectState(player, "foghorn", "patched");
        await Assertions.Expect(Item(partner, "wax")).ToHaveCountAsync(0);
        await Assertions.Expect(Item(player, "wax")).ToHaveCountAsync(0);
        Assert.That(await player.EvaluateAsync<double>("window.__ADVENTURE_GAME__.character.position.x"), Is.EqualTo(179).Within(2));
        await Verb(player, "Benutze", Horn);
        await ExpectState(player, "beacon", "lit");
    }
}
