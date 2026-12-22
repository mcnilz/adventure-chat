using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using AdventureChat.Server;
using AdventureChat.Server.Models;
using AdventureChat.Server.Services;
using NUnit.Framework;

namespace AdventureChat.ServerTests;

public class SharedInventoryContentTests
{
    [TestCase("valid", true)]
    [TestCase("duplicate", false)]
    [TestCase("missing-item", false)]
    [TestCase("ambiguous-use", false)]
    [TestCase("missing-image", false)]
    [TestCase("invalid-png", false)]
    [TestCase("older-format", false)]
    [TestCase("valid-give", true)]
    [TestCase("give-no-item", false)]
    [TestCase("give-unknown-npc", false)]
    [TestCase("give-walking-npc", false)]
    [TestCase("give-reactive-npc", false)]
    [TestCase("give-animated", false)]
    [TestCase("give-ambiguous-action", false)]
    [TestCase("give-ambiguous-target", false)]
    public void WorldLoadValidatesInventoryDefinitionsAndActionReferences(string scenario, bool accepted)
    {
        var root = Path.Combine(Path.GetTempPath(), $"shared-inventory-{Guid.NewGuid():N}");
        try
        {
            CopyInteractionsWorld(root);

            var manifest = Path.Combine(root, "world.yaml");
            var format = scenario == "older-format" ? "1.16.0" : "1.17.0";
            File.WriteAllText(manifest, File.ReadAllText(manifest).Replace("1.6.0", format));
            var image = scenario switch
            {
                "missing-image" => "missing.png",
                "invalid-png" => "invalid.png",
                _ => "table.png"
            };
            if (scenario == "invalid-png")
                File.WriteAllText(Path.Combine(root, "assets", "images", image), "not a PNG");

            var key = $"inventoryItem: {{ id: key, name: Key, description: Brass key, image: assets/images/{image} }}, ";
            var hall = Path.Combine(root, "rooms", "hall.yaml");
            var hallYaml = File.ReadAllText(hall).Replace("{ id: pulled, name:", "{ id: pulled, " + key + "name:");
            if (scenario.Contains("give", StringComparison.Ordinal))
            {
                var recipient = scenario == "give-unknown-npc" ? "missing" : "keeper";
                var requiredItem = scenario == "give-no-item" ? "" : ", useItem: key";
                var animation = scenario == "give-animated" ? ", actorAnimation: {point: 0, direction: down}" : "";
                var giveAction = $"{{ id: give, name: Give, from: pulled, to: table, giveToNpc: {recipient}{requiredItem}{animation} }}";
                hallYaml = hallYaml.Replace("{ id: push, name: Drücken, from: pulled, to: table }",
                    "{ id: push, name: Drücken, from: pulled, to: table, useItem: key }\n        - " + giveAction);
                hallYaml += "\nnpcs:\n  - id: keeper\n    name: Keeper\n    characterId: hero\n" +
                    "    position: {x: 185, y: 300}\n    talkPoint: {x: 170, y: 300}\n" +
                    "    options: [{id: help, text: Help, reply: Welcome}, {id: bye, text: Bye, reply: Farewell}]\n";
                if (scenario == "give-walking-npc")
                    hallYaml += "    waypoints: [{x: 185, y: 300}, {x: 205, y: 300}]\n";
                if (scenario == "give-ambiguous-action")
                    hallYaml = hallYaml.Replace(giveAction, giveAction + "\n        - " + giveAction.Replace("id: give,", "id: another,"));
                if (scenario == "give-ambiguous-target")
                    hallYaml = hallYaml.Replace("          name: Einschalten",
                        "          name: Einschalten\n          useItem: key\n          giveToNpc: keeper");
                if (scenario == "give-reactive-npc")
                    hallYaml = hallYaml.Replace("          name: Einschalten",
                        "          name: Einschalten\n          npcReaction: {npc: keeper, position: {x: 205, y: 300}}");
            }
            File.WriteAllText(hall, hallYaml);
            var next = Path.Combine(root, "rooms", "next.yaml");
            var useItem = scenario == "missing-item" ? "unknown" : "key";
            var nextYaml = File.ReadAllText(next).Replace("name: Öffnen, from:", $"useItem: {useItem}, name: Öffnen, from:");
            if (scenario == "duplicate")
                nextYaml = nextYaml.Replace("{ id: closed, name:", "{ id: closed, " + key + "name:");
            if (scenario == "ambiguous-use")
                nextYaml += "\n        - { id: unlock, name: Benutzen, from: closed, to: open, useItem: key }\n";
            File.WriteAllText(next, nextYaml);

            if (accepted)
                Assert.That(WorldPackage.Load(root).LoadRooms(), Has.Count.EqualTo(2));
            else
                Assert.Throws<InvalidOperationException>(() => WorldPackage.Load(root).LoadRooms());
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }

    [Test]
    public async Task EditorSavesInventoryDuringFormatUpgradeAndPreviewUsesItsOwnObjectStates()
    {
        var root = Path.Combine(Path.GetTempPath(), $"shared-inventory-editor-{Guid.NewGuid():N}");
        try
        {
            CopyInteractionsWorld(root);
            await using var app = AppFactory.CreateApp(["--urls", "http://127.0.0.1:0", "--World:Root", root, "--authoring"]);
            await app.StartAsync();
            using var client = new HttpClient { BaseAddress = new Uri(app.Urls.Single()) };
            const string hallEndpoint = "/api/editor/rooms/hall";
            var status = await client.GetFromJsonAsync<JsonElement>("/api/editor/status");
            client.DefaultRequestHeaders.Add("X-Author-Token", status.GetProperty("token").GetString());
            var hall = (await client.GetFromJsonAsync<RoomYamlDto>(hallEndpoint))!;
            var chair = hall.Objects!.Single(obj => obj.Id == "chair").Interaction!;
            var item = new InventoryItem("key", "Key", "Brass key", "assets/images/table.png");
            chair.States.Single(state => state.Id == "pulled").InventoryItem = item;
            chair.Actions.Single(action => action.Id == "push").UseItem = item.Id;
            chair.Actions.Add(new() { Id = "give", Name = "Give", From = "pulled", To = "table", UseItem = item.Id, GiveToNpc = "keeper" });
            hall.Npcs = [new("keeper", "Keeper", "hero", new(185, 300), new(170, 300),
                [new("help", "Help", "Welcome"), new("bye", "Bye", "Farewell")])];

            using var forbiddenSave = await client.PostAsJsonAsync(hallEndpoint, hall);
            Assert.That(forbiddenSave.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            const string upgrade = "?upgradeFrom=1.6.0&targetFormat=1.17.0";
            using var save = await client.PostAsJsonAsync(hallEndpoint + upgrade, hall);
            Assert.That(save.StatusCode, Is.EqualTo(HttpStatusCode.OK), await save.Content.ReadAsStringAsync());
            var world = WorldPackage.Load(root);
            Assert.That(world.FormatVersion, Is.EqualTo("1.17.0"));
            var persisted = world.LoadRooms().Single(room => room.Id == "hall").Objects!.Single(obj => obj.Id == "chair").Interaction!;
            Assert.That(persisted.States.Single(state => state.Id == "pulled").InventoryItem, Is.EqualTo(item));
            Assert.That(persisted.Actions.Single(action => action.Id == "push").UseItem, Is.EqualTo("key"));
            Assert.That(persisted.Actions.Single(action => action.Id == "give").GiveToNpc, Is.EqualTo("keeper"));
            var rooms = (await client.GetFromJsonAsync<RoomYamlDto[]>("/api/editor/rooms?includeDetails=true"))!;
            Assert.That(rooms.Select(room => room.Id), Is.EquivalentTo(new[] { "hall", "next" }));
            var source = rooms.Single(room => room.Id == "hall").Objects!.Single(obj => obj.Id == "chair").Interaction!;
            Assert.That(source.States.Single(state => state.Id == "pulled").InventoryItem, Is.EqualTo(item));

            var pickedUp = await Preview("pull");
            var pickedUpItem = pickedUp.GetProperty("snapshot").GetProperty("inventory").EnumerateArray().Single();
            Assert.That(pickedUpItem.GetProperty("image").GetString(), Is.EqualTo(item.Image));
            var unavailable = await Preview("push", useItem: "key");
            Assert.That(unavailable.GetProperty("success").GetBoolean(), Is.False);
            var consumed = await Preview("push", pickedUp.GetProperty("states"), "key");
            Assert.That(consumed.GetProperty("success").GetBoolean(), Is.True);
            Assert.That(consumed.GetProperty("snapshot").GetProperty("inventory").GetArrayLength(), Is.Zero);
            var replay = await Preview("pull");
            Assert.That(replay.GetProperty("snapshot").GetProperty("inventory").GetArrayLength(), Is.EqualTo(1));
            var distantGive = await Preview("give", replay.GetProperty("states"), "key");
            Assert.That(distantGive.GetProperty("errorCode").GetString(), Is.EqualTo("too_far"));
            var wrongItem = await Preview("give", replay.GetProperty("states"), "unknown", x: 170);
            Assert.That(wrongItem.GetProperty("success").GetBoolean(), Is.False);
            var given = await Preview("give", replay.GetProperty("states"), "key", x: 170);
            Assert.That(given.GetProperty("success").GetBoolean(), Is.True);
            Assert.That(given.GetProperty("snapshot").GetProperty("inventory").GetArrayLength(), Is.Zero);
            await app.StopAsync();

            async Task<JsonElement> Preview(string actionId, JsonElement? states = null, string? useItem = null, int x = 100)
            {
                using var response = await client.PostAsJsonAsync("/api/editor/preview-action",
                    new { room = hall, position = new { x, y = 300 }, objectId = "chair", actionId, states, useItem });
                Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), await response.Content.ReadAsStringAsync());
                return await response.Content.ReadFromJsonAsync<JsonElement>();
            }
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }

    private static void CopyInteractionsWorld(string root)
    {
        var source = Path.GetFullPath(Path.Combine(TestContext.CurrentContext.TestDirectory, "../../../../../tests/Fixtures/interactions"));
        foreach (var file in Directory.GetFiles(source, "*", SearchOption.AllDirectories))
        {
            var destination = Path.Combine(root, Path.GetRelativePath(source, file));
            Directory.CreateDirectory(Path.GetDirectoryName(destination)!);
            File.Copy(file, destination);
        }
    }
}
