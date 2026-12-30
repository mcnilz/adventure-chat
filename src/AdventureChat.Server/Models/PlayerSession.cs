namespace AdventureChat.Server.Models;

public class PlayerSession
{
    public string ConnectionId { get; set; } = string.Empty;
    public string SessionId { get; set; } = string.Empty;
    public string RoomId { get; set; } = string.Empty;
    public string? CharacterId { get; set; }
    public string DisplayName { get; set; } = string.Empty;
    public Point2D Position { get; set; }
    public string Direction { get; set; } = "down";
    public string State { get; set; } = "idle";
    public List<Point2D> Waypoints { get; set; } = new();
    public Point2D? Target { get; set; }
    public DateTimeOffset MovementUpdatedAt { get; set; }
    public long MovementRevision { get; set; }
    public bool NavigationStopped { get; set; }
    internal ActiveObjectAnimation? ObjectAnimation { get; set; }
    internal ObjectAnimationApproach? AnimationApproach { get; set; }
    internal SemaphoreSlim RoomMembership { get; } = new(1, 1);
    public DateTime LastActivity { get; set; } = DateTime.UtcNow;

    public PlayerDto ToDto(DateTimeOffset? timestamp = null)
    {
        return new PlayerDto(
            SessionId,
            DisplayName,
            new PointDto(Position.X, Position.Y),
            Direction,
            State,
            Target is not null ? new PointDto(Target.Value.X, Target.Value.Y) : null,
            Waypoints.Select(w => new PointDto(w.X, w.Y)).ToList(),
            MovementRevision, CharacterId, ObjectAnimation is { } animation ?
                new ActorAnimationDto(animation.Image, animation.DurationMs,
                    (int)Math.Clamp(((timestamp ?? DateTimeOffset.UtcNow) - animation.StartedAt).TotalMilliseconds, 0, int.MaxValue)) : null
        );
    }
}

public record PlayerDto(
    string SessionId,
    string DisplayName,
    PointDto Position,
    string Direction,
    string State,
    PointDto? Target,
    IReadOnlyList<PointDto> Waypoints,
    long MovementRevision,
    string? CharacterId = null,
    ActorAnimationDto? ActorAnimation = null
);

internal sealed record ActiveObjectAnimation(string ObjectId, string ActionId, string RequiredState,
    string? Image, DateTimeOffset StartedAt, int? DurationMs, string? UseItem);
internal sealed record ObjectAnimationApproach(string ObjectId, string ActionId, string RequiredState,
    DateTimeOffset ArrivesAt, long Sequence, string? UseItem);
public record ActorAnimationDto(string? Image, int? DurationMs, int ElapsedMs);

public record RoomSpawnDto(
    string Id,
    PointDto Position
);

public record RectDto(double X, double Y, double Width, double Height);

public record RoomExitDto(
    string Id,
    PointDto Position,
    double Radius,
    string TargetRoomId,
    string TargetSpawnId,
    RectDto? Bounds = null,
    string? Label = null
);

public record RoomGeometryDto(
    IReadOnlyList<PointDto> OuterBoundary,
    IReadOnlyList<IReadOnlyList<PointDto>> Obstacles
);

public record RoomDefinitionDto(
    string Id,
    string Name,
    int Width,
    int Height,
    string BackgroundUrl,
    PointDto SpawnPoint,
    RoomGeometryDto Geometry,
    IReadOnlyList<RoomSpawnDto> Spawns,
    IReadOnlyList<RoomExitDto> Exits,
    string Perspective = "adventure",
    double ActorHeight = 64,
    double WalkSpeed = 130,
    RoomViewport? Viewport = null,
    IReadOnlyList<RoomObject>? Objects = null,
    RoomDepthScale? DepthScale = null,
    IReadOnlyList<NpcPresence>? Npcs = null,
    long NpcSample = 0,
    IReadOnlyList<RoomDetail>? Details = null,
    RoomAudio? Audio = null
);

public record RoomSnapshotDto(
    string RoomId,
    string YourSessionId,
    IReadOnlyList<PlayerDto> Players,
    IReadOnlyList<ChatMessageDto> RecentMessages,
    RoomDefinitionDto? Room = null,
    long ObjectRevision = 0,
    IReadOnlyList<ObjectStateDto>? ObjectStates = null)
{
    public IReadOnlyList<InventoryItem> Inventory { get; init; } = [];
}

