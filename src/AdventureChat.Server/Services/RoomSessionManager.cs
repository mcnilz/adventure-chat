using System.Collections.Concurrent;
using System.Text.RegularExpressions;
using AdventureChat.Server.Models;

namespace AdventureChat.Server.Services;

public partial class RoomSessionManager : IRoomSessionManager
{
    private readonly IRoomService _roomService;
    private readonly IPathfindingService _pathfinder;
    private readonly TimeProvider _clock;
    private readonly ConcurrentDictionary<string, PlayerSession> _sessionsByConnection = new();
    private readonly ConcurrentDictionary<string, List<ChatMessageDto>> _roomChatHistory = new();
    private readonly ConcurrentDictionary<string, Queue<DateTime>> _messageTimestampsByConnection = new();
    private readonly object _lock = new();
    private readonly ObjectInteractionRuntime _interactions;
    private readonly ObjectNavigation _navigation;
    private readonly HashSet<string> _discoveries = new(StringComparer.Ordinal);
    private readonly string? _soloStartRoom;

    private const int MaxChatHistoryPerRoom = 50;
    private const int MaxMessageLength = 200;
    private const int RateLimitMaxMessages = 5;
    private static readonly TimeSpan RateLimitWindow = TimeSpan.FromSeconds(3);

    public RoomSessionManager(IRoomService roomService, IPathfindingService pathfinder, TimeProvider? clock = null,
        string? soloStartRoom = null)
    {
        _soloStartRoom = soloStartRoom;
        _roomService = roomService;
        _pathfinder = pathfinder;
        _clock = clock ?? TimeProvider.System;
        _interactions = new ObjectInteractionRuntime(roomService, _clock);
        _navigation = new ObjectNavigation(roomService, _interactions.States);
    }

    public JoinResult JoinRoom(string connectionId, string roomId, string? displayName, Point2D? initialPosition = null, string? characterId = null)
    {
        var room = _roomService.GetRoom(roomId);
        if (room is null)
        {
            return new JoinResult(false, $"Room '{roomId}' not found.", null, null);
        }

        var sanitizedName = SanitizeDisplayName(displayName, connectionId);
        roomId = room.Id;
        var spawn = initialPosition ?? room.SpawnPoint;

        // Ensure valid spawn within room geometry
        if (!room.Geometry.IsWalkable(spawn))
        {
            spawn = room.SpawnPoint;
        }

        var sessionId = Guid.NewGuid().ToString("N");
        var session = new PlayerSession
        {
            ConnectionId = connectionId,
            SessionId = sessionId,
            RoomId = roomId,
            DisplayName = sanitizedName,
            CharacterId = characterId,
            Position = spawn,
            Direction = "down",
            State = "idle",
            LastActivity = DateTime.UtcNow
        };

        lock (_lock)
        {
            if (_sessionsByConnection.ContainsKey(connectionId))
                return new JoinResult(false, "Connection has already joined a room.", null, null);
            if (!_navigation.Geometry(room).IsWalkable(spawn))
                return new JoinResult(false, "Der vorgesehene Startpunkt ist derzeit gesperrt.", null, null);
            _sessionsByConnection[connectionId] = session;

            foreach (var player in _sessionsByConnection.Values.Where(s => s.RoomId == roomId))
                AdvanceMovement(player);

            var players = _sessionsByConnection.Values
                .Where(s => s.RoomId == roomId)
                .Select(s => s.ToDto())
                .ToList();

            var recentMessages = _roomChatHistory.TryGetValue(roomId, out var list)
                ? list.ToList()
                : new List<ChatMessageDto>();

            return new JoinResult(true, null, session, GetSnapshot(connectionId, includeHistory: true));
        }
    }

    public ChangeRoomResult ChangeRoom(string connectionId, string exitId)
    {
        lock (_lock)
        {
            ProcessActorActivities();
            if (!_sessionsByConnection.TryGetValue(connectionId, out var session))
                return new(false, "Player session not found.", null, null, null);
            if (TourControlsPlayer(connectionId))
                return new(false, "Beende zuerst die Führung.", session.RoomId, session, null);
            var oldRoomId = session.RoomId;
            var error = TraverseExit(session, exitId);
            if (error is not null) return new(false, error, oldRoomId, session, null);
            CancelNpcApproach(connectionId);
            return new(true, null, oldRoomId, session, GetSnapshot(connectionId));
        }
    }

