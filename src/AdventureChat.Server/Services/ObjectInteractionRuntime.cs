using AdventureChat.Server.Models;

namespace AdventureChat.Server.Services;

// The owning session manager serializes all calls with its session/movement lock.
internal sealed class ObjectInteractionRuntime(IRoomService rooms, TimeProvider clock)
{
    internal sealed record Outcome(long Revision, IReadOnlyList<string> AffectedRoomIds,
        string? Error = null, string? ErrorCode = null, ObjectNpcReaction? NpcReaction = null);

    private sealed record Assignment(string Room, string Object, ObjectInteraction Interaction, string State);
    private sealed record ActiveTransition(ObjectTransition Definition, long StartedAtMs, string? ActorId)
    {
        public long EndsAtMs => StartedAtMs + Definition.DurationMs;
    }

    private readonly Dictionary<(string Room, string Object), string> _states = new();
    private readonly Dictionary<(string Room, string Object), ActiveTransition> _transitions = new();
    private readonly Dictionary<string, long> _revisions = new(StringComparer.OrdinalIgnoreCase);
    private long _revision;
    internal HashSet<string> Discoveries { get; } = new(StringComparer.Ordinal);

    public long Revision(string roomId) => _revisions.GetValueOrDefault(roomId);
    public void SetRevision(string roomId, long revision) => _revisions[roomId] = revision;
    public void AdvanceRevision(string roomId) => SetRevision(roomId, ++_revision);

    public string State(string roomId, RoomObject obj) => _states.GetValueOrDefault((roomId, obj.Id), obj.Interaction!.InitialState);

    public ObjectAction? FindAction(string roomId, RoomObject obj, string actionId)
    {
        var current = State(roomId, obj);
        return obj.Interaction!.Actions.Find(action => action.Id == actionId && action.From == current);
    }

    public IReadOnlyList<InventoryItem> Inventory() => ActiveItems().OrderBy(item => item.Id, StringComparer.Ordinal).ToList();

    public bool CanUseItem(ObjectAction action, string? requested) =>
        string.Equals(action.UseItem, requested, StringComparison.Ordinal) &&
        (requested is null || ActiveItems().Any(item => item.Id == requested));

    public string? FirstMissingRequirement(ObjectAction action)
    {
        if (action.Requirements is null) return null;
        return action.Requirements.Find(group => !group.AnyOf.Exists(Matches))?.Hint;

        bool Matches(ActionAlternative option)
        {
            if (option.Discovery is { } id) return Discoveries.Contains(id);
            if (option.Item is { } item) return ActiveItems().Any(active => active.Id == item);
            if (option.Room is null || rooms.GetRoom(option.Room) is not { } room) return false;
            var obj = room.Objects?.FirstOrDefault(candidate => candidate.Id == option.Object);
            return obj?.Interaction is not null && State(room.Id, obj) == option.State;
        }
    }

    private IEnumerable<InventoryItem> ActiveItems()
    {
        foreach (var room in rooms.GetAllRooms())
        foreach (var obj in room.Objects ?? [])
        {
            if (obj.Interaction is not { } interaction) continue;
            var current = State(room.Id, obj);
            if (interaction.States.Find(state => state.Id == current)?.InventoryItem is { } item)
                yield return item;
        }
    }

    public static IReadOnlyList<Point2D> UsePoints(RoomObject obj) =>
        obj.UsePoints ?? (obj.Interaction?.UsePoint is { } old ? [new Point2D(old.X, old.Y)] : []);
    public static Point2D AnimationPoint(RoomObject obj, ObjectActorAnimation animation) => UsePoints(obj)[animation.Point];
    public static bool AtAnimationPoint(Point2D actor, Point2D point) => actor.DistanceTo(point) <= 1;

    internal SavedObject[] SaveObjects() => _states.Select(pair =>
        new SavedObject(pair.Key.Room, pair.Key.Object, pair.Value)).ToArray();

