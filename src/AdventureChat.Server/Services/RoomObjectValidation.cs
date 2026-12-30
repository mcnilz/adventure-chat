using System.Buffers.Binary;
using System.Text.RegularExpressions;
using AdventureChat.Server.Models;

namespace AdventureChat.Server.Services;

internal static class RoomObjectValidation
{
    public static void Validate(RoomYamlDto room, bool supported, List<string> errors)
    {
        if (room.Objects is null) return;
        if (!supported) errors.Add("objects requires world format 1.4.0.");
        if (room.Objects.Count > 128) errors.Add("objects allows at most 128 objects.");
        var ids = new HashSet<string>(StringComparer.Ordinal);
        foreach (var obj in room.Objects)
        {
            if (obj is null || obj.Id is null || !Regex.IsMatch(obj.Id, "^[a-zA-Z0-9_-]{1,64}$") || !ids.Add(obj.Id))
            { errors.Add("objects requires unique valid IDs (1–64 ASCII letters, digits, _ or -)."); continue; }
            bool Integer(double v) => double.IsFinite(v) && v == Math.Truncate(v);
            if (obj.Position is null || obj.Size is null || obj.Size.Width < 1 || obj.Size.Height < 1 ||
                !Integer(obj.Position.X) || !Integer(obj.Position.Y) || obj.Position.X < 0 || obj.Position.Y < 0 ||
                obj.Position.X + obj.Size.Width > room.Size.Width || obj.Position.Y + obj.Size.Height > room.Size.Height ||
                !Integer(obj.DepthY) || obj.DepthY < 0 || obj.DepthY > room.Size.Height)
                errors.Add($"Object '{obj.Id}': integer position/positive size must fit inside room; depthY must be within room height.");
            if (string.IsNullOrWhiteSpace(obj.Image) || !obj.Image.StartsWith("assets/images/", StringComparison.Ordinal) ||
                !obj.Image.EndsWith(".png", StringComparison.OrdinalIgnoreCase))
                errors.Add($"Object '{obj.Id}': image must be a PNG under assets/images.");
        }
    }

    public static void ValidateImages(string root, RoomYamlDto room,
        IReadOnlyList<CharacterDefinition> characters)
    {
        foreach (var detail in room.Details ?? [])
            ValidatePages(root, detail.Name, detail.Document);
        foreach (var obj in room.Objects ?? [])
        {
            ValidateImage(root, obj.Id, obj.Image);
            foreach (var state in obj.Interaction?.States ?? [])
            {
                ValidateImage(root, obj.Id, state.Image);
                if (state.InventoryItem is { } item)
                {
                    ValidateImage(root, obj.Id, item.Image);
                    ValidatePages(root, item.Id, item.Document);
                }
            }
            foreach (var transition in obj.Interaction?.Transitions ?? [])
            {
                if (transition.Frames is not { } frames) continue;
                foreach (var frame in frames) ValidateImage(root, obj.Id, frame.Image, transition: transition);
                foreach (var (id, image) in transition.Sprites ?? [])
                {
                    if (!characters.Any(character => character.Id == id))
                        throw new InvalidOperationException($"Object '{obj.Id}': transition references unknown character '{id}'.");
                    ValidateImage(root, obj.Id, image, frames.Count, transition);
                }
            }
            foreach (var action in obj.Interaction?.Actions ?? [])
            {
                if (action.ActorAnimation is not { Sprites: { } sprites } animation) continue;
                foreach (var (id, image) in sprites)
                {
                    if (!characters.Any(character => character.Id == id))
                        throw new InvalidOperationException($"Object '{obj.Id}', action '{action.Id}': actorAnimation references unknown character '{id}'.");
                    ValidateImage(root, obj.Id, image, animation.DurationMs is null ? 1 : 3);
                }
            }
        }
    }

    private static void ValidatePages(string root, string source, ReadableDocument? document)
    {
        if (document is null) return;
        for (var index = 0; index < document.Pages.Count; index++)
            if (document.Pages[index].Image is { } image)
                ValidateImage(root, $"{source} document.pages[{index}]", image);
    }

    private static void ValidateImage(string root, string objectId, string image, int? squareFrames = null,
        ObjectTransition? transition = null)
    {
            try
            {
                if (string.IsNullOrWhiteSpace(image) || !image.StartsWith("assets/images/", StringComparison.Ordinal) || !image.EndsWith(".png", StringComparison.OrdinalIgnoreCase))
                    throw new InvalidOperationException("Image must be a PNG under assets/images.");
                var file = WorldPackage.SafePath(root, image, true);
                using var stream = File.OpenRead(file);
                var header = new byte[24];
                stream.ReadExactly(header);
                var width = checked((int)BinaryPrimitives.ReadUInt32BigEndian(header[16..20]));
                var height = checked((int)BinaryPrimitives.ReadUInt32BigEndian(header[20..24]));
                if (width <= 0 || height <= 0) throw new InvalidOperationException("Invalid dimensions.");
                if (squareFrames is int count && (long)width != (long)height * count)
                    throw new InvalidOperationException($"Actor sprite requires {count} square frame(s) in one row.");
                PngValidator.Validate(file, width, height);
            }
            catch (Exception ex) when (ex is IOException or InvalidOperationException or OverflowException)
            {
                var context = transition is null ? "" : $", transition '{transition.From}' to '{transition.To}'";
                throw new InvalidOperationException($"Object '{objectId}'{context}, image '{image}': {ex.Message}", ex);
            }
    }
}