    private string? TraverseExit(PlayerSession session, string exitId)
    {
        var room = _roomService.GetRoom(session.RoomId);
        var exit = room?.Exits.FirstOrDefault(e => string.Equals(e.Id, exitId, StringComparison.OrdinalIgnoreCase));
        if (room is null || exit is null) return "Exit not found.";
        if (!_navigation.ExitUsable(room, exit)) return "Der Ausgang oder sein Ziel ist derzeit gesperrt.";

        AdvanceMovement(session);
        // Five pixels allow for small network and frame timing differences.
        if (session.Position.DistanceTo(exit.Position) > exit.Radius + 5) return "Exit is too far away.";
        var target = _roomService.GetRoom(exit.TargetRoomId)!;
        var spawn = target.Spawns.First(s => string.Equals(s.Id, exit.TargetSpawnId, StringComparison.OrdinalIgnoreCase));
        PlaceInRoom(session, target.Id, spawn.Position);
        return null;
    }

    private static void PlaceInRoom(PlayerSession session, string roomId, Point2D spawn)
    {
        session.RoomId = roomId;
        session.Position = spawn;
        session.Direction = "down";
        session.State = "idle";
        session.ObjectAnimation = null;
        session.AnimationApproach = null;
        session.MovementRevision++;
        session.NavigationStopped = false;
        session.Target = null;
        session.Waypoints.Clear();
        session.LastActivity = DateTime.UtcNow;
    }

    public PlayerSession? Leave(string connectionId)
    {
        lock (_lock)
        {
            ProcessActorActivities();
            _messageTimestampsByConnection.TryRemove(connectionId, out _);
            CancelNpcApproach(connectionId);
            ReleaseTour(connectionId);
            _tourTransfers.Remove(connectionId);
            if (_sessionsByConnection.TryRemove(connectionId, out var session))
            {
                return session;
            }
            return null;
        }
    }

    public RoomSnapshotDto? GetSnapshot(string connectionId, bool includeHistory = false)
    {
        lock (_lock)
        {
            ProcessActorActivities();
            if (!_sessionsByConnection.TryGetValue(connectionId, out var session)) return null;
            var room = _roomService.GetRoom(session.RoomId);
            if (room is null) return null;
            var players = _sessionsByConnection.Values.Where(s => s.RoomId == session.RoomId).ToList();
            foreach (var player in players) AdvanceMovement(player);
            var history = includeHistory && _roomChatHistory.TryGetValue(session.RoomId, out var messages)
                ? messages.ToList() : new List<ChatMessageDto>();
            var now = _clock.GetUtcNow();
            return new RoomSnapshotDto(session.RoomId, session.SessionId, players.Select(p => p.ToDto(now)).ToList(), history, SnapshotRoom(room), _interactions.Revision(room.Id), _interactions.States(room))
            {
                Inventory = _interactions.Inventory()
            };
        }
    }

    public SaveRoomResult SaveRoomAndReset(Func<SaveRoomResult> save)
    {
        lock (_lock)
        {
            ProcessActorActivities();
            var result = save();
            if (!result.Success) return result;
            foreach (var tour in _npcTours.Values.ToArray())
                StopTour(tour, "Die Führung wurde beendet, weil sich die Welt geändert hat.");
            foreach (var guide in _returningGuides.Values.ToArray())
                FinishGuideReturn(guide);
            _interactions.Reset();
            _discoveries.Clear();
            _npcPatrols.Clear();
            _npcApproaches.Clear();
            _npcBroadcasts.Clear();
            _actorActivityUpdates.Clear();
            foreach (var player in _sessionsByConnection.Values)
            {
                EndObjectAnimation(player);
                player.AnimationApproach = null;
            }
            return result;
        }
    }

    public string? ExamineDetail(string connectionId, string roomId, string discoveryId)
    {
        lock (_lock)
        {
            if (!_sessionsByConnection.TryGetValue(connectionId, out var player) ||
                player.RoomId != roomId || TourControlsPlayer(connectionId)) return null;

            var detail = _roomService.GetRoom(player.RoomId)?.Details?
                .FirstOrDefault(candidate => candidate.Discovery?.Id == discoveryId);
            if (detail?.Discovery is not { } discovery) return null;

            return _discoveries.Add(discovery.Id) ? detail.Description : discovery.KnownDescription;
        }
    }

