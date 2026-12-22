using AdventureChat.Server.Models;
using AdventureChat.Server.Services;
using NUnit.Framework;

namespace AdventureChat.ServerTests;

public class ReferenceTourArtTests
{
    private static WorldPackage LoadWorld() => WorldPackage.Load(Path.GetFullPath(
        Path.Combine(TestContext.CurrentContext.TestDirectory, "../../../../../worlds/reference")));

    [Test]
    public void ReferenceWorld_UsesPublishedNavigationFormatAndRevisedContentVersion()
    {
        var world = LoadWorld();
        Assert.That(world.FormatVersion, Is.EqualTo("1.17.0"));
        Assert.That(world.ContentVersion, Is.EqualTo("7.0.0"));
        Assert.That(world.Characters.Where(c => !c.NpcOnly).Select(c => c.Id),
            Is.EqualTo(new[] { "mara", "bruno", "tilda", "joris" }));
        Assert.That(world.Characters.Where(c => c.NpcOnly).Select(c => c.Id),
            Is.EquivalentTo(new[] { "nela", "knut" }));
        Assert.That(world.LoadRooms().Single(r => r.Id == "lounge").Npcs!.Single().CharacterId, Is.EqualTo("nela"));
    }

    [Test]
    public void ReferenceExits_NameTheirDestinationAndArriveBesideTheWayBack()
    {
        var rooms = LoadWorld().LoadRooms().Select(room => room.ToRoomDefinition()).ToDictionary(room => room.Id);
        foreach (var room in rooms.Values)
        foreach (var exit in room.Exits)
        {
            var destination = rooms[exit.TargetRoomId];
            var arrival = destination.Spawns.Single(spawn => spawn.Id == exit.TargetSpawnId).Position;
            var nearest = destination.Exits.MinBy(candidate => candidate.Position.DistanceTo(arrival));
            var journey = $"{room.Id}/{exit.Id} → {destination.Id}/{exit.TargetSpawnId}";
            Assert.That(exit.Label, Is.EqualTo(destination.Name), journey);
            Assert.That(nearest?.TargetRoomId, Is.EqualTo(room.Id), journey);
        }
    }

    private static IEnumerable<TestCaseData> TourRoutes()
    {
        yield return new TestCaseData("tour-map",
            new Point2D[] { new(140, 310), new(64, 182), new(330, 220), new(650, 90), new(900, 230), new(940, 220), new(1068, 80), new(1068, 110), new(1068, 145), new(1100, 165), new(1278, 198), new(180, 358) },
            new Point2D[] { new(195, 125), new(493, 125), new(930, 165), new(900, 175), new(630, 250), new(1155, 280), new(200, 220), new(100, 325), new(1020, 120), new(1040, 110), new(1125, 100), new(1200, 110) });
        yield return new TestCaseData("tour-depth",
            new Point2D[] { new(2, 267), new(100, 300), new(320, 240), new(320, 140), new(370, 140), new(570, 285), new(638, 270) },
            new Point2D[] { new(2, 288), new(638, 292), new(100, 180), new(325, 108), new(500, 180) });
        yield return new TestCaseData("tour-combined",
            new Point2D[] { new(2, 348), new(115, 346), new(210, 340), new(300, 328), new(245, 298), new(237, 248), new(165, 227), new(215, 140), new(319, 70), new(600, 325), new(1060, 222), new(1000, 117), new(922, 73), new(1090, 300), new(1070, 328), new(1160, 340), new(1278, 348) },
            new Point2D[] { new(45, 326), new(1220, 317), new(170, 290), new(225, 224), new(225, 300), new(245, 309), new(393, 69), new(600, 200), new(400, 180), new(850, 160), new(960, 209), new(1009, 231), new(1105, 302), new(1130, 300) });
        yield return new TestCaseData("lounge",
            new Point2D[] { new(203, 289), new(330, 258), new(572, 244) },
            new Point2D[] { new(202, 269) });
        yield return new TestCaseData("garden",
            new Point2D[] { new(65, 289), new(472, 289), new(540, 330), new(638, 330) },
            new Point2D[] { new(137, 267), new(330, 303) });
        yield return new TestCaseData("workshop",
            new Point2D[] { new(49, 118), new(370, 108), new(590, 322) },
            new Point2D[] { new(25, 343), new(622, 313) });
        yield return new TestCaseData("harbour",
            new Point2D[] { new(2, 328), new(66, 284), new(320, 300), new(610, 318) },
            new Point2D[] { new(320, 253), new(546, 260) });
        yield return new TestCaseData("coastal-steps",
            new Point2D[] { new(2, 135), new(100, 128), new(170, 175), new(260, 222), new(310, 245), new(415, 285), new(580, 330), new(638, 330) },
            new Point2D[] { new(44, 177), new(102, 144), new(181, 145), new(298, 200), new(248, 267), new(500, 273), new(635, 270) });
    }

    [TestCaseSource(nameof(TourRoutes))]
    public void TourRoutes_ConnectVisiblePathsAndExcludeScenery(
        string id, Point2D[] waypoints, Point2D[] scenery)
    {
        var room = LoadWorld().LoadRooms().Single(r => r.Id == id).ToRoomDefinition();
        var paths = new PathfindingService();
        var previous = room.SpawnPoint;
        foreach (var point in waypoints)
        {
            Assert.That(paths.CalculatePath(room.Geometry, previous, point).Success, Is.True,
                $"{id}: visible path {previous} -> {point}");
            previous = point;
        }
        foreach (var exit in room.Exits)
            Assert.That(paths.CalculatePath(room.Geometry, previous, exit.Position).Success, Is.True,
                $"{id}: exit {exit.Id}");
        foreach (var point in scenery)
            Assert.That(paths.CalculatePath(room.Geometry, room.SpawnPoint, point).Success, Is.False,
                $"{id}: scenery must not be walkable at {point}");
    }
}
