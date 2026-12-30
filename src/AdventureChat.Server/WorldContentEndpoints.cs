using AdventureChat.Server.Services;
using AdventureChat.Server.Models;

namespace AdventureChat.Server;

internal static class WorldContentEndpoints
{
    public static void MapWorldContent(this WebApplication app, List<WorldPackage> worlds)
    {
        app.MapGet("/world-assets/{id}/images/{**path}", (string id, string? path, HttpContext context) =>
        {
            var selected = worlds.Find(w => string.Equals(w.Id, id, StringComparison.OrdinalIgnoreCase));
            if (selected is null || string.IsNullOrEmpty(path) || !string.Equals(Path.GetExtension(path), ".png", StringComparison.OrdinalIgnoreCase)) return Results.NotFound();
            try
            {
                var file = WorldPackage.SafePath(selected.Root, "assets/images/" + path, true);
                context.Response.Headers.CacheControl = "no-store";
                return Results.File(file, "image/png");
            }
            catch (Exception ex) when (ex is InvalidOperationException or IOException or UnauthorizedAccessException) { return Results.NotFound(); }
        });
        app.MapGet("/world-assets/{id}/audio/{file}", (string id, string file, HttpContext context) =>
        {
            var selected = worlds.Find(w => string.Equals(w.Id, id, StringComparison.OrdinalIgnoreCase));
            if (selected is null) return Results.NotFound();
            try
            {
                var path = PackageAudio.CheckFile(selected.Root, "assets/audio/" + file);
                context.Response.Headers.CacheControl = "no-store";
                return Results.File(path, "audio/wav", enableRangeProcessing: true);
            }
            catch (Exception ex) when (ex is InvalidOperationException or IOException or UnauthorizedAccessException)
            { return Results.NotFound(); }
        });
        app.MapGet("/api/worlds", (WorldRuntimeCatalog catalog) => Results.Ok(worlds.Select(w => new
        {
            w.Id, w.Name, w.ContentVersion, w.FormatVersion, w.PlayMode,
            hasAudio = catalog.Find(w.Id)?.Rooms.GetAllRooms().Any(room => room.Audio is not null) == true
        })));
        app.MapGet("/api/worlds/{id}/characters", (string id) =>
        {
            var world = worlds.Find(w => string.Equals(w.Id, id, StringComparison.OrdinalIgnoreCase));
            return world is null ? Results.NotFound() : Results.Ok(new
            {
                world.DefaultCharacterId,
                characters = world.Characters.Select(c => new
                {
                    c.Id, c.Name, c.FrameWidth, c.FrameHeight, c.NpcOnly,
                    imageUrl = c.ImageUrl(world.Id),
                    topDownImageUrl = c.TopDownImageUrl(world.Id),
                    speechImageUrl = CharacterDefinition.AssetUrl(world.Id, c.SpeechImage),
                    topDownSpeechImageUrl = CharacterDefinition.AssetUrl(world.Id, c.TopDownSpeechImage),
                    waveImageUrl = CharacterDefinition.AssetUrl(world.Id, c.WaveImage)
                })
            });
        });
        app.MapGet("/api/worlds/{id}/start", (string id) =>
        {
            var selected = worlds.Find(w => string.Equals(w.Id, id, StringComparison.OrdinalIgnoreCase));
            return selected is null ? Results.NotFound() : Results.Ok(new { roomId = selected.StartRoom });
        });
        app.MapGet("/api/worlds/{worldId}/rooms/{id}", (string worldId, string id, WorldRuntimeCatalog catalog) =>
            RoomContent(catalog.Find(worldId)?.Rooms.GetRoom(id)));

    }
    internal static IResult RoomContent(RoomDefinition? room)
    {
        if (room is null)
        {
            return Results.NotFound(new { error = "Room not found." });
        }

        return Results.Ok(new
        {
            id = room.Id,
            name = room.Name,
            width = room.Width,
            height = room.Height,
            backgroundUrl = room.BackgroundUrl,
            spawnPoint = new { x = room.SpawnPoint.X, y = room.SpawnPoint.Y },
            geometry = new
            {
                outerBoundary = room.Geometry.OuterBoundary.Vertices.Select(v => new { x = v.X, y = v.Y }),
                obstacles = room.Geometry.Obstacles.Select(obs => obs.Vertices.Select(v => new { x = v.X, y = v.Y }))
            },
            spawns = room.Spawns.Select(s => new { id = s.Id, position = new { x = s.Position.X, y = s.Position.Y } }),
            exits = room.Exits.Select(e => new
            {
                id = e.Id,
                position = new { x = e.Position.X, y = e.Position.Y },
                radius = e.Radius,
                bounds = e.Bounds != null ? new { x = e.Bounds.X, y = e.Bounds.Y, width = e.Bounds.Width, height = e.Bounds.Height } : null,
                label = e.Label,
                target = new { room = e.TargetRoomId, spawn = e.TargetSpawnId }
            }),
            room.DepthScale, room.Objects, room.Perspective, room.ActorHeight, room.WalkSpeed, room.Viewport, room.Details, room.Audio,
            notes = room.Notes
        });
    }

}
