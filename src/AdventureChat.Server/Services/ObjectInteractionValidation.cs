using AdventureChat.Server.Models;

namespace AdventureChat.Server.Services;

internal static class ObjectInteractionValidation
{
    public static void ValidateReachability(RoomDefinition room, IPathfindingService pathfinder, List<string> errors)
    {
        foreach (var obj in room.Objects ?? [])
        {
            var points = obj.UsePoints ?? (obj.Interaction?.UsePoint is { } old ? [new Point2D(old.X, old.Y)] : []);
            foreach (var point in points)
                if (room.Geometry.IsWalkable(point) && !room.Spawns.Any(spawn => pathfinder.CalculatePath(room.Geometry, spawn.Position, point).Success))
                    errors.Add($"Object '{obj.Id}': use point is unreachable from every spawn.");
        }
    }

    public static void ValidateRoom(RoomYamlDto room, bool supported, bool supportsUsePoints, bool supportsTransitions,
        bool supportsFrames, bool supportsInventory, List<string> errors)
    {
        var geometry = new RoomGeometry(
            new Polygon(room.Walkable[0].Points.Select(p => new Point2D(p.X, p.Y)).ToList()),
            (room.Obstacles ?? []).Select(o => new Polygon(o.Points.Select(p => new Point2D(p.X, p.Y)).ToList())).ToList());
        var giveTargets = new Dictionary<(string Npc, string Item), string>();
        var giveActions = new HashSet<(string Npc, string Item, string From)>();
        var movingNpcs = (room.Objects ?? []).SelectMany(obj => obj?.Interaction?.Actions ?? [])
            .Select(action => action?.NpcReaction?.Npc).OfType<string>().ToHashSet(StringComparer.Ordinal);
        foreach (var obj in room.Objects ?? [])
        {
            if (obj is null) continue;
            if (obj.UsePoints is { } declared)
            {
                if (!supportsUsePoints) errors.Add($"Object '{obj.Id}': usePoints requires format 1.7.0.");
                if (declared.Count is < 1 or > 8 || declared.Any(p => p is null) || declared.Select(p => (p.X, p.Y)).Distinct().Count() != declared.Count)
                { errors.Add($"Object '{obj.Id}': usePoints requires 1–8 distinct points."); continue; }
            }
            var points = obj.UsePoints ?? (obj.Interaction?.UsePoint is { } old ? [old] : []);
            foreach (var candidate in points.Where(p => p is not null))
            {
                var point = new Point2D(candidate.X, candidate.Y);
                if (!point.IsFinite() || !geometry.IsWalkable(point))
                    errors.Add($"Object '{obj.Id}': use points must be walkable.");
            }
            if (obj.Interaction is not { } interaction) continue;
            if (!supported) errors.Add($"Object '{obj.Id}': interaction requires format 1.6.0.");
            if (interaction.States is null || interaction.Actions is null || points.Count == 0)
            { errors.Add($"Object '{obj.Id}': interaction is incomplete."); continue; }

            var states = new HashSet<string>(StringComparer.Ordinal);
            foreach (var state in interaction.States)
            {
                if (state is null || string.IsNullOrWhiteSpace(state.Id) || !states.Add(state.Id))
                { errors.Add($"Object '{obj.Id}': state IDs must be unique and nonempty."); continue; }
                if (!supportsInventory && state.InventoryItem is not null)
                    errors.Add($"Object '{obj.Id}', state '{state.Id}': inventoryItem requires format 1.17.0.");
                if (!supportsInventory && state.TargetName is not null)
                    errors.Add($"Object '{obj.Id}', state '{state.Id}': targetName requires format 1.17.0.");
                if (state.Position is null || state.Size is null || state.Size.Width < 1 || state.Size.Height < 1 ||
                    !double.IsFinite(state.Position.X) || !double.IsFinite(state.Position.Y) ||
                    state.Position.X != Math.Truncate(state.Position.X) || state.Position.Y != Math.Truncate(state.Position.Y) ||
                    state.Position.X < 0 || state.Position.Y < 0 || state.Position.X + state.Size.Width > room.Size.Width ||
                    state.Position.Y + state.Size.Height > room.Size.Height || !double.IsFinite(state.DepthY) ||
                    state.DepthY != Math.Truncate(state.DepthY) || state.DepthY < 0 || state.DepthY > room.Size.Height)
                    errors.Add($"Object '{obj.Id}', state '{state.Id}': display must fit the room.");
            }
            if (!states.Contains(interaction.InitialState)) errors.Add($"Object '{obj.Id}': initial state does not exist.");
            var actions = new HashSet<(string, string)>();
            var itemTargets = new HashSet<(string, string)>();
            foreach (var action in interaction.Actions)
            {
                if (action is null || string.IsNullOrWhiteSpace(action.Id) || !actions.Add((action.Id, action.From)))
                { errors.Add($"Object '{obj.Id}': action and source state must be unique."); continue; }
                if (!states.Contains(action.From) || !states.Contains(action.To))
                    errors.Add($"Object '{obj.Id}', action '{action.Id}': unknown source or target state.");
                if (!supportsInventory && action.UseItem is not null)
                    errors.Add($"Object '{obj.Id}', action '{action.Id}': useItem requires format 1.17.0.");
                if (action.GiveToNpc is { } recipient)
                {
                    if (!supportsInventory)
                        errors.Add($"Object '{obj.Id}', action '{action.Id}': giveToNpc requires format 1.17.0.");
                    if (action.UseItem is not { } gift || action.ActorAnimation is not null)
                    {
                        errors.Add($"Object '{obj.Id}', action '{action.Id}': giveToNpc requires useItem and forbids actorAnimation.");
                        continue;
                    }
                    var npc = room.Npcs?.Find(candidate => candidate?.Id == recipient);
                    if (npc is null || npc.Waypoints is not null || npc.Tour is not null || movingNpcs.Contains(recipient))
                        errors.Add($"Object '{obj.Id}', action '{action.Id}': giveToNpc requires a stationary NPC in the same room.");
                    if (giveTargets.GetValueOrDefault((recipient, gift), obj.Id) != obj.Id ||
                        !giveActions.Add((recipient, gift, action.From)))
                        errors.Add($"Object '{obj.Id}', action '{action.Id}': ambiguous gift '{gift}' for NPC '{recipient}'.");
                    giveTargets.TryAdd((recipient, gift), obj.Id);
                }
                else if (action.UseItem is { } item && !itemTargets.Add((action.From, item)))
                    errors.Add($"Object '{obj.Id}', state '{action.From}': ambiguous action for inventory item '{item}'.");
            }
            if (!double.IsFinite(interaction.UseRadius) || interaction.UseRadius <= 0 || interaction.UseRadius > 200)
                errors.Add($"Object '{obj.Id}': use radius must be within 0–200.");
            ValidateTransitions(obj.Id, interaction, supportsTransitions, supportsFrames, errors);
        }
    }

