using System.Net.Http.Json;
using System.Text.Json;
using AdventureChat.Server.Models;
using AdventureChat.Server.Services;
using NUnit.Framework;
using YamlDotNet.RepresentationModel;
using static AdventureChat.E2ETests.ReferenceWorkshopTests;

namespace AdventureChat.E2ETests;

public class NpcAuthoringTests
{
    [Test]
    public async Task EditorRoundTripsWaveAndRejectsGesturesWithoutMatchingArtwork()
    {
        await using var server = CreateReferenceCopy();
        await server.StartAsync();
        using var client = new HttpClient { BaseAddress = new Uri(server.BaseUrl) };
        const string roomUrl = "/api/editor/rooms/lounge?worldId=reference";
        var status = await client.GetFromJsonAsync<JsonElement>("/api/editor/status?worldId=reference");
        client.DefaultRequestHeaders.Add("X-Author-Token", status.GetProperty("token").GetString());
        var draft = (await client.GetFromJsonAsync<RoomYamlDto>(roomUrl))!;
        var npc = draft.Npcs!.Single();
        using var untouchedSave = await client.PostAsJsonAsync(roomUrl, draft);
        Assert.That(untouchedSave.IsSuccessStatusCode, Is.True, await untouchedSave.Content.ReadAsStringAsync());
        npc.Options[1] = npc.Options[1] with { Gesture = "dance" };
        using var invalid = await client.PostAsJsonAsync(roomUrl, draft);
        Assert.That(invalid.StatusCode, Is.EqualTo(System.Net.HttpStatusCode.BadRequest));
        npc.Options[1] = npc.Options[1] with { Gesture = null };
        draft.Npcs![0] = npc with { CharacterId = "mara" };
        using var missing = await client.PostAsJsonAsync(roomUrl, draft);
        Assert.That(await missing.Content.ReadAsStringAsync(), Does.Contain("waveImage"));
        var saved = (await client.GetFromJsonAsync<RoomYamlDto>(roomUrl))!.Npcs!.Single();
        Assert.That(saved.CharacterId, Is.EqualTo("nela"));
        Assert.That(saved.Options.Select(option => (option.Id, option.Gesture)), Is.EqualTo(
            new (string, string?)[] { ("introduction", "wave"), ("garden", null), ("bell", null), ("treasure", null),
                ("regatta", null), ("harbour", null) }));
    }

    [Test]
    public async Task EditorSavesReactionAfterExplicitUpgradeAndRejectsUnknownNpc()
    {
        await using var server = CreateReferenceCopy();
        var serializer = new RoomYamlSerializer();
        var loungePath = Path.Combine(server.TempRoot, "world/rooms/lounge.yaml");
        var draft = serializer.Deserialize(File.ReadAllText(loungePath));
        var olderRoom = serializer.Deserialize(File.ReadAllText(loungePath));
        RemoveReactions(olderRoom);
        RemoveSpeech(olderRoom);
        RemoveSpeech(draft);
        RemoveInventory(draft);
        File.WriteAllText(loungePath, serializer.Serialize(olderRoom));
        var manifest = Path.Combine(server.TempRoot, "world/world.yaml");
        DowngradeManifest(manifest, "1.14.0");
        await server.StartAsync();

        using var client = new HttpClient { BaseAddress = new Uri(server.BaseUrl) };
        const string roomUrl = "/api/editor/rooms/lounge?worldId=reference";
        var status = await client.GetFromJsonAsync<JsonElement>("/api/editor/status?worldId=reference");
        client.DefaultRequestHeaders.Add("X-Author-Token", status.GetProperty("token").GetString());
        using var invalidVersion = await client.PostAsJsonAsync(roomUrl, draft);
        Assert.That(invalidVersion.StatusCode, Is.EqualTo(System.Net.HttpStatusCode.BadRequest));
        using var upgrade = await client.PostAsJsonAsync(roomUrl + "&upgradeFrom=1.14.0&targetFormat=1.15.0", draft);
        Assert.That(upgrade.IsSuccessStatusCode, Is.True, await upgrade.Content.ReadAsStringAsync());

        Ring(draft).NpcReaction = new("missing", new(160, 330));
        using var invalidNpc = await client.PostAsJsonAsync(roomUrl, draft);
        Assert.That(invalidNpc.StatusCode, Is.EqualTo(System.Net.HttpStatusCode.BadRequest));
        Assert.That(await invalidNpc.Content.ReadAsStringAsync(), Does.Contain("unknown NPC 'missing'"));
        var reloaded = (await client.GetFromJsonAsync<RoomYamlDto>(roomUrl))!;
        Assert.That(Ring(reloaded).NpcReaction, Is.EqualTo(new ObjectNpcReaction("nela", new(160, 330))));

        static ObjectAction Ring(RoomYamlDto room) =>
            room.Objects!.Single(obj => obj.Id == "bell").Interaction!.Actions.Single(action => action.Id == "ring");
    }