public record ObjectTransitionDto(string From, long StartedAtMs, int DurationMs, int ElapsedMs, string? ActorId = null);
public record ObjectStateDto(string ObjectId, string StateId, ObjectTransitionDto? Transition = null);
public record ObjectStatesChangedDto(string RoomId, long Revision, IReadOnlyList<ObjectStateDto> States,
    RoomGeometryDto? Geometry = null, IReadOnlyList<RoomExitDto>? Exits = null,
    IReadOnlyList<PlayerDto>? Players = null, IReadOnlyList<string>? StoppedSessions = null,
    NpcMovementDto? NpcMovement = null)
{
    public IReadOnlyList<InventoryItem> Inventory { get; init; } = [];
}
public record ObjectActionRequestDto(string RoomId, string ObjectId, string ActionId, long ExpectedRevision,
    bool Approach = false, string? UseItem = null);
public record ObjectActionResultDto(bool Success, string? Error, string? ErrorCode = null, bool Pending = false);
public record ObjectActionFeedbackDto(string RoomId, string Message);

public record ChatMessageDto(
    string MessageId,
    string SessionId,
    string SenderName,
    string Text,
    DateTime Timestamp,
    string RoomId
);

public record SendChatMessageRequestDto(
    string Text,
    string? RoomId = null
);

public record SendChatMessageResultDto(
    bool Success,
    string? Error,
    ChatMessageDto? Message
);

public record JoinRoomRequestDto(
    string RoomId,
    string DisplayName,
    string? WorldId = null,
    string? CharacterId = null,
    string? PlayMode = null,
    string? RunId = null,
    string? ResumeToken = null,
    string? InvitationCode = null,
    string? SavedGame = null
);

public record SoloSaveResultDto(string? SavedGame, string? Error);

public record JoinRoomResultDto(
    bool Success,
    string? Error,
    RoomSnapshotDto? Snapshot,
    string? RunId = null,
    string? ResumeToken = null,
    string? InvitationCode = null
);

public record ChangeRoomRequestDto(string ExitId);

public record ChangeRoomResultDto(
    bool Success,
    string? Error,
    RoomSnapshotDto? Snapshot
);

public record MoveResultDto(
    bool Success,
    string? Error
);

public record RequestMoveDto(
    PointDto? Start,
    PointDto Target
);

public record PlayerMovedDto(
    string SessionId,
    PointDto Target,
    IReadOnlyList<PointDto> Waypoints,
    string RoomId,
    long Revision
);

public record UserJoinedDto(
    PlayerDto Player,
    string RoomId
);

public record UserLeftDto(
    string SessionId,
    string DisplayName,
    string RoomId
);

public static class RoomDtoExtensions
{
    public static RoomDefinitionDto ToDto(this RoomDefinition room)
    {
        return new RoomDefinitionDto(
            room.Id,
            room.Name,
            room.Width,
            room.Height,
            room.BackgroundUrl,
            new PointDto(room.SpawnPoint.X, room.SpawnPoint.Y),
            new RoomGeometryDto(
                room.Geometry.OuterBoundary.Vertices.Select(v => new PointDto(v.X, v.Y)).ToList(),
                room.Geometry.Obstacles.Select(o => (IReadOnlyList<PointDto>)o.Vertices.Select(v => new PointDto(v.X, v.Y)).ToList()).ToList()
            ),
            room.Spawns.Select(s => new RoomSpawnDto(s.Id, new PointDto(s.Position.X, s.Position.Y))).ToList(),
            room.Exits.Select(e => new RoomExitDto(
                e.Id,
                new PointDto(e.Position.X, e.Position.Y),
                e.Radius,
                e.TargetRoomId,
                e.TargetSpawnId,
                e.Bounds != null ? new RectDto(e.Bounds.X, e.Bounds.Y, e.Bounds.Width, e.Bounds.Height) : null,
                e.Label
            )).ToList(),
            room.Perspective, room.ActorHeight, room.WalkSpeed, room.Viewport, room.Objects, room.DepthScale,
            room.Npcs?.Select(npc => new NpcPresence(npc.Id, npc.Name, npc.CharacterId, npc.Position, npc.TalkPoint)).ToList(),
            Details: room.Details,
            Audio: room.Audio
        );
    }
}
