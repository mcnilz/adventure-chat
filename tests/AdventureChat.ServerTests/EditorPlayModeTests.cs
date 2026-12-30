using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using AdventureChat.Server;
using AdventureChat.Server.Models;
using AdventureChat.Server.Services;
using NUnit.Framework;

namespace AdventureChat.ServerTests;

public class EditorPlayModeTests
{
    [TestCase(false)]
    [TestCase(true)]
    public async Task EditorChangesPlayModeOnlyWithSupportedFormatAndValidRoom(bool flowStyle)
    {
        var source = Path.GetFullPath(Path.Combine(TestContext.CurrentContext.TestDirectory, "../../../../../tests/Fixtures/interactions"));
        var root = Path.Combine(Path.GetTempPath(), $"editor-play-mode-{Guid.NewGuid():N}");
        try
        {
            foreach (var file in Directory.GetFiles(source, "*", SearchOption.AllDirectories))
            {
                var destination = Path.Combine(root, Path.GetRelativePath(source, file));
                Directory.CreateDirectory(Path.GetDirectoryName(destination)!);
                File.Copy(file, destination);
            }

            var manifest = Path.Combine(root, "world.yaml");
            if (flowStyle)
            {
                var fields = new YamlDotNet.Serialization.DeserializerBuilder().WithAttemptingUnquotedStringTypeDeserialization().Build()
                    .Deserialize<object>(File.ReadAllText(manifest));
                File.WriteAllText(manifest, new YamlDotNet.Serialization.SerializerBuilder().JsonCompatible().Build().Serialize(fields));
            }
            const string authorComment = "# Editor keeps author comments";
            File.AppendAllText(manifest, Environment.NewLine + authorComment + Environment.NewLine);
            var original = File.ReadAllText(manifest);
            await using var app = AppFactory.CreateApp(["--urls", "http://127.0.0.1:0", "--World:Root", root, "--authoring"]);
            await app.StartAsync();
            using var client = new HttpClient { BaseAddress = new Uri(app.Urls.Single()) };
            const string statusUrl = "/api/editor/status";
            const string editorUrl = "/api/editor/rooms/hall";
            const string upgrade = "?upgradeFrom=1.6.0&targetFormat=1.18.0";
            var status = await client.GetFromJsonAsync<JsonElement>(statusUrl);
            client.DefaultRequestHeaders.Add("X-Author-Token", status.GetProperty("token").GetString());
            var draft = (await client.GetFromJsonAsync<RoomYamlDto>(editorUrl))!;
            var originalWidth = draft.Size.Width;
            using var unsupported = await client.PostAsJsonAsync(editorUrl + "?playMode=solo", draft);
            Assert.That(unsupported.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            using var invalidMode = await client.PostAsJsonAsync(editorUrl + upgrade + "&playMode=party", draft);
            Assert.That(invalidMode.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            draft.Size.Width = 0;
            using var invalidRoom = await client.PostAsJsonAsync(editorUrl + upgrade + "&playMode=solo", draft);
            Assert.That(invalidRoom.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(File.ReadAllText(manifest), Is.EqualTo(original));

            draft.Size.Width = originalWidth;
            using var saved = await client.PostAsJsonAsync(editorUrl + upgrade + "&playMode=solo", draft);
            Assert.That(saved.StatusCode, Is.EqualTo(HttpStatusCode.OK), await saved.Content.ReadAsStringAsync());
            Assert.That(WorldPackage.Load(root).FormatVersion, Is.EqualTo("1.18.0"));
            Assert.That(File.ReadAllText(manifest), Does.Contain("playMode: solo").And.Contain(authorComment));
            Assert.That((await client.GetFromJsonAsync<JsonElement>(statusUrl)).GetProperty("playMode").GetString(), Is.EqualTo("solo"));

            using var roomOnly = await client.PostAsJsonAsync(editorUrl, draft);
            Assert.That(roomOnly.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(File.ReadAllText(manifest), Does.Contain("playMode: solo"));
            using var shared = await client.PostAsJsonAsync(editorUrl + "?playMode=shared", draft);
            Assert.That(shared.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(File.ReadAllText(manifest), Does.Contain("playMode: shared").And.Contain(authorComment));
            using var reset = await client.PostAsJsonAsync(editorUrl + "?playMode=", draft);
            Assert.That(reset.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(File.ReadAllText(manifest), Does.Not.Contain("playMode:").And.Contain(authorComment));
            Assert.That(WorldPackage.Load(root).LoadRooms(), Is.Not.Empty);
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }
}