    public ObjectActionResult RequestObjectAction(string connectionId, ObjectActionRequestDto request)
    {
        lock (_lock)
        {
            ProcessActorActivities();
            if (!_sessionsByConnection.TryGetValue(connectionId, out var session)) return new(false, "Sitzung nicht gefunden.", []);
            if (TourControlsPlayer(connectionId)) return new(false, "Beende zuerst die Führung.", []);
            CancelNpcApproach(connectionId);
            return StartObjectAction(session, request);
        }
    }

    public PlayerSession? GetPlayer(string connectionId)
    {
        _sessionsByConnection.TryGetValue(connectionId, out var session);
        return session;
    }

    public IReadOnlyList<PlayerSession> GetPlayersInRoom(string roomId)
    {
        return _sessionsByConnection.Values
            .Where(s => s.RoomId == roomId)
            .ToList();
    }

    public MoveResult RequestMove(string connectionId, Point2D target, Point2D? currentPosition = null)
    {
        lock (_lock)
        {
            ProcessActorActivities();
            if (!_sessionsByConnection.TryGetValue(connectionId, out var session))
                return new MoveResult(false, "Player session not found.", null, null, null);
            if (TourControlsPlayer(connectionId))
                return new MoveResult(false, "Beende zuerst die Führung.", null, null, null);
            var room = _roomService.GetRoom(session.RoomId);
            if (room is null)
                return new MoveResult(false, $"Room '{session.RoomId}' not found.", null, null, null);
            if (!target.IsFinite())
                return new MoveResult(false, "Target coordinates must be finite numbers.", null, null, null);
            CancelNpcApproach(connectionId, movementTarget: target);
            var result = MovePlayer(session, room, target, _clock.GetUtcNow());
            if (result.Success) ExtendNpcApproach(session, room);
            else CancelNpcApproach(connectionId);
            return result;
        }
    }

    private MoveResult MovePlayer(PlayerSession session, RoomDefinition room, Point2D target, DateTimeOffset now)
    {
        session.AnimationApproach = null;
        AdvanceMovement(session, now);
        var start = session.Position;
        var canceledAnimation = EndObjectAnimation(session);
        var pathResult = _pathfinder.CalculatePath(_navigation.Geometry(room), start, target);
        if (!pathResult.Success)
        {
            return new MoveResult(false, pathResult.Error ?? "Path calculation failed.", null, null, null,
                AnimationChange: canceledAnimation ? PublishAnimationView(room.Id) : null);
        }

        return BeginMovement(session, target, pathResult.Waypoints!, now);
    }

    private static MoveResult BeginMovement(PlayerSession session, Point2D target,
        IReadOnlyList<Point2D> waypoints, DateTimeOffset now)
    {
        session.Target = target;
        session.NavigationStopped = false;
        session.Waypoints = waypoints.ToList();
        session.State = "walk";
        session.MovementRevision++;
        session.MovementUpdatedAt = now;
        session.LastActivity = DateTime.UtcNow;
        if (waypoints.Count > 1)
        {
            var start = session.Position;
            var next = waypoints[1];
            var dx = next.X - start.X;
            var dy = next.Y - start.Y;
            session.Direction = Math.Abs(dx) > Math.Abs(dy)
                ? (dx < 0 ? "left" : "right") : (dy < 0 ? "up" : "down");
        }

        var waypointDtos = waypoints.Select(w => new PointDto(w.X, w.Y)).ToList();
        return new MoveResult(true, null, session.SessionId, new PointDto(target.X, target.Y), waypointDtos, session.RoomId, session.MovementRevision);
    }

    public void UpdatePlayerProgress(string connectionId, Point2D position, string direction, string state)
    {
        // Progress is calculated exclusively by the server.
    }