    internal bool RestoreObjects(IEnumerable<SavedObject> saved)
    {
        foreach (var state in saved)
        {
            var room = rooms.GetRoom(state.Room);
            var obj = room?.Objects?.FirstOrDefault(candidate => candidate.Id == state.Object);
            if (obj?.Interaction is not { } interaction || !interaction.States.Any(s => s.Id == state.State) ||
                !_states.TryAdd((room!.Id, obj.Id), state.State)) return false;
        }
        return true;
    }

    public void RestorePreview(IReadOnlyList<PreviewObjectStates> restored)
    {
        foreach (var group in restored)
        {
            var room = rooms.GetRoom(group.RoomId) ?? throw new ArgumentException("Unknown preview room.");
            foreach (var state in group.States)
            {
                var interaction = room.Objects?.SingleOrDefault(o => o.Id == state.ObjectId)?.Interaction;
                if (interaction?.States.Any(s => s.Id == state.StateId) != true)
                    throw new ArgumentException("Unknown preview object or state.");
                if (!_states.TryAdd((room.Id, state.ObjectId), state.StateId))
                    throw new ArgumentException("Duplicate preview object state.");
                if (state.Transition is not { } transition) continue;
                var definition = Transition(interaction, transition.From, state.StateId);
                var now = Now();
                if (definition is null || transition.StartedAtMs > now || transition.StartedAtMs < 0 ||
                    transition.ActorId is not null && (transition.ActorId != PreviewRoomService.PlayerId || definition.Frames is null))
                    throw new ArgumentException("Invalid preview transition.");
                if (transition.StartedAtMs + definition.DurationMs > now)
                    _transitions.Add((room.Id, state.ObjectId), new(definition, transition.StartedAtMs, transition.ActorId));
            }
        }
    }

    public IReadOnlyList<ObjectStateDto> States(RoomDefinition room)
    {
        var now = Now();
        return (room.Objects ?? []).Where(o => o.Interaction is not null).Select(o =>
        {
            var key = (room.Id, o.Id);
            var state = _states.GetValueOrDefault(key, o.Interaction!.InitialState);
            var moving = Active(key, now);
            return new ObjectStateDto(o.Id, state, moving is null ? null :
                new(moving.Definition.From, moving.StartedAtMs, moving.Definition.DurationMs,
                    (int)Math.Max(0, now - moving.StartedAtMs), moving.ActorId));
        }).ToList();
    }

    public void Reset()
    {
        Discoveries.Clear();
        _states.Clear();
        _transitions.Clear();
        var revision = ++_revision;
        foreach (var room in rooms.GetAllRooms()) _revisions[room.Id] = revision;
    }

