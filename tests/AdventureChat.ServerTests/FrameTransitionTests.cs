using AdventureChat.Server.Models;
using AdventureChat.Server.Services;
using NUnit.Framework;

namespace AdventureChat.ServerTests;

public class FrameTransitionTests
{
    private static readonly string Root = Path.GetFullPath(Path.Combine(TestContext.CurrentContext.TestDirectory, "../../../../.."));
    private string _world = null!;

    [SetUp]
    public void Prepare()
    {
        _world = Path.Combine(Path.GetTempPath(), $"frames-{Guid.NewGuid():N}");
        var source = Path.Combine(Root, "tests/Fixtures/interactions");
        foreach (var file in Directory.GetFiles(source, "*", SearchOption.AllDirectories))
        {
            var destination = Path.Combine(_world, Path.GetRelativePath(source, file));
            Directory.CreateDirectory(Path.GetDirectoryName(destination)!);
            File.Copy(file, destination);
        }
        File.Copy(Path.Combine(Root, "worlds/reference/assets/images/workshop-mara-gesture.png"),
            Path.Combine(_world, "assets/images/gesture.png"));
        Replace("world.yaml", "1.6.0", "1.24.0");
        Replace("rooms/hall.yaml", "x: 240, y: 200", "x: 200, y: 200");
        Replace("rooms/hall.yaml", "name: Zurückgeschoben, image: assets/images/table.png", "name: Zurückgeschoben, image: assets/images/background.png");
        Replace("rooms/hall.yaml", "      actions:\n        - { id: pull,", """
                  transitions:
                    - from: table
                      to: pulled
                      durationMs: 600
                      frames:
                        - { image: assets/images/table.png, durationMs: 50 }
                        - { image: assets/images/background.png, durationMs: 150 }
                        - { image: assets/images/table.png, durationMs: 400 }
                      sprites: { hero: assets/images/gesture.png }
                  actions:
                    - { id: pull,
            """);
    }

    [TearDown]
    public void Clean() => Directory.Delete(_world, true);

    private void Replace(string file, string before, string after)
    {
        var path = Path.Combine(_world, file);
        var text = File.ReadAllText(path).ReplaceLineEndings("\n");
        Assert.That(text, Does.Contain(before));
        File.WriteAllText(path, text.Replace(before, after));
    }

    [Test]
    public void DifferentEndImagesAtTheSamePositionRoundTrip()
    {
        var world = WorldPackage.Load(_world);
        var room = world.LoadRooms().Single(room => room.Id == "hall");
        var saved = new RoomYamlSerializer().Serialize(room);
        Assert.That(saved, Does.Contain("frames:").And.Contain("hero: assets/images/gesture.png"));
        File.WriteAllText(Path.Combine(_world, "rooms/hall.yaml"), saved);
        Assert.DoesNotThrow(() => world.LoadRooms());
        var runtime = new RoomService(world: world).GetRoom("hall")!;
        var transition = runtime.Objects!.Single(obj => obj.Id == "chair").Interaction!.Transitions!.Single();
        Assert.That(transition.Frames![1].Image, Is.EqualTo("/world-assets/interactions/images/background.png"));
        Assert.That(transition.Sprites!["hero"], Is.EqualTo("/world-assets/interactions/images/gesture.png"));
    }

    [Test]
    public void ClassicPositionsRemainUsableButFramesRequireExplicitUpgrade()
    {
        var fixture = Path.Combine(Root, "tests/Fixtures/interactions");
        Assert.DoesNotThrow(() => WorldPackage.Load(fixture).LoadRooms());
        var draft = WorldPackage.Load(_world).LoadRooms().Single(room => room.Id == "hall");
        var prior = new RoomValidator(WorldPackage.FindSchema("room.schema.json", "1.23.0"));
        Assert.That(prior.Validate(draft).Errors, Has.Some.Contains("1.24.0"));
        Replace("world.yaml", "1.24.0", "1.23.0");
        Assert.Throws<InvalidOperationException>(() => WorldPackage.Load(_world).LoadRooms());
    }

    [TestCase("durationMs: 600", "durationMs: 601")]
    [TestCase("durationMs: 600", "durationMs: 5001")]
    [TestCase("durationMs: 50", "durationMs: 49")]
    [TestCase("durationMs: 400", "durationMs: 5001")]
    [TestCase("image: assets/images/table.png, durationMs: 400", "image: assets/images/missing.png, durationMs: 400")]
    [TestCase("image: assets/images/table.png, durationMs: 400", "image: assets/images/../table.png, durationMs: 400")]
    [TestCase("sprites: { hero:", "sprites: { stranger:")]
    [TestCase("hero: assets/images/gesture.png", "hero: assets/images/missing.png")]
    [TestCase("width: 80, height: 80 }, depthY: 280 }\n      transitions", "width: 81, height: 80 }, depthY: 280 }\n      transitions")]
    public void LoaderRejectsInvalidFramesAndSpriteReferences(string before, string after)
    {
        Replace("rooms/hall.yaml", before, after);
        Assert.Throws<InvalidOperationException>(() => WorldPackage.Load(_world).LoadRooms());
    }

    [Test]
    public void SpriteWidthMustMatchFrameCount()
    {
        Replace("rooms/hall.yaml", "hero: assets/images/gesture.png", "hero: assets/images/table.png");
        var failure = Assert.Throws<InvalidOperationException>(() => WorldPackage.Load(_world).LoadRooms());
        Assert.That(failure!.Message, Does.Contain("Object 'chair', transition").And.Contain("3 square frame"));
    }