    private void AdvanceMovement(PlayerSession session, DateTimeOffset? timestamp = null)
    {
        if (session.State != "walk") return;
        var now = timestamp ?? _clock.GetUtcNow();
        var distance = Math.Max(0, (now - session.MovementUpdatedAt).TotalSeconds) * (_roomService.GetRoom(session.RoomId)?.WalkSpeed ?? 130);
        var position = session.Position;
        var remaining = session.Waypoints.Skip(1).ToList();
        while (remaining.Count > 0)
        {
            var next = remaining[0];
            var dx = next.X - position.X;
            var dy = next.Y - position.Y;
            var length = Math.Sqrt(dx * dx + dy * dy);
            if (length > distance && length > 0)
            {
                position = new Point2D(position.X + dx * distance / length, position.Y + dy * distance / length);
                break;
            }
            position = next;
            distance -= length;
            remaining.RemoveAt(0);
        }
        session.Position = position;
        session.MovementUpdatedAt = now;
        session.Waypoints = remaining.Count == 0 ? new List<Point2D>() : new[] { position }.Concat(remaining).ToList();
        if (remaining.Count == 0)
        {
            session.State = "idle";
            session.Target = null;
        }
    }

    public IReadOnlyList<ChatMessageDto> GetRecentMessages(string roomId)
    {
        lock (_lock)
        {
            if (_roomChatHistory.TryGetValue(roomId, out var list))
            {
                return list.ToList();
            }
            return Array.Empty<ChatMessageDto>();
        }
    }

    public SendChatMessageResult SendChatMessage(string connectionId, string text, string? expectedRoomId = null)
    {
        if (!_sessionsByConnection.TryGetValue(connectionId, out var session))
        {
            return new SendChatMessageResult(false, "Player session not found. Please join room first.", null);
        }

        if (string.IsNullOrWhiteSpace(text))
        {
            return new SendChatMessageResult(false, "Message cannot be empty.", null);
        }

        var trimmedText = text.Trim();
        if (trimmedText.Length > MaxMessageLength)
        {
            return new SendChatMessageResult(false, $"Message exceeds maximum length of {MaxMessageLength} characters.", null);
        }

        // Rate limiting check: Max 5 messages in 3 seconds
        var now = DateTime.UtcNow;
        var timestamps = _messageTimestampsByConnection.GetOrAdd(connectionId, _ => new Queue<DateTime>());
        lock (timestamps)
        {
            while (timestamps.Count > 0 && now - timestamps.Peek() > RateLimitWindow)
            {
                timestamps.Dequeue();
            }

            if (timestamps.Count >= RateLimitMaxMessages)
            {
                return new SendChatMessageResult(false, $"Rate limit exceeded. Maximum {RateLimitMaxMessages} messages per {RateLimitWindow.TotalSeconds:F0} seconds allowed.", null);
            }

            timestamps.Enqueue(now);
        }

        lock (_lock)
        {
            if (_sessionsByConnection.GetValueOrDefault(connectionId) != session)
                return new(false, "Player session not found. Please join room first.", null);
            var roomId = session.RoomId;
            if (_tourTransfers.Contains(connectionId) ||
                expectedRoomId is not null && !string.Equals(expectedRoomId, roomId, StringComparison.OrdinalIgnoreCase))
                return new(false, "Der Raum hat sich geändert. Sende die Nachricht erneut.", null);
            var message = new ChatMessageDto(Guid.NewGuid().ToString("N"), session.SessionId, session.DisplayName,
                trimmedText, now, roomId);
            var history = _roomChatHistory.GetOrAdd(roomId, _ => new List<ChatMessageDto>());
            history.Add(message);
            if (history.Count > MaxChatHistoryPerRoom)
            {
                history.RemoveAt(0);
            }
            session.LastActivity = now;
            return new(true, null, message);
        }
    }

    private static string SanitizeDisplayName(string? name, string connectionId)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            var suffix = connectionId.Length >= 4 ? connectionId[^4..] : Random.Shared.Next(1000, 9999).ToString();
            return $"Gast-{suffix}";
        }

        var trimmed = name.Trim();
        // Remove special control chars / HTML tags
        var sanitized = CleanNameRegex().Replace(trimmed, string.Empty);
        if (string.IsNullOrWhiteSpace(sanitized))
        {
            return $"Gast-{Random.Shared.Next(1000, 9999)}";
        }

        if (sanitized.Length > 24)
        {
            sanitized = sanitized[..24];
        }

        return sanitized;
    }

    [GeneratedRegex(@"[<>&""'/\\`]")]
    private static partial Regex CleanNameRegex();
}
