using AdventureChat.Server.Models;
using AdventureChat.Server.Services;
using NUnit.Framework;

namespace AdventureChat.ServerTests;

public class DocumentContentTests
{
    private static readonly string Fixture = Path.GetFullPath(Path.Combine(
        TestContext.CurrentContext.TestDirectory, "../../../../../tests/Fixtures/interactions"));
    private string _root = null!;

    [SetUp]
    public void CopyWorld()
    {
        _root = Path.Combine(Path.GetTempPath(), $"documents-{Guid.NewGuid():N}");
        foreach (var file in Directory.GetFiles(Fixture, "*", SearchOption.AllDirectories))
        {
            var destination = Path.Combine(_root, Path.GetRelativePath(Fixture, file));
            Directory.CreateDirectory(Path.GetDirectoryName(destination)!);
            File.Copy(file, destination);
        }
    }

    [TearDown]
    public void Cleanup() => Directory.Delete(_root, true);

    [Test]
    public void PagesKeepTheirTextAndOnlyRuntimeResolvesBothImagePaths()
    {
        AddDocuments("""[{ text: "Zeile 1\nZeile 2" }, { image: assets/images/table.png }]""",
            "[{ image: assets/images/background.png, text: '123' }]");
        var world = WorldPackage.Load(_root);
        var draft = world.LoadRooms().Single(room => room.Id == "next");
        var serializer = new RoomYamlSerializer();
        File.WriteAllText(Path.Combine(_root, "rooms/next.yaml"), serializer.Serialize(draft));
        var original = world.LoadRooms().Single(room => room.Id == "next");
        Assert.That(original.Details!.Single().Document!.Pages[1].Image, Is.EqualTo("assets/images/table.png"));
        var runtime = new RoomService(world: world).GetRoom("next")!;
        var pages = runtime.Details!.Single().Document!.Pages;
        Assert.That(pages[0].Text, Is.EqualTo("Zeile 1\nZeile 2"));
        Assert.That(pages[1].Image, Is.EqualTo("/world-assets/interactions/images/table.png"));
        var item = runtime.Objects!.Single().Interaction!.States.Single(state => state.Id == "open").InventoryItem!;
        Assert.That(item.Document!.Pages.Single().Image, Is.EqualTo("/world-assets/interactions/images/background.png"));
        Assert.That(item.Document.Pages.Single().Text, Is.EqualTo("123"));
    }

    [TestCase("[]")]
    [TestCase("[{}]")]
    [TestCase("[{ text: ' ' }]")]
    [TestCase("[{ text: Brief, html: falsch }]")]
    [TestCase("[{ image: assets/images/../table.png }]")]
    [TestCase("[{ image: assets/images/absent.png }]")]
    public void LoaderRejectsInvalidDetailPage(string pages)
    {
        AddDocuments(pages, null);
        Assert.Throws<InvalidOperationException>(() => WorldPackage.Load(_root).LoadRooms());
    }

    [Test]
    public void LoaderChecksImagesEvenForAnItemNotYetCollected()
    {
        AddDocuments(null, "[{ text: Brief }, { image: assets/images/absent.png }]");
        var failure = Assert.Throws<InvalidOperationException>(() => WorldPackage.Load(_root).LoadRooms());
        Assert.That(failure!.Message, Does.Contain("absent.png").And.Contain("pages[1]"));
    }

    [TestCase(16, 4000, true)]
    [TestCase(17, 1, false)]
    [TestCase(1, 4001, false)]
    public void LoaderBoundsPageCountAndText(int count, int length, bool valid)
    {
        var page = "{ text: " + new string('A', length) + " }";
        AddDocuments(null, "[" + string.Join(", ", Enumerable.Repeat(page, count)) + "]");
        if (valid) Assert.DoesNotThrow(() => WorldPackage.Load(_root).LoadRooms());
        else Assert.Throws<InvalidOperationException>(() => WorldPackage.Load(_root).LoadRooms());
    }

    [TestCase("1.20.0")]
    [TestCase("1.21.0")]
    public void EditorRefusesDocumentsExceedingTheRoomFileLimitBeforeReplacingFiles(string version)
    {
        AddDocuments(null, null, version);
        var world = WorldPackage.Load(_root);
        var paths = new ContentPathProvider(_root, WorldPackage.FindSchema("room.schema.json", version), _root, _root);
        var editor = new EditorService(paths, new RoomYamlSerializer(), new RoomValidator(paths.GetSchemaFilePath()),
            new RoomService(world: world), true, world);
        var room = editor.GetRoom("next")!;
        var page = new DocumentPage(new string('ö', 4000), null);
        var book = new ReadableDocument(Enumerable.Repeat(page, 16).ToList());
        room.Details = Enumerable.Range(1, 9)
            .Select(i => new RoomDetail(i * 10, 10, 5, 5, $"Plan {i}", "Hafen", Document: book)).ToList();
        var result = version == "1.21.0" ? editor.SaveRoom(room) : editor.SaveRoom(room, version, "1.21.0");
        Assert.That(result.Errors, Has.Some.Contains("1 MB"));
        Assert.That(WorldPackage.Load(_root).FormatVersion, Is.EqualTo(version));
        Assert.That(world.LoadRooms().Single(r => r.Id == "next").Details, Is.Null);
    }

    [TestCase("[{ text: Brief }]", null)]
    [TestCase(null, "[{ text: Brief }]")]
    public void DocumentsRequireExplicitUpgrade(string? detail, string? item)
    {
        Assert.DoesNotThrow(() => WorldPackage.Load(Fixture).LoadRooms());
        AddDocuments(detail, item, "1.20.0");
        Assert.Throws<InvalidOperationException>(() => WorldPackage.Load(_root).LoadRooms());
    }

    private void AddDocuments(string? detail, string? item, string version = "1.21.0")
    {
        var manifest = Path.Combine(_root, "world.yaml");
        File.WriteAllText(manifest, File.ReadAllText(manifest).Replace("1.6.0", version));
        var file = Path.Combine(_root, "rooms/next.yaml");
        var yaml = File.ReadAllText(file);
        if (item is not null)
            yaml = yaml.Replace("name: Offen,", "name: Offen, inventoryItem: { id: letter, name: Brief, " +
                "description: Papier, image: assets/images/table.png, document: { pages: " + item + " } },");
        if (detail is not null)
            yaml += "\ndetails:\n  - { x: 10, y: 20, width: 30, height: 40, name: Plan, description: Hafen, " +
                "document: { pages: " + detail + " } }\n";
        File.WriteAllText(file, yaml);
    }
}
