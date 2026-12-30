using System.Text;
using AdventureChat.Server.Models;

namespace AdventureChat.Server.Services;

internal static class RoomDetailValidation
{
    public static void Validate(RoomYamlDto room, bool supported, bool supportsDiscoveries, List<string> errors)
    {
        if (room.Details is not { } details) return;
        if (!supported)
        {
            errors.Add("details requires world format 1.17.0.");
            return;
        }
        if (details.Count > 64) errors.Add("details allows at most 64 entries.");
        var discoveries = new HashSet<string>(StringComparer.Ordinal);
        for (var index = 0; index < details.Count; index++)
        {
            var detail = details[index];
            var subject = $"details[{index}]";
            if (detail is null)
            {
                errors.Add($"{subject} must be an object.");
                continue;
            }
            if (detail.X < 0 || detail.Y < 0 || detail.Width < 1 || detail.Height < 1 ||
                (long)detail.X + detail.Width > room.Size.Width || (long)detail.Y + detail.Height > room.Size.Height)
                errors.Add($"{subject} must have positive dimensions and fit inside the room.");
            if (!HasText(detail.Name, 100) || !HasText(detail.Description, 200))
                errors.Add($"{subject} requires a name (1–100 characters) and description (1–200 characters).");
            if (detail.Discovery is { } discovery)
            {
                if (!supportsDiscoveries)
                    errors.Add($"{subject}.discovery requires world format 1.19.0.");
                if (discovery.Id is not { Length: >= 1 and <= 64 } ||
                    discovery.Id.Any(c => !char.IsAsciiLetterOrDigit(c) && c is not ('_' or '-')))
                    errors.Add($"{subject}.discovery.id must contain 1–64 ASCII letters, digits, underscores or hyphens.");
                else if (!discoveries.Add(discovery.Id))
                    errors.Add($"{subject}.discovery.id '{discovery.Id}' is already used in this room.");
                if (!HasText(discovery.KnownDescription, 200) || discovery.KnownDescription.Trim() == detail.Description?.Trim())
                    errors.Add($"{subject}.discovery.knownDescription requires 1–200 characters and must differ from description.");
            }
            if (detail.Replies is null) continue;
            foreach (var (verb, reply) in detail.Replies)
            {
                if (verb is not ("take" or "open" or "close" or "push" or "pull" or "use"))
                    errors.Add($"{subject} has an unknown reply verb '{verb}'.");
                if (!HasText(reply, 200)) errors.Add($"{subject} reply '{verb}' requires 1–200 characters.");
            }
        }
    }

    private static bool HasText(string? value, int maxLength) =>
        !string.IsNullOrWhiteSpace(value) && value.EnumerateRunes().Count() <= maxLength;
}