    [Test]
    public async Task EditorRoundTripsTourAndRejectsAnUnknownExitOrUnreachableStation()
    {
        await using var server = CreateReferenceCopy();
        await server.StartAsync();
        using var client = new HttpClient { BaseAddress = new Uri(server.BaseUrl) };
        const string roomUrl = "/api/editor/rooms/lounge?worldId=reference";
        var status = await client.GetFromJsonAsync<JsonElement>("/api/editor/status?worldId=reference");
        client.DefaultRequestHeaders.Add("X-Author-Token", status.GetProperty("token").GetString());
        var lounge = (await client.GetFromJsonAsync<RoomYamlDto>(roomUrl))!;
        var route = lounge.Npcs!.Single().Tour!;
        route[2] = route[2] with { Text = "Willkommen im Garten." };
        using var saved = await client.PostAsJsonAsync(roomUrl, lounge);
        Assert.That(saved.IsSuccessStatusCode, Is.True, await saved.Content.ReadAsStringAsync());

        var door = route[1];
        route[1] = door with { Exit = "missing-exit" };
        using var missing = await client.PostAsJsonAsync(roomUrl, lounge);
        Assert.That(missing.StatusCode, Is.EqualTo(System.Net.HttpStatusCode.BadRequest));
        Assert.That(await missing.Content.ReadAsStringAsync(), Does.Contain("tour exit 'missing-exit'"));
        route[1] = door;

        route[2] = route[2] with { Position = new(350, 150) };
        using var unreachable = await client.PostAsJsonAsync(roomUrl, lounge);
        Assert.That(unreachable.StatusCode, Is.EqualTo(System.Net.HttpStatusCode.BadRequest));
        Assert.That(await unreachable.Content.ReadAsStringAsync(), Does.Contain("unreachable in room 'garden'"));
        var reloaded = (await client.GetFromJsonAsync<RoomYamlDto>(roomUrl))!.Npcs!.Single().Tour!;
        Assert.That(reloaded[1].Exit, Is.EqualTo("to-garden"));
        Assert.That(reloaded[2], Is.EqualTo(new NpcTourStep(new(224, 294), "Willkommen im Garten.")));

        const string gardenUrl = "/api/editor/rooms/garden?worldId=reference";
        var garden = (await client.GetFromJsonAsync<RoomYamlDto>(gardenUrl))!;
        garden.Exits!.RemoveAll(exit => exit.Id == "to-lounge");
        using var oneWay = await client.PostAsJsonAsync(gardenUrl, garden);
        Assert.That(oneWay.StatusCode, Is.EqualTo(System.Net.HttpStatusCode.BadRequest));
        Assert.That(await oneWay.Content.ReadAsStringAsync(), Does.Contain("tour has no walkable return route"));
        Assert.That((await client.GetFromJsonAsync<RoomYamlDto>(gardenUrl))!.Exits!.Any(exit => exit.Id == "to-lounge"), Is.True);
    }