    [TestCase(1, 100, false)]
    [TestCase(2, 50, true)]
    [TestCase(16, 300, true)]
    [TestCase(17, 100, false)]
    [TestCase(2, 2500, true)]
    [TestCase(2, 2501, false)]
    public void BoundsForFrameCountAndTotalDuration(int count, int duration, bool valid)
    {
        var world = WorldPackage.Load(_world);
        var draft = world.LoadRooms().Single(room => room.Id == "hall");
        var sequence = draft.Objects!.Single(obj => obj.Id == "chair").Interaction!.Transitions!.Single();
        sequence.Sprites = null;
        sequence.DurationMs = count * duration;
        sequence.Frames = Enumerable.Repeat(new ObjectFrame("assets/images/table.png", duration), count).ToList();
        File.WriteAllText(Path.Combine(_world, "rooms/hall.yaml"), new RoomYamlSerializer().Serialize(draft));
        if (valid) Assert.DoesNotThrow(() => world.LoadRooms());
        else Assert.Throws<InvalidOperationException>(() => world.LoadRooms());
    }

    [Test]
    public void AClassicPositionTransitionCannotAttachSpriteSheets()
    {
        var world = WorldPackage.Load(_world);
        var draft = world.LoadRooms().Single(room => room.Id == "hall");
        var interaction = draft.Objects!.Single(obj => obj.Id == "chair").Interaction!;
        interaction.States[1].Image = interaction.States[0].Image;
        interaction.States[1].Position.X += 40;
        var transition = interaction.Transitions!.Single();
        transition.Frames = null;
        var validator = new RoomValidator(WorldPackage.FindSchema("room.schema.json", "1.24.0"));
        Assert.That(validator.Validate(draft).Errors, Has.Some.Contains("frames"));
        transition.Sprites = null;
        Assert.That(validator.Validate(draft).Errors, Is.Empty);
    }

    [Test]
    public void SuccessfulPrimaryChangeAloneAnimatesTheActorAndAReverseCanInterruptBothObjects()
    {
        var world = WorldPackage.Load(_world);
        var rooms = new RoomService(world: world);
        var hall = rooms.GetRoom("hall")!;
        var chair = hall.Objects!.Single(obj => obj.Id == "chair").Interaction!;
        chair.Actions.Single(action => action.Id == "pull").Effects = [new() { Room = "next", Object = "gate", State = "open" }];
        chair.Actions.Single(action => action.Id == "push").Effects = [new() { Room = "next", Object = "gate", State = "closed" }];
        var sequence = chair.Transitions!.Single();
        rooms.GetRoom("next")!.Objects!.Single().Interaction!.Transitions =
            [new() { From = "closed", To = "open", DurationMs = sequence.DurationMs, Frames = sequence.Frames, Sprites = sequence.Sprites }];
        var clock = new TestClock();
        var manager = new RoomSessionManager(rooms, new PathfindingService(), clock);
        var actor = manager.JoinRoom("a", "hall", "Ada", characterId: "hero").Session!;
        manager.JoinRoom("b", "next", "Bea");
        ObjectStateDto Chair() => manager.GetSnapshot("a")!.ObjectStates!.Single(state => state.ObjectId == "chair");
        ObjectStateDto Gate() => manager.GetSnapshot("b")!.ObjectStates!.Single();

        Assert.That(manager.RequestObjectAction("a", new("hall", "chair", "pull", 1)).Success, Is.False);
        Assert.That(Chair().Transition, Is.Null);
        Assert.That(Gate().Transition, Is.Null);
        Assert.That(manager.RequestObjectAction("a", new("hall", "chair", "pull", 0)).Success, Is.True);
        clock.Now += TimeSpan.FromMilliseconds(250);
        var joined = manager.JoinRoom("c", "hall", "Carl").Snapshot!;
        var current = joined.ObjectStates!.Single(state => state.ObjectId == "chair");
        Assert.That(current.StateId, Is.EqualTo("pulled"));
        Assert.That(current.Transition!.ActorId, Is.EqualTo(actor.SessionId));
        Assert.That(current.Transition.ElapsedMs, Is.EqualTo(250));
        Assert.That(Gate().Transition!.ActorId, Is.Null);
        Assert.That(Gate().Transition!.ElapsedMs, Is.EqualTo(250));
        Assert.That(manager.RequestObjectAction("c", new("hall", "chair", "push", joined.ObjectRevision)).Success, Is.True);
        Assert.That(Chair(), Is.EqualTo(new ObjectStateDto("chair", "table")));
        Assert.That(Gate(), Is.EqualTo(new ObjectStateDto("gate", "closed")));
        Assert.That(manager.RequestObjectAction("a", new("hall", "chair", "pull", manager.GetSnapshot("a")!.ObjectRevision)).Success, Is.True);
        clock.Now += TimeSpan.FromMilliseconds(600);
        Assert.That(Chair(), Is.EqualTo(new ObjectStateDto("chair", "pulled")));
        Assert.That(Gate(), Is.EqualTo(new ObjectStateDto("gate", "open")));
    }

    private sealed class TestClock : TimeProvider
    {
        public DateTimeOffset Now { get; set; } = DateTimeOffset.UnixEpoch;
        public override DateTimeOffset GetUtcNow() => Now;
    }
}