    private static void ValidateTransitions(string objectId, ObjectInteraction interaction, bool supported,
        bool supportsFrames, List<string> errors)
    {
        if (interaction.Transitions is not { } transitions)
        {
            if (supported && interaction.Actions.Count == 0) errors.Add($"Object '{objectId}': an object without actions requires transitions.");
            return;
        }
        if (!supported) errors.Add($"Object '{objectId}': transitions require format 1.9.0.");
        if (transitions.Count is < 1 or > 64) errors.Add($"Object '{objectId}': declare 1–64 transitions.");
        var pairs = new HashSet<(string, string)>();
        foreach (var transition in transitions)
        {
            if (transition is null || !pairs.Add((transition.From, transition.To)))
            {
                errors.Add($"Object '{objectId}': each transition direction must be unique.");
                continue;
            }
            var from = interaction.States.Find(s => s?.Id == transition.From);
            var to = interaction.States.Find(s => s?.Id == transition.To);
            if (from?.Position is null || to?.Position is null || from.Id == to.Id)
                errors.Add($"Object '{objectId}': transition requires two distinct existing states.");
            else if (transition.Frames is not null)
            {
                if (from.Size?.Width != to.Size?.Width || from.Size?.Height != to.Size?.Height)
                    errors.Add($"Object '{objectId}': frame transitions require the same size for both states.");
            }
            else if (from.Image != to.Image || from.Size?.Width != to.Size?.Width || from.Size?.Height != to.Size?.Height ||
                (from.Position.X == to.Position.X && from.Position.Y == to.Position.Y))
                errors.Add($"Object '{objectId}': transition states require different positions and the same image and size.");
            if (transition.DurationMs is < 100 or > 5000)
                errors.Add($"Object '{objectId}': transition duration must be 100–5000 ms.");
            if (transition.Frames is not null || transition.Sprites is not null)
                ValidateFrames(objectId, transition, supportsFrames, errors);
        }
    }

    private static void ValidateFrames(string objectId, ObjectTransition transition, bool supported, List<string> errors)
    {
        var subject = $"Object '{objectId}', transition '{transition.From}' to '{transition.To}'";
        if (!supported)
            errors.Add($"{subject}: frames and sprites require format 1.24.0.");
        if (transition.Frames is not { Count: >= 2 and <= 16 } frames)
        {
            errors.Add($"{subject}: a frame transition needs 2–16 frames.");
            return;
        }
        if (frames.Any(frame => frame is null || string.IsNullOrWhiteSpace(frame.Image) || frame.DurationMs is < 50 or > 5000))
            errors.Add($"{subject}: each frame requires a PNG image and durationMs of 50–5000.");
        else if (frames.Sum(frame => frame.DurationMs) != transition.DurationMs)
            errors.Add($"{subject}: frame durations must add up to durationMs.");
        if (transition.Sprites is { Count: > 32 })
            errors.Add($"{subject}: at most 32 character sprites are permitted.");
    }

    public static void ValidateWorld(IReadOnlyList<RoomYamlDto> rooms, List<string> errors)
    {
        var itemIds = new HashSet<string>(StringComparer.Ordinal);
        foreach (var room in rooms)
        foreach (var obj in room.Objects ?? [])
        foreach (var state in obj.Interaction?.States ?? [])
        {
            if (state.InventoryItem is { } item && !itemIds.Add(item.Id))
                errors.Add($"Room '{room.Id}', object '{obj.Id}', state '{state.Id}': duplicate inventory item '{item.Id}'.");
        }

        ActionRequirementValidation.ValidateReferences(rooms, itemIds, errors);
        foreach (var room in rooms)
        foreach (var obj in room.Objects ?? [])
        foreach (var action in obj.Interaction?.Actions ?? [])
        {
            if (action.UseItem is { } item && !itemIds.Contains(item))
                errors.Add($"Room '{room.Id}', object '{obj.Id}', action '{action.Id}': unknown inventory item '{item}'.");
            var assigned = new HashSet<(string, string)> { (room.Id, obj.Id) };
            foreach (var effect in action.Effects ?? [])
            {
                if (effect is null || !assigned.Add((effect.Room, effect.Object)))
                { errors.Add($"Object '{obj.Id}', action '{action.Id}': duplicate target."); continue; }
                var target = rooms.FirstOrDefault(r => r.Id == effect.Room)?.Objects?.FirstOrDefault(o => o.Id == effect.Object);
                if (target?.Interaction?.States?.Any(s => s.Id == effect.State) != true)
                    errors.Add($"Object '{obj.Id}', action '{action.Id}': unknown target or state.");
            }
        }
    }
}