    [Test]
    public async Task EditorValidatesAndSavesNpcsAcrossAnExplicitFormatUpgrade()
    {
        await using var server = CreateReferenceCopy();
        var world = Path.Combine(server.TempRoot, "world");
        var lounge = Path.Combine(world, "rooms/lounge.yaml");
        var serializer = new RoomYamlSerializer();
        var original = File.ReadAllText(lounge);
        var draft = serializer.Deserialize(original);
        RemoveReactions(draft);
        RemoveSpeech(draft);
        RemoveInventory(draft);
        draft.Npcs![0] = draft.Npcs[0] with { Tour = null, FollowDistance = null };
        var npc = draft.Npcs!.Single();
        npc.Options.RemoveAll(option => option.When is not null);
        for (var index = 0; index < npc.Options.Count; index++)
            npc.Options[index] = npc.Options[index] with { Replies = null };
        var olderRoom = serializer.Deserialize(original);
        olderRoom.Npcs = null;
        File.WriteAllText(lounge, serializer.Serialize(olderRoom));
        var manifest = Path.Combine(world, "world.yaml");
        DowngradeReference(manifest, "1.10.0", serializer);
        await server.StartAsync();

        using var client = new HttpClient { BaseAddress = new Uri(server.BaseUrl) };
        const string roomUrl = "/api/editor/rooms/lounge?worldId=reference";
        var status = await client.GetFromJsonAsync<JsonElement>("/api/editor/status?worldId=reference");
        Assert.That(status.GetProperty("formatVersion").GetString(), Is.EqualTo("1.10.0"));
        client.DefaultRequestHeaders.Add("X-Author-Token", status.GetProperty("token").GetString());

        using var validationResponse = await client.PostAsJsonAsync("/api/editor/validate?worldId=reference&targetFormat=1.11.0&includeWorld=true", draft);
        var validation = await validationResponse.Content.ReadFromJsonAsync<JsonElement>();
        Assert.That(validation.GetProperty("valid").GetBoolean(), Is.True, validation.GetRawText());

        using var upgrade = await client.PostAsJsonAsync(roomUrl + "&upgradeFrom=1.10.0&targetFormat=1.11.0", draft);
        Assert.That(upgrade.IsSuccessStatusCode, Is.True, await upgrade.Content.ReadAsStringAsync());
        var saved = (await client.GetFromJsonAsync<RoomYamlDto>(roomUrl))!;
        var options = saved.Npcs!.Single().Options;
        options[0] = options[0] with { Reply = "Willkommen in der Lounge." };
        using var save = await client.PostAsJsonAsync(roomUrl, saved);
        Assert.That(save.IsSuccessStatusCode, Is.True, await save.Content.ReadAsStringAsync());

        var reloaded = await client.GetFromJsonAsync<RoomYamlDto>(roomUrl);
        Assert.That(reloaded!.Npcs!.Single().Options[0].Reply, Is.EqualTo("Willkommen in der Lounge."));
    }

