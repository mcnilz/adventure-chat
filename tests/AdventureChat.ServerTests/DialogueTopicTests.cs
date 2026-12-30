using AdventureChat.Server.Models;
using AdventureChat.Server.Services;
using NUnit.Framework;

namespace AdventureChat.ServerTests;

public class DialogueTopicTests
{
    private const string Guide = """

        npcs:
          - id: guide
            name: Lotse
            characterId: mara
            position: { x: 40, y: 50 }
            talkPoint: { x: 60, y: 50 }
            options:
              - { id: ask, text: Wo ist der Hafen?, reply: Am Fluss., next: port, lines: [{ speaker: player, text: Und dann? }, { speaker: npc, text: Nach links. }] }
              - { id: bye, text: Tschüss, reply: Gute Fahrt!, next: end }
              - { id: wait, text: Wann?, reply: Morgens., topic: port }
              - { id: back, text: Zurück, reply: Gern., topic: port, next: start }
        """;

    private static RoomYamlDto Read(string guide = Guide)
    {
        var serializer = new RoomYamlSerializer();
        return serializer.Deserialize(serializer.Serialize(DynamicNavigationTests.Room()) + guide);
    }

    [Test]
    public void DialogueTopicsRequireAnUpgradeAndSurviveSaving()
    {
        var room = Read();
        var current = new RoomValidator(WorldPackage.FindSchema("room.schema.json", "1.23.0"));
        Assert.That(current.Validate(room).Errors, Is.Empty);
        var saved = new RoomYamlSerializer().Serialize(RoomYamlDto.FromRoomDefinition(room.ToRoomDefinition()));
        Assert.That(saved, Does.Contain("Nach links.").And.Contain("next:").And.Contain("topic:"));
        var legacy = new RoomValidator(WorldPackage.FindSchema("room.schema.json", "1.22.0"));
        Assert.That(legacy.Validate(room).Errors, Has.Some.Contains("1.23.0"));
    }

    [Test]
    public void ChoicesRequireTheCurrentTopicAndUnmodifiedLinesForThisConversation()
    {
        var room = Read().ToRoomDefinition();
        var rooms = new RoomService();
        rooms.RegisterOrUpdateRoom(room);
        var sessions = new RoomSessionManager(rooms, new PathfindingService());
        foreach (var id in new[] { "first", "second" })
            Assert.That(sessions.JoinRoom(id, room.Id, id, new(60, 50)).Success, Is.True);
        NpcDialogueResult Talk(string player, AvailableDialogueOption? choice = null) =>
            sessions.RequestNpcDialogue(player, new(room.Id, "guide", choice, "visit"));

        var entry = Talk("first");
        Assert.That(entry.Options!.Select(o => o.Id), Is.EqualTo(new[] { "ask", "bye" }));
        Talk("second");
        var ask = entry.Options![0];
        var copied = ask with { Lines = ask.Lines!.Select(line => line with { }).ToArray() };
        Assert.That(Talk("first", copied with { Lines = [new("npc", "Falsch")] }).Error, Is.Not.Null);
        var port = Talk("first", copied);
        Assert.That(port.Selected!.Lines!.Select(line => line.Speaker), Is.EqualTo(new[] { "player", "npc" }));
        Assert.That(port.Options!.Select(o => o.Id), Is.EqualTo(new[] { "wait", "back" }));
        Assert.That(Talk("second", port.Options![0]).Error, Is.Not.Null);
        Assert.That(Talk("first", ask).Error, Is.Not.Null);
        Assert.That(Talk("first", port.Options[0]).Options![0].Id, Is.EqualTo("wait"));
        Assert.That(Talk("first", port.Options[1]).Options![0].Id, Is.EqualTo("ask"));
        var end = Talk("first", entry.Options[1]);
        Assert.That(end.Options, Is.Empty);
        Assert.That(end.Selected!.Next, Is.EqualTo("end"));
        Assert.That(Talk("first", ask).Error, Is.Not.Null);
        Assert.That(Talk("first").Options![0].Id, Is.EqualTo("ask"));
        Talk("first", ask);
        sessions.EndNpcDialogue("first", "visit");
        Assert.That(Talk("first", port.Options[0]).Error, Is.Not.Null);
        Assert.That(Talk("first").Options![0].Id, Is.EqualTo("ask"));
    }

    [TestCase("next: port", "next: PORT", "unknown topic")]
    [TestCase("next: port", "next: start", "unreachable")]
    [TestCase("next: port", "topic: port, next: port", "unreachable")]
    [TestCase("topic: port", "topic: end", "valid ID")]
    [TestCase("speaker: npc", "speaker: visitor", "speaker")]
    [TestCase("text: Nach links.", "text: ' '", "lines")]
    [TestCase("id: wait", "id: ASK", "unique dialogue option")]
    [TestCase("topic: port, next: start", "topic: port, next: start, lines: []", "lines")]
    public void InvalidTopicsAndLinesAreRejected(string before, string after, string error)
    {
        var room = Read(Guide.Replace(before, after));
        var validator = new RoomValidator(WorldPackage.FindSchema("room.schema.json", "1.23.0"));
        Assert.That(validator.Validate(room).Errors, Has.Some.Contains(error));
    }

    [TestCase(8, 8, 8, 400, true)]
    [TestCase(9, 8, 1, 1, false)]
    [TestCase(1, 9, 1, 1, false)]
    [TestCase(1, 2, 9, 1, false)]
    [TestCase(1, 2, 1, 401, false)]
    public void TopicOptionAndLineLimits(int topics, int options, int lines, int length, bool valid)
    {
        var room = Read();
        var questions = room.Npcs!.Single().Options;
        questions.Clear();
        for (var i = 0; i < topics; i++)
        for (var j = 0; j < options; j++)
            questions.Add(new($"o{i}_{j}", $"Frage {j}", "Antwort",
                Topic: i == 0 ? null : $"topic{i}", Next: i + 1 == topics ? "start" : $"topic{i + 1}",
                Lines: Enumerable.Repeat(new DialogueLine("npc", new string('A', length)), lines).ToList()));
        var validator = new RoomValidator(WorldPackage.FindSchema("room.schema.json", "1.23.0"));
        Assert.That(validator.Validate(room).IsValid, Is.EqualTo(valid));
    }

    [Test]
    public void EveryConversationNeedsAnEntry()
    {
        var room = Read(Guide.Replace("next: port", "topic: port, next: port").Replace("next: end", "topic: port, next: end"));
        var validator = new RoomValidator(WorldPackage.FindSchema("room.schema.json", "1.23.0"));
        Assert.That(validator.Validate(room).Errors, Has.Some.Contains("start topic"));
    }

    [Test]
    public void NoAutomaticTransitionsInTheWorldFormat()
    {
        var validator = new RoomValidator(WorldPackage.FindSchema("room.schema.json", "1.23.0"));
        var json = System.Text.Json.JsonSerializer.Serialize(Read(), new System.Text.Json.JsonSerializerOptions
        {
            PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase,
            DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
        });
        Assert.That(validator.ValidateJson(json).Errors, Is.Empty);
        var auto = json.Replace("\"next\":\"port\"", "\"next\":\"port\",\"automatic\":true");
        Assert.That(validator.ValidateJson(auto).IsValid, Is.False);
        var old = new RoomValidator(WorldPackage.FindSchema("room.schema.json", "1.22.0"));
        Assert.That(old.ValidateJson(json).IsValid, Is.False);
    }
}
