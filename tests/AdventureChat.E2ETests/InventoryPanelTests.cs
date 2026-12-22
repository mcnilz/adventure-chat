using AdventureChat.Server.Models;
using AdventureChat.Server.Services;
using Microsoft.Playwright;
using NUnit.Framework;
using static AdventureChat.E2ETests.ReferenceWorkshopTests;

namespace AdventureChat.E2ETests;

public class InventoryPanelTests
{
    [Test]
    public async Task TwoRowsOfFourIconsScrollLocallyAndFollowSharedRemovalOfTheLastItem()
    {
        await using var server = CreateReferenceCopy();
        AddItem(server, "garden", "workshop-door", "a", "Bootshaken", "item-hook");
        AddItem(server, "harbour", "beacon", "b", "Messingschlüssel", "item-key");
        AddItem(server, "harbour", "foghorn", "c", "Bienenwachs", "item-wax");
        AddItem(server, "harbour", "floating-key", "d", "Glocke", "lounge-bell-ready");
        AddItem(server, "workshop", "board", "e", "Ankerschild", "quay-sign");
        AddItem(server, "workshop", "chair", "f", "Nebelhorn", "foghorn-leak");
        AddItem(server, "workshop", "door", "g", "Stuhl", "v2-workshop-chair");
        AddItem(server, "workshop", "switch", "h", "Truhe", "captains-chest-locked");
        AddItem(server, "lounge", "bell", "i", "Wachsdose", "item-wax");
        await server.StartAsync();
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Headless = true });
        var player = await NpcDialogueTests.JoinWorld(browser, server.BaseUrl, "mara");
        var peer = await NpcDialogueTests.JoinWorld(browser, server.BaseUrl, "bruno");
        var inventory = player.GetByRole(AriaRole.Region, new() { Name = "Gemeinsames Inventar" });
        var previous = inventory.GetByRole(AriaRole.Button, new() { Name = "Vorherige Reihe" });
        var next = inventory.GetByRole(AriaRole.Button, new() { Name = "Nächste Reihe" });
        var items = inventory.Locator("[data-item-id]");
        await Assertions.Expect(items).ToHaveCountAsync(8);
        await Assertions.Expect(inventory).Not.ToContainTextAsync("Gemeinsames Inventar");
        await Assertions.Expect(items.Locator("img")).ToHaveCountAsync(8);
        Assert.That(await items.AllTextContentsAsync(), Is.All.Empty);
        await Assertions.Expect(previous).ToBeDisabledAsync();
        foreach (var width in new[] { 1280, 640 })
        {
            await player.SetViewportSizeAsync(width, width == 640 ? 360 : 800);
            await ResponsiveLayoutTests.NextLayout(player);
            var first = (await items.First.BoundingBoxAsync())!;
            var index = 0;
            foreach (var button in await items.AllAsync())
            {
                await Assertions.Expect(button).ToBeInViewportAsync(new() { Ratio = 0.99f });
                var bounds = (await button.BoundingBoxAsync())!;
                Assert.That(bounds.Y, index < 4 ? Is.EqualTo(first.Y) : Is.GreaterThan(first.Y));
                Assert.That(bounds.X, Is.EqualTo((await items.Nth(index % 4).BoundingBoxAsync())!.X));
                index++;
                Assert.That((await next.BoundingBoxAsync())!.X, Is.LessThan(bounds.X));
                Assert.That((await previous.BoundingBoxAsync())!.X, Is.LessThan(bounds.X));
            }
        }
        await player.SetViewportSizeAsync(1280, 800);
        await ResponsiveLayoutTests.NextLayout(player);
        await player.ScreenshotAsync(new() { Path = Path.Combine(TestContext.CurrentContext.WorkDirectory, "inventory-eight.png") });
        await next.ClickAsync();
        await Assertions.Expect(next).ToBeDisabledAsync();
        await Assertions.Expect(items.First).ToHaveAccessibleNameAsync("Ankerschild");
        await Assertions.Expect(items.Last).ToHaveAccessibleNameAsync("Wachsdose");
        await Assertions.Expect(NightRegattaTests.Item(peer, "a")).ToBeVisibleAsync();
        await previous.ClickAsync();
        await Assertions.Expect(items.First).ToHaveAccessibleNameAsync("Bootshaken");
        await next.ClickAsync();
        await items.Last.ClickAsync();
        await Assertions.Expect(items.Last).ToHaveAttributeAsync("aria-pressed", "true");
        await Verb(peer, "Drücke", (203, 240));
        await Assertions.Expect(previous).ToBeHiddenAsync();
        await Assertions.Expect(next).ToBeHiddenAsync();
        await Assertions.Expect(items).ToHaveCountAsync(8);
        await Assertions.Expect(items.First).ToHaveAccessibleNameAsync("Bootshaken");
        await Assertions.Expect(items.Last).ToHaveAccessibleNameAsync("Truhe");
        await Assertions.Expect(player.Locator("#verb-bar")).ToHaveAttributeAsync("data-current-verb", "walk");
    }

    private static void AddItem(TestServerFixture server, string room, string objectId, string id, string name, string icon)
    {
        var path = Path.Combine(server.TempRoot, "world", "rooms", room + ".yaml");
        var serializer = new RoomYamlSerializer();
        var draft = serializer.Deserialize(File.ReadAllText(path));
        var interaction = draft.Objects!.Single(obj => obj.Id == objectId).Interaction!;
        var state = interaction.States.Single(s => s.Id == interaction.InitialState);
        state.InventoryItem = new InventoryItem(id, name, name, $"assets/images/{icon}.png");
        File.WriteAllText(path, serializer.Serialize(draft));
    }
}