    [Test]
    public async Task EditorUpgradesAndRoundTripsConditionsButRejectsBrokenReferences()
    {
        await using var server = CreateReferenceCopy();
        var serializer = new RoomYamlSerializer();
        var loungePath = Path.Combine(server.TempRoot, "world/rooms/lounge.yaml");
        var draft = serializer.Deserialize(File.ReadAllText(loungePath));
        RemoveReactions(draft);
        RemoveSpeech(draft);
        RemoveInventory(draft);
        draft.Npcs![0] = draft.Npcs[0] with { Tour = null, FollowDistance = null };
        var olderRoom = serializer.Deserialize(File.ReadAllText(loungePath));
        var olderOptions = olderRoom.Npcs!.Single().Options;
        olderOptions.RemoveAll(option => option.When is not null);
        for (var index = 0; index < olderOptions.Count; index++)
            olderOptions[index] = olderOptions[index] with { Replies = null };
        File.WriteAllText(loungePath, serializer.Serialize(olderRoom));
        var manifest = Path.Combine(server.TempRoot, "world/world.yaml");
        DowngradeReference(manifest, "1.11.0", serializer);
        await server.StartAsync();

        using var client = new HttpClient { BaseAddress = new Uri(server.BaseUrl) };
        const string roomUrl = "/api/editor/rooms/lounge?worldId=reference";
        var status = await client.GetFromJsonAsync<JsonElement>("/api/editor/status?worldId=reference");
        client.DefaultRequestHeaders.Add("X-Author-Token", status.GetProperty("token").GetString());
        using var upgrade = await client.PostAsJsonAsync(roomUrl + "&upgradeFrom=1.11.0&targetFormat=1.12.0", draft);
        Assert.That(upgrade.IsSuccessStatusCode, Is.True, await upgrade.Content.ReadAsStringAsync());

        var saved = (await client.GetFromJsonAsync<RoomYamlDto>(roomUrl))!;
        var replies = saved.Npcs!.Single().Options[0].Replies!;
        Assert.That(replies.Single().When, Is.EqualTo(new DialogueCondition("bell", "rung")));
        replies[0] = replies[0] with { When = new("bell", "missing") };
        using var invalid = await client.PostAsJsonAsync(roomUrl, saved);
        Assert.That(invalid.StatusCode, Is.EqualTo(System.Net.HttpStatusCode.BadRequest));
        Assert.That(await invalid.Content.ReadAsStringAsync(), Does.Contain("unknown state 'missing'"));
        Assert.That(serializer.Deserialize(File.ReadAllText(loungePath)).Npcs!.Single().Options[0].Replies![0].When.State,
            Is.EqualTo("rung"));
    }

    [Test]
    public async Task EditorPreservesOrderedWaypointsAcrossUpgradeAndRejectsUnwalkableEdits()
    {
        await using var server = CreateReferenceCopy();
        var serializer = new RoomYamlSerializer();
        var path = Path.Combine(server.TempRoot, "world/rooms/garden.yaml");
        var draft = serializer.Deserialize(File.ReadAllText(path));
        RemoveInventory(draft);
        DowngradeReference(Path.Combine(server.TempRoot, "world/world.yaml"), "1.12.0", serializer);
        await server.StartAsync();

        using var client = new HttpClient { BaseAddress = new Uri(server.BaseUrl) };
        const string roomUrl = "/api/editor/rooms/garden?worldId=reference";
        var status = await client.GetFromJsonAsync<JsonElement>("/api/editor/status?worldId=reference");
        client.DefaultRequestHeaders.Add("X-Author-Token", status.GetProperty("token").GetString());
        using var invalidVersion = await client.PostAsJsonAsync(roomUrl, draft);
        Assert.That(invalidVersion.StatusCode, Is.EqualTo(System.Net.HttpStatusCode.BadRequest));
        using var upgrade = await client.PostAsJsonAsync(roomUrl + "&upgradeFrom=1.12.0&targetFormat=1.13.0", draft);
        Assert.That(upgrade.IsSuccessStatusCode, Is.True, await upgrade.Content.ReadAsStringAsync());

        var saved = (await client.GetFromJsonAsync<RoomYamlDto>(roomUrl))!;
        var waypoints = saved.Npcs!.Single().Waypoints!;
        Assert.That(waypoints, Is.EqualTo(new Point2D[] { new(210, 310), new(184, 328), new(126, 310) }));
        waypoints[1] = new(800, 350);
        using var invalidEdit = await client.PostAsJsonAsync(roomUrl, saved);
        Assert.That(invalidEdit.StatusCode, Is.EqualTo(System.Net.HttpStatusCode.BadRequest));
        Assert.That((await client.GetFromJsonAsync<RoomYamlDto>(roomUrl))!.Npcs!.Single().Waypoints![1], Is.EqualTo(new Point2D(184, 328)));
    }