    public Outcome Execute(PlayerSession session, ObjectActionRequestDto request,
        Func<ObjectNavigation, IReadOnlyList<string>, string?>? validate = null)
    {
        Outcome Reject(string message, string? code = null) => new(0, [], message, code);
        if (!string.Equals(request.RoomId, session.RoomId, StringComparison.OrdinalIgnoreCase))
            return Reject("Der Raum hat sich geändert. Bitte erneut versuchen.");
        var room = rooms.GetRoom(session.RoomId);
        var obj = room?.Objects?.FirstOrDefault(o => o.Id == request.ObjectId);
        if (room is null || obj?.Interaction is not { } interaction) return Reject("Objekt nicht verfügbar.");
        if (request.ExpectedRevision != Revision(room.Id)) return Reject("Der Objektzustand hat sich geändert. Bitte erneut versuchen.");
        var action = FindAction(room.Id, obj, request.ActionId);
        if (action?.GiveToNpc is { } recipient)
        {
            var npc = room.Npcs?.FirstOrDefault(candidate => candidate.Id == recipient);
            if (npc is null) return Reject("Diese Figur ist nicht im Raum.");
            if (session.State == "walk" || session.Position.DistanceTo(npc.TalkPoint) > NpcValidation.TalkPointTolerance)
                return Reject("Zu weit entfernt. Bitte zum Gesprächspunkt gehen.", "too_far");
            var geometry = new ObjectNavigation(rooms, States).Geometry(room);
            if (!geometry.HasLineOfSight(npc.TalkPoint, npc.Position, clearance: 0) ||
                !geometry.HasLineOfSight(session.Position, npc.Position, clearance: 0))
                return Reject("Der Weg zur Figur ist versperrt.");
        }
        else if (action?.ActorAnimation is { } animation)
        {
            var point = AnimationPoint(obj, animation);
            if (!new ObjectNavigation(rooms, States).Geometry(room).IsWalkable(point))
                return Reject("Der Bedienpunkt ist derzeit gesperrt.");
            if (!AtAnimationPoint(session.Position, point)) return Reject("Zu weit entfernt. Bitte zum Bedienpunkt gehen.", "too_far");
        }
        else if (!UsePoints(obj).Any(point => session.Position.DistanceTo(point) <= interaction.UseRadius))
            return Reject("Zu weit entfernt. Bitte näher herangehen.", "too_far");
        if (action is null) return Reject("Diese Aktion ist derzeit nicht möglich.");
        if (!CanUseItem(action, request.UseItem)) return Reject("Dieser Gegenstand ist für die Aktion nicht verfügbar.");
        if (FirstMissingRequirement(action) is { } hint) return Reject(hint);
        var assignments = new List<Assignment> { new(room.Id, obj.Id, interaction, action.To) };
        foreach (var effect in action.Effects ?? [])
        {
            var targetRoom = rooms.GetRoom(effect.Room);
            var target = targetRoom?.Objects?.FirstOrDefault(o => o.Id == effect.Object)?.Interaction;
            if (targetRoom is null || target is null || !target.States.Any(s => s.Id == effect.State))
                return Reject("Das Aktionsziel ist nicht mehr verfügbar.");
            assignments.Add(new(targetRoom.Id, effect.Object, target, effect.State));
        }
        var now = Now();
        foreach (var assignment in assignments)
        {
            var key = (assignment.Room, assignment.Object);
            if (_states.GetValueOrDefault(key, assignment.Interaction.InitialState) != assignment.State &&
                Active(key, now) is { Definition.Frames: null })
                return Reject("Das Objekt bewegt sich noch. Bitte warte, bis die Bewegung beendet ist.");
        }
        var affectedIds = assignments.Select(a => a.Room).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        var proposedStates = assignments.ToDictionary(a => (a.Room, a.Object), a => a.State);
        var proposed = new ObjectNavigation(rooms, r => States(r)
            .Select(s => new ObjectStateDto(s.ObjectId, proposedStates.GetValueOrDefault((r.Id, s.ObjectId), s.StateId))).ToList());
        if (validate?.Invoke(proposed, affectedIds) is { } error) return Reject(error);
        var startedAt = Now();
        var inventoryChanged = false;
        foreach (var assignment in assignments)
        {
            var key = (assignment.Room, assignment.Object);
            var previous = _states.GetValueOrDefault(key, assignment.Interaction.InitialState);
            if (previous == assignment.State) continue;
            inventoryChanged |= assignment.Interaction.States.Any(state => state.InventoryItem is not null &&
                (state.Id == previous || state.Id == assignment.State));
            _states[key] = assignment.State;
            if (Transition(assignment.Interaction, previous, assignment.State) is { } definition)
            {
                var actorId = definition.Frames is not null && key == (room.Id, obj.Id) ? session.SessionId : null;
                _transitions[key] = new(definition, startedAt, actorId);
            }
            else _transitions.Remove(key);
        }
        if (action.GrantDiscovery is { } discovery) Discoveries.Add(discovery);
        if (inventoryChanged) affectedIds = rooms.GetAllRooms().Select(affected => affected.Id).ToList();
        var revision = ++_revision;
        foreach (var roomId in affectedIds) SetRevision(roomId, revision);
        return new Outcome(revision, affectedIds, NpcReaction: action.NpcReaction);
    }

    private long Now() => clock.GetUtcNow().ToUnixTimeMilliseconds();

    private ActiveTransition? Active((string Room, string Object) key, long now)
    {
        if (!_transitions.TryGetValue(key, out var transition)) return null;
        if (transition.EndsAtMs > now) return transition;
        _transitions.Remove(key);
        return null;
    }

    private static ObjectTransition? Transition(ObjectInteraction interaction, string from, string to) =>
        interaction.Transitions?.Find(transition => transition.From == from && transition.To == to);
}
