using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using AdventureChat.Server;
using AdventureChat.Server.Models;
using AdventureChat.Server.Services;
using NUnit.Framework;

namespace AdventureChat.ServerTests;

public class RoomDetailTests
{
    [TestCase("1.17.0")]
    [TestCase("1.19.0")]
    public async Task EditorUpgradePreservesDetailsInYamlPublishedRoomAndPreview(string target)
    {
        var root = Path.Combine(Path.GetTempPath(), $"room-details-{Guid.NewGuid():N}");
        try
        {
            var source = Path.GetFullPath(Path.Combine(TestContext.CurrentContext.TestDirectory, "../../../../../tests/Fixtures/interactions"));
            foreach (var file in Directory.GetFiles(source, "*", SearchOption.AllDirectories))
            {
                var destination = Path.Combine(root, Path.GetRelativePath(source, file));
                Directory.CreateDirectory(Path.GetDirectoryName(destination)!);
                File.Copy(file, destination);
            }

            await using var app = AppFactory.CreateApp(["--urls", "http://127.0.0.1:0", "--World:Root", root, "--authoring"]);
            await app.StartAsync();
            using var client = new HttpClient { BaseAddress = new Uri(app.Urls.Single()) };
            const string editorUrl = "/api/editor/rooms/hall";
            const string contentUrl = "/api/worlds/interactions/rooms/hall";
            var status = await client.GetFromJsonAsync<JsonElement>("/api/editor/status");
            client.DefaultRequestHeaders.Add("X-Author-Token", status.GetProperty("token").GetString());
            var draft = (await client.GetFromJsonAsync<RoomYamlDto>(editorUrl))!;
            var original = await client.GetFromJsonAsync<JsonElement>(contentUrl);
            var discovery = target == "1.19.0" ? new RoomDiscovery("071", "Der Griff gehörte zum Salzlager.") : null;
            draft.Details =
            [
                new(605, 0, 35, 40, "Fenster", "Salz hängt in den Ecken.", new() { ["take"] = "Dafür ist es zu fest verbaut." }),
                new(612, 4, 10, 10, "Griff", "Der Griff ist blank gerieben.", Discovery: discovery)
            ];
            using var legacySave = await client.PostAsJsonAsync(editorUrl, draft);
            Assert.That(legacySave.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));

            using var save = await client.PostAsJsonAsync(editorUrl + "?upgradeFrom=1.6.0&targetFormat=" + target, draft);
            Assert.That(save.StatusCode, Is.EqualTo(HttpStatusCode.OK), await save.Content.ReadAsStringAsync());
            var persisted = WorldPackage.Load(root).LoadRooms().Single(room => room.Id == "hall");
            Assert.That(persisted.Details!.Select(detail => detail.Name), Is.EqualTo(new[] { "Fenster", "Griff" }));
            Assert.That(persisted.Details![1].Discovery, Is.EqualTo(discovery));
            var published = await client.GetFromJsonAsync<JsonElement>(contentUrl);
            Assert.That(published.GetProperty("geometry").GetRawText(), Is.EqualTo(original.GetProperty("geometry").GetRawText()));
            Assert.That(published.GetProperty("objects").GetRawText(), Is.EqualTo(original.GetProperty("objects").GetRawText()));
            var editor = await client.GetFromJsonAsync<JsonElement>(editorUrl);
            var preview = await client.PostAsJsonAsync("/api/editor/preview-snapshot",
                new { room = persisted, position = new { x = 100, y = 300 } });
            Assert.That(preview.StatusCode, Is.EqualTo(HttpStatusCode.OK), await preview.Content.ReadAsStringAsync());
            var previewResult = await preview.Content.ReadFromJsonAsync<JsonElement>();
            foreach (var room in new[] { editor, published, previewResult.GetProperty("snapshot").GetProperty("room") })
            {
                var details = room.GetProperty("details");
                Assert.That(details.GetArrayLength(), Is.EqualTo(2));
                Assert.That(details[0].GetProperty("name").GetString(), Is.EqualTo("Fenster"));
                Assert.That(details[0].GetProperty("x").GetInt32(), Is.EqualTo(605));
                Assert.That(details[0].GetProperty("description").GetString(), Is.EqualTo("Salz hängt in den Ecken."));
                Assert.That(details[0].GetProperty("replies").GetProperty("take").GetString(), Is.EqualTo("Dafür ist es zu fest verbaut."));
                Assert.That(details[1].GetProperty("name").GetString(), Is.EqualTo("Griff"));
            }
            await app.StopAsync();
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }

    [TestCase("out-of-bounds")]
    [TestCase("overflow")]
    [TestCase("missing-size")]
    [TestCase("blank-name")]
    [TestCase("blank-reply")]
    [TestCase("unknown-verb")]
    public void AuthoringRejectsInvalidRoomDetails(string scenario)
    {
        var source = Path.GetFullPath(Path.Combine(TestContext.CurrentContext.TestDirectory, "../../../../../tests/Fixtures/interactions"));
        var draft = WorldPackage.Load(source).LoadRooms().Single(room => room.Id == "hall");
        var detail = new RoomDetail(605, 0, 35, 40, "Fenster", "Salz hängt in den Ecken.");
        draft.Details = [scenario switch
        {
            "out-of-bounds" => detail with { X = 606 },
            "overflow" => detail with { Width = int.MaxValue },
            "missing-size" => detail with { Height = 0 },
            "blank-name" => detail with { Name = "  " },
            "blank-reply" => detail with { Replies = new() { ["take"] = "  " } },
            _ => detail with { Replies = new() { ["give"] = "Gib es mir." } }
        }];
        var validator = new RoomValidator(WorldPackage.FindSchema("room.schema.json", "1.17.0"));
        Assert.That(validator.Validate(draft).IsValid, Is.False);
    }
}