    private static void DowngradeReference(string manifest, string version, RoomYamlSerializer serializer)
    {
        DowngradeManifest(manifest, version);
        var loungePath = Path.Combine(Path.GetDirectoryName(manifest)!, "rooms/lounge.yaml");
        var lounge = serializer.Deserialize(File.ReadAllText(loungePath));
        RemoveReactions(lounge);
        RemoveSpeech(lounge);
        if (lounge.Npcs is { Count: > 0 }) lounge.Npcs[0] = lounge.Npcs[0] with { Tour = null, FollowDistance = null };
        File.WriteAllText(loungePath, serializer.Serialize(lounge));
        var gardenPath = Path.Combine(Path.GetDirectoryName(manifest)!, "rooms/garden.yaml");
        var garden = serializer.Deserialize(File.ReadAllText(gardenPath));
        garden.Npcs = null;
        File.WriteAllText(gardenPath, serializer.Serialize(garden));
    }

    private static void DowngradeManifest(string manifest, string version)
    {
        // Knut is an NPC-only character. Older test worlds have no harbour dialogue.
        var harbourPath = Path.Combine(Path.GetDirectoryName(manifest)!, "rooms/harbour.yaml");
        var serializer = new RoomYamlSerializer();
        foreach (var file in Directory.GetFiles(Path.GetDirectoryName(harbourPath)!, "*.yaml"))
        {
            var room = serializer.Deserialize(File.ReadAllText(file));
            if (RemoveInventory(room)) File.WriteAllText(file, serializer.Serialize(room));
        }
        var harbour = serializer.Deserialize(File.ReadAllText(harbourPath));
        harbour.Npcs = null;
        File.WriteAllText(harbourPath, serializer.Serialize(harbour));

        var yaml = new YamlStream();
        using (var input = File.OpenText(manifest)) yaml.Load(input);
        var world = (YamlMappingNode)yaml.Documents.Single().RootNode;
        world.Children[new YamlScalarNode("formatVersion")] = new YamlScalarNode(version);
        var characters = (YamlSequenceNode)world.Children[new YamlScalarNode("characters")];
        var npcOnly = new YamlScalarNode("npcOnly");
        foreach (var character in characters.Children.Cast<YamlMappingNode>().ToArray())
        {
            if (character.Children.TryGetValue(npcOnly, out var value) && value is YamlScalarNode { Value: "true" })
                characters.Children.Remove(character);
            else
                foreach (var field in new[] { "speechImage", "topDownSpeechImage", "waveImage" })
                    character.Children.Remove(new YamlScalarNode(field));
        }
        using var output = File.CreateText(manifest);
        yaml.Save(output, assignAnchors: false);
    }

    // Strip only the post-1.16 fields from the temporary copies used for historical upgrades.
    private static bool RemoveInventory(RoomYamlDto room)
    {
        var changed = room.Details is not null;
        room.Details = null;
        foreach (var obj in room.Objects ?? [])
        {
            foreach (var state in obj.Interaction?.States ?? [])
            {
                changed |= state.InventoryItem is not null || state.TargetName is not null;
                state.InventoryItem = null;
                state.TargetName = null;
            }
            if (obj.Interaction is { } interaction)
                changed |= interaction.Actions.RemoveAll(action => action.GiveToNpc is not null) > 0;
            foreach (var action in obj.Interaction?.Actions ?? [])
            {
                changed |= action.UseItem is not null;
                action.UseItem = null;
            }
        }
        return changed;
    }

    private static void RemoveSpeech(RoomYamlDto room)
    {
        if (room.Npcs is not { Count: > 0 } npcs) return;
        npcs[0] = npcs[0] with
        {
            CharacterId = "bruno",
            Options = npcs[0].Options.Select(option => option with { Gesture = null }).ToList()
        };
    }

    private static void RemoveReactions(RoomYamlDto room)
    {
        foreach (var action in room.Objects!.SelectMany(obj => obj.Interaction?.Actions ?? []))
            action.NpcReaction = null;
    }
}
