using AdventureChat.Server.Services;
using NUnit.Framework;

namespace AdventureChat.ServerTests;

public class PackageAudioTests
{
    private static readonly string Root = Path.GetFullPath(Path.Combine(TestContext.CurrentContext.TestDirectory, "../../../../.."));
    private string _world = null!;
    private string Quay => Path.Combine(_world, "rooms/quay.yaml");
    private string Bell => Path.Combine(_world, "assets/audio/bell.wav");

    [SetUp]
    public void CopyWorld()
    {
        _world = Path.Combine(Path.GetTempPath(), $"audio-{Guid.NewGuid():N}");
        var source = Path.Combine(Root, "worlds/chimes");
        foreach (var file in Directory.GetFiles(source, "*", SearchOption.AllDirectories))
        {
            var destination = Path.Combine(_world, Path.GetRelativePath(source, file));
            Directory.CreateDirectory(Path.GetDirectoryName(destination)!);
            File.Copy(file, destination);
        }
    }

    [TearDown]
    public void Clean() => Directory.Delete(_world, true);

    [Test]
    public void OnlyNewFormatAllowsRoomAudio()
    {
        var quay = WorldPackage.Load(_world).LoadRooms().Single(room => room.Id == "quay");
        Assert.That(quay.Audio!.Actions!.Single().Sound, Is.EqualTo("assets/audio/bell.wav"));
        var prior = new RoomValidator(WorldPackage.FindSchema("room.schema.json", "1.24.0"));
        Assert.That(prior.Validate(quay).IsValid, Is.False);
        var manifest = Path.Combine(_world, "world.yaml");
        File.WriteAllText(manifest, File.ReadAllText(manifest).Replace("1.25.0", "1.24.0"));
        Assert.Throws<InvalidOperationException>(() => WorldPackage.Load(_world).LoadRooms());
        Assert.DoesNotThrow(() => WorldPackage.Load(Path.Combine(Root, "worlds/sail")).LoadRooms());
    }

    [TestCase("assets/audio/bell.wav", "assets/audio/missing.wav")]
    [TestCase("assets/audio/tide.wav", "assets/audio/../tide.wav")]
    [TestCase("assets/audio/lights.wav", "https://example.invalid/lights.wav")]
    [TestCase("objectId: bell", "objectId: absent")]
    [TestCase("actionId: press", "actionId: absent")]
    [TestCase("sound: assets/audio/bell.wav }", "sound: assets/audio/bell.wav }\n    - { objectId: bell, actionId: press, sound: assets/audio/tide.wav }")]
    public void InvalidBindingsFailDuringLoad(string before, string after)
    {
        var room = File.ReadAllText(Quay);
        Assert.That(room, Does.Contain(before));
        File.WriteAllText(Quay, room.Replace(before, after));
        Assert.Throws<InvalidOperationException>(() => WorldPackage.Load(_world).LoadRooms());
    }

    [TestCase(0, 0)]   // RIFF
    [TestCase(20, 3)]  // float
    [TestCase(22, 6)]  // channels
    [TestCase(34, 8)]  // sample size
    [TestCase(40, 1)]  // inconsistent payload length
    public void InvalidWavRejected(int offset, byte value)
    {
        var data = File.ReadAllBytes(Bell);
        data[offset] = value;
        File.WriteAllBytes(Bell, data);
        Assert.That(Assert.Throws<InvalidOperationException>(() => WorldPackage.Load(_world).LoadRooms())!.Message,
            Does.Contain("bell.wav"));
    }

    [TestCase(43)]
    [TestCase(8 * 1024 * 1024 + 2)]
    public void InvalidFileSizeRejected(int size)
    {
        using (var stream = File.OpenWrite(Bell)) stream.SetLength(size);
        Assert.Throws<InvalidOperationException>(() => WorldPackage.Load(_world).LoadRooms());
    }
}
