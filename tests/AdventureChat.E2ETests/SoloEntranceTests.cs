using Microsoft.Playwright;
using NUnit.Framework;

namespace AdventureChat.E2ETests;

public class SoloEntranceTests
{
    [Test]
    public async Task ReconnectReturnsToTheSameSoloInventoryWithoutReloading()
    {
        await using var server = new TestServerFixture(externalWorld: true);
        PrepareStudio(Path.Combine(server.TempRoot, "world"));
        await server.StartAsync();
        await using var proxy = new InterruptibleProxy(server.BaseUrl);
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync();
        var page = await browser.NewPageAsync();
        await page.GotoAsync(proxy.BaseUrl);
        await Enter(page);
        await ReferenceWorkshopTests.Verb(page, "Nimm", (230, 240));
        var brush = page.Locator("[data-item-id=brush]");
        await Assertions.Expect(brush).ToBeVisibleAsync();
        var previous = await page.EvaluateAsync<string>("window.__ADVENTURE_GAME__.sessionId");
        proxy.Interrupt();
        await page.WaitForFunctionAsync("""
            previous => window.__ADVENTURE_GAME__?.connectionStatus === 'connected'
                && window.__ADVENTURE_GAME__.sessionId !== previous
            """, previous);
        await Assertions.Expect(brush).ToBeVisibleAsync();
        await ReferenceWorkshopTests.Verb(page, "Drücke", (270, 240));
        await Assertions.Expect(brush).ToHaveCountAsync(0);
    }

    [Test]
    public async Task SoloInventorySurvivesReloadWhileAnotherTabCanStartIndependently()
    {
        await using var server = new TestServerFixture(externalWorld: true);
        PrepareStudio(Path.Combine(server.TempRoot, "world"));
        await server.StartAsync();
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync();
        var first = await browser.NewPageAsync();
        await first.GotoAsync(server.BaseUrl);
        await Assertions.Expect(first.Locator("#play-mode")).ToHaveValueAsync("solo");
        await Enter(first);

        var brush = first.Locator("[data-item-id=brush]");
        await ReferenceWorkshopTests.Verb(first, "Nimm", (230, 240));
        await Assertions.Expect(brush).ToBeVisibleAsync();

        // A newly opened tab inherits a copy of the opener's session storage.
        var duplicate = await first.RunAndWaitForPopupAsync(async () =>
            await first.EvaluateAsync("() => { window.open(location.href); }"));
        await Assertions.Expect(duplicate.Locator("#solo-entry")).ToHaveValueAsync("resume");
        await duplicate.ClickAsync("#world-enter");
        await Assertions.Expect(duplicate.Locator("#world-picker p")).ToContainTextAsync("Neues Spiel");
        await duplicate.ReloadAsync();
        await duplicate.SelectOptionAsync("#solo-entry", "new");
        await Enter(duplicate);
        await Assertions.Expect(duplicate.Locator("[data-item-id=brush]")).ToHaveCountAsync(0);

        await first.ReloadAsync();
        await Assertions.Expect(first.Locator("#solo-entry")).ToHaveValueAsync("resume");
        await Enter(first);
        await Assertions.Expect(brush).ToBeVisibleAsync();
        await ReferenceWorkshopTests.Verb(duplicate, "Nimm", (230, 240));
        await Assertions.Expect(duplicate.Locator("[data-item-id=brush]")).ToBeVisibleAsync();

        await first.ClickAsync("#world-leave");
        await first.SelectOptionAsync("#play-mode", "shared");
        await Assertions.Expect(first.Locator("#solo-entry")).ToBeHiddenAsync();
        await Enter(first);
        await Assertions.Expect(brush).ToHaveCountAsync(0);
    }

    private static async Task Enter(IPage page)
    {
        await page.ClickAsync("#world-enter");
        await Assertions.Expect(page.Locator("#world-leave")).ToBeVisibleAsync();
        await Assertions.Expect(page.Locator("#verb-bar")).ToBeVisibleAsync();
    }

    private static void PrepareStudio(string root)
    {
        var source = Path.GetFullPath(Path.Combine(TestContext.CurrentContext.TestDirectory, "../../../../../tests/Fixtures/interactions"));
        foreach (var file in Directory.GetFiles(source, "*", SearchOption.AllDirectories))
        {
            var destination = Path.Combine(root, Path.GetRelativePath(source, file));
            Directory.CreateDirectory(Path.GetDirectoryName(destination)!);
            File.Copy(file, destination);
        }
        var manifest = Path.Combine(root, "world.yaml");
        File.WriteAllText(manifest, File.ReadAllText(manifest).Replace("1.6.0", "1.18.0\nplayMode: solo"));
        var hall = Path.Combine(root, "rooms", "hall.yaml");
        File.WriteAllText(hall, File.ReadAllText(hall)
            .Replace("name: Stuhl", "name: Pinsel")
            .Replace("name: Ziehen", "name: Nehmen")
            .Replace("{ id: pulled, name:", "{ id: pulled, inventoryItem: { id: brush, name: Pinsel, description: Rundpinsel, image: assets/images/table.png }, name:"));
    }
}
