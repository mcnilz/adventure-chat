using AdventureChat.Server.Models;

namespace AdventureChat.Server.Services;

internal static class ActionRequirementValidation
{
    public static void ValidateRoom(RoomYamlDto room, bool supported, List<string> errors)
    {
        foreach (var obj in room.Objects ?? [])
        foreach (var action in obj.Interaction?.Actions ?? [])
        {
            if (action.Requirements is null && action.GrantDiscovery is null) continue;
            var subject = $"Object '{obj.Id}', action '{action.Id}'";
            if (!supported)
            {
                errors.Add($"{subject}: requirements and grantDiscovery require format 1.20.0.");
                continue;
            }
            if (action.GrantDiscovery is { } grant && !ValidId(grant))
                errors.Add($"{subject}: grantDiscovery must be a valid discovery ID.");
            if (action.Requirements is not { } groups) continue;
            if (groups.Count is < 1 or > 8)
            {
                errors.Add($"{subject}: requirements must contain 1–8 groups.");
                continue;
            }
            for (var index = 0; index < groups.Count; index++)
            {
                var location = $"{subject}, requirements[{index}]";
                var group = groups[index];
                if (group is null || string.IsNullOrWhiteSpace(group.Hint) || group.Hint.EnumerateRunes().Count() > 200)
                    errors.Add($"{location}: hint requires 1–200 characters.");
                if (group?.AnyOf is not { Count: >= 1 and <= 8 } alternatives)
                    errors.Add($"{location}: anyOf requires 1–8 alternatives.");
                else if (alternatives.Any(option => !ValidAlternative(option)))
                    errors.Add($"{location}: each alternative requires exactly room/object/state, item or discovery with valid IDs.");
            }
        }
    }

    private static bool ValidId(string? id) => id is { Length: >= 1 and <= 64 } &&
        id.All(c => char.IsAsciiLetterOrDigit(c) || c is '_' or '-');

    private static bool ValidAlternative(ActionAlternative? option) => option switch
    {
        { Item: null, Discovery: null } => ValidId(option.Room) && ValidId(option.Object) && ValidId(option.State),
        { Room: null, Object: null, State: null, Discovery: null } => ValidId(option.Item),
        { Room: null, Object: null, State: null, Item: null } => ValidId(option.Discovery),
        _ => false
    };

    public static void ValidateReferences(IReadOnlyList<RoomYamlDto> rooms, HashSet<string> itemIds, List<string> errors)
    {
        var discoveries = new HashSet<string>(StringComparer.Ordinal);
        var states = new HashSet<(string Room, string Object, string State)>();
        foreach (var room in rooms)
        {
            foreach (var detail in room.Details ?? [])
                if (detail.Discovery is { } discovery) discoveries.Add(discovery.Id);
            foreach (var obj in room.Objects ?? [])
            {
                if (obj.Interaction is not { } interaction) continue;
                foreach (var state in interaction.States) states.Add((room.Id, obj.Id, state.Id));
                foreach (var action in interaction.Actions)
                    if (action.GrantDiscovery is { } grant) discoveries.Add(grant);
            }
        }

        foreach (var room in rooms)
        foreach (var obj in room.Objects ?? [])
        foreach (var action in obj.Interaction?.Actions ?? [])
        foreach (var group in action.Requirements ?? [])
        foreach (var option in group.AnyOf)
        {
            var unknown = option switch
            {
                { Item: { } item } => itemIds.Contains(item) ? null : $"item '{item}'",
                { Discovery: { } id } => discoveries.Contains(id) ? null : $"discovery '{id}'",
                _ => states.Contains((option.Room!, option.Object!, option.State!)) ? null :
                    $"object state '{option.Room}/{option.Object}/{option.State}'"
            };
            if (unknown is not null)
                errors.Add($"Room '{room.Id}', object '{obj.Id}', action '{action.Id}': requirements reference unknown {unknown}.");
        }
    }
}
