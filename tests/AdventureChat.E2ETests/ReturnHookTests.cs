using Microsoft.Playwright;
using NUnit.Framework;
using static AdventureChat.E2ETests.ReferenceWorkshopTests;
using static AdventureChat.E2ETests.NightRegattaTests;

namespace AdventureChat.E2ETests;

public class ReturnHookTests
{
    [Test]
    public async Task HookCanReturnToWallBeforeAndAfterRecoveringKey()
    {
        await using var server = CreateReferenceCopy();
        await server.StartAsync();
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Headless = true });
        var page = await JoinWorkshop(browser, server.BaseUrl, "mara");
        var holder = (16, 39);

        await Verb(page, "Nimm", Hook);
        await Assertions.Expect(Item(page, "hook")).ToBeVisibleAsync();
        await Use(page, "hook", holder);
        await ExpectState(page, "boat-hook", "hanging");
        await Assertions.Expect(Item(page, "hook")).ToHaveCountAsync(0);

        await Verb(page, "Nimm", Hook);
        await Assertions.Expect(Item(page, "hook")).ToBeVisibleAsync();
        await Verb(page, "Benutze", SwitchPanel);
        await ExpectGate(page, true);
        await Travel(page, GateOpening, "harbour");
        await Use(page, "hook", Float);
        await ExpectState(page, "floating-key", "recovered");
        await Assertions.Expect(Item(page, "key")).ToBeVisibleAsync();
        await Verb(page, "Nimm", (368, 274));
        await ExpectState(page, "floating-key", "cleared");
        await Assertions.Expect(Item(page, "hook")).ToBeVisibleAsync();
        await Assertions.Expect(Item(page, "key")).ToBeVisibleAsync();

        await Travel(page, (65, 176), "workshop");
        await Use(page, "hook", holder);
        await ExpectState(page, "boat-hook", "hanging");
        await Assertions.Expect(Item(page, "hook")).ToHaveCountAsync(0);
        await Assertions.Expect(Item(page, "key")).ToBeVisibleAsync();
    }
}
