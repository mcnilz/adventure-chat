using Microsoft.Playwright;
using NUnit.Framework;
using static AdventureChat.E2ETests.DynamicNavigationTests;
using static AdventureChat.E2ETests.NightRegattaTests;
using static AdventureChat.E2ETests.ReferenceWorkshopTests;

namespace AdventureChat.E2ETests;

public class GroupEntranceTests
{
    [Test]
    public async Task LateMemberCanGiveTheSharedToolAndStartOverWithoutResettingTheCrew()
    {
        await using var server = new TestServerFixture(externalWorld: true);
        server.CopySampleWorld("crew");
        await server.StartAsync();
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync();
        var host = await Open(browser, server.BaseUrl);
        var partner = await Open(browser, server.BaseUrl);
        var other = await Open(browser, server.BaseUrl);
        await Enter(host);
        var code = await Invitation(host);
        await Verb(host, "Nimm", Hook);
        await Assertions.Expect(Tool(host)).ToBeVisibleAsync();

        await Enter(other);
        Assert.That(await Invitation(other), Is.Not.EqualTo(code));
        await ExpectState(other, "boat-hook", "hanging");

        await Enter(partner, code);
        await Assertions.Expect(Tool(partner)).ToBeVisibleAsync();
        Assert.That(await Invitation(partner), Is.EqualTo(code));
        await partner.Locator("[data-verb=give]").ClickAsync();
        await Tool(partner).ClickAsync();
        await ClickCanvas(partner, 475, 135);
        await ExpectState(host, "boat-hook", "aboard");
        await Assertions.Expect(Tool(host)).ToHaveCountAsync(0);
        await ExpectState(other, "boat-hook", "hanging");

        await partner.ClickAsync("#world-leave");
        await Enter(partner);
        await Assertions.Expect(Tool(partner)).ToHaveCountAsync(0);
        await Verb(partner, "Nimm", Hook);
        await Assertions.Expect(Tool(partner)).ToBeVisibleAsync();
        await ExpectState(host, "boat-hook", "aboard");
        await partner.ClickAsync("#world-leave");
        await Enter(partner, code);
        await ExpectState(partner, "boat-hook", "aboard");
    }

    [Test]
    public async Task UnknownInvitationReturnsToPickerAndReconnectPreservesGroup()
    {
        await using var server = new TestServerFixture(externalWorld: true);
        server.CopySampleWorld("crew");
        await server.StartAsync();
        await using var proxy = new InterruptibleProxy(server.BaseUrl);
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync();
        var page = await Open(browser, proxy.BaseUrl);
        await SelectGroup(page, new string('A', 32));
        await page.ClickAsync("#world-enter");
        await Assertions.Expect(page.Locator(".entrance-notice")).ToContainTextAsync("Einladung");
        await Assertions.Expect(page.Locator("#world-enter")).ToBeEnabledAsync();
        await Enter(page);
        var code = await Invitation(page);
        await Verb(page, "Nimm", Hook);
        await Assertions.Expect(Tool(page)).ToBeVisibleAsync();
        var previous = await page.EvaluateAsync<string>("window.__ADVENTURE_GAME__.sessionId");
        proxy.Interrupt();
        await page.WaitForFunctionAsync("""
            previous => window.__ADVENTURE_GAME__?.connectionStatus === 'connected'
                && window.__ADVENTURE_GAME__.sessionId !== previous
            """, previous);
        Assert.That(await Invitation(page), Is.EqualTo(code));
        await Assertions.Expect(Tool(page)).ToBeVisibleAsync();
    }

    [Test]
    public async Task OlderWorldCanOptInAndPreviewKeepsItsOwnTool()
    {
        await using var server = new TestServerFixture(authoring: true, externalWorld: true);
        server.CopySampleWorld("crew");
        var manifest = Path.Combine(server.TempRoot, "world", "world.yaml");
        File.WriteAllText(manifest, File.ReadAllText(manifest).Replace("1.22.0", "1.21.0"));
        await server.StartAsync();
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync();
        var player = await Open(browser, server.BaseUrl);
        await Assertions.Expect(player.Locator("#play-mode option[value=group]")).ToHaveCountAsync(0);
        var editor = await browser.NewPageAsync();
        await editor.GotoAsync(server.BaseUrl + "/editor.html?worldId=crew");
        await Assertions.Expect(editor.Locator("#input-id")).ToHaveValueAsync("workshop");
        await editor.SelectOptionAsync("#world-format", "1.22.0");
        await editor.ClickAsync("#btn-save");
        await Assertions.Expect(editor.Locator("#status-banner")).ToContainTextAsync("erfolgreich atomar gespeichert");
        await editor.ReloadAsync();
        await Assertions.Expect(editor.Locator("#world-format")).ToHaveValueAsync("1.22.0");
        await player.ReloadAsync();
        await Enter(player);
        await Verb(player, "Nimm", Hook);
        await Assertions.Expect(Tool(player)).ToBeVisibleAsync();
        await editor.RunAndWaitForResponseAsync(() => editor.ClickAsync("#btn-toggle-mode"),
            response => response.Url.Contains("/preview-snapshot") && response.Ok);
        var verbs = editor.Locator("#preview-verb");
        await Assertions.Expect(verbs).Not.ToContainTextAsync("Bootshaken");
        await verbs.SelectOptionAsync("take");
        await ClickCanvas(editor, Hook.X, Hook.Y);
        await Assertions.Expect(verbs).ToContainTextAsync("Bootshaken");
        await Assertions.Expect(Tool(player)).ToBeVisibleAsync();
        await Invitation(player);
    }

    private static ILocator Tool(IPage page) => page.Locator("[data-item-id=hook]");

    private static async Task<IPage> Open(IBrowser browser, string url)
    {
        var page = await browser.NewPageAsync();
        await page.GotoAsync(url);
        await Assertions.Expect(page.Locator("#play-mode")).ToHaveValueAsync("solo");
        return page;
    }

    private static async Task SelectGroup(IPage page, string? code)
    {
        await page.SelectOptionAsync("#play-mode", "group");
        await page.SelectOptionAsync("#group-entry", code is null ? "new" : "join");
        if (code is not null) await page.FillAsync("#invitation-code", code);
    }

    private static async Task Enter(IPage page, string? code = null)
    {
        await SelectGroup(page, code);
        await page.ClickAsync("#world-enter");
        await Assertions.Expect(page.Locator("#group-invite")).ToBeVisibleAsync();
    }

    private static async Task<string> Invitation(IPage page)
    {
        await page.ClickAsync("#group-invite");
        var code = await page.InputValueAsync("#group-code");
        Assert.That(code, Is.Not.Empty);
        await page.Keyboard.PressAsync("Escape");
        return code;
    }
}
