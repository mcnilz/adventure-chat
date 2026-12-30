using System.Security.Cryptography;
using System.Text;

namespace AdventureChat.Server.Services;

public sealed partial class WorldRuntimeCatalog
{
    public sealed record Runtime(WorldPackage Package, IRoomService Rooms, IRoomSessionManager Sessions, string? RunId = null)
    {
        internal string Group(string roomId) => RunId is null
            ? $"world:{Package.Id}:room:{roomId.ToLowerInvariant()}"
            : $"world:{Package.Id}:run:{RunId}:room:{roomId.ToLowerInvariant()}";
    }

    public sealed record SoloJoin(Runtime? Runtime, JoinResult Result, string? ResumeToken = null);
    public sealed record GroupJoin(Runtime? Runtime, JoinResult Result, string? InvitationCode = null);

    private sealed class Run(Runtime runtime, string? resumeToken = null, string? invitationCode = null)
    {
        public Runtime Runtime { get; } = runtime;
        public string? ResumeToken { get; } = resumeToken;
        public string? InvitationCode { get; } = invitationCode;
        public HashSet<string> Connections { get; } = new(StringComparer.Ordinal);
        public DateTimeOffset DetachedAt { get; set; }
    }

    private static readonly TimeSpan IdleLimit = TimeSpan.FromMinutes(30);
    private readonly Dictionary<string, Runtime> _worlds = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, Run> _runs = new(StringComparer.Ordinal);
    private readonly Dictionary<string, Run> _invitations = new(StringComparer.OrdinalIgnoreCase);
    private readonly object _runLock = new();
    private readonly IPathfindingService _pathfinder;
    private readonly TimeProvider _clock;

    public WorldRuntimeCatalog(IEnumerable<WorldPackage> packages, IRoomService firstRooms,
        IRoomSessionManager firstSessions, IPathfindingService pathfinder, TimeProvider? clock = null)
    {
        _pathfinder = pathfinder;
        _clock = clock ?? TimeProvider.System;
        foreach (var package in packages)
        {
            var rooms = _worlds.Count == 0 ? firstRooms : new RoomService(world: package);
            var sessions = _worlds.Count == 0 ? firstSessions : new RoomSessionManager(rooms, pathfinder);
            _worlds.Add(package.Id, new Runtime(package, rooms, sessions));
        }
    }

    public Runtime? Find(string id) => _worlds.GetValueOrDefault(id);

    public SoloJoin JoinSolo(string worldId, string connectionId, string? displayName, string? characterId,
        string? runId = null, string? resumeToken = null)
    {
        const string unavailable = "Der Solodurchgang ist belegt oder nicht mehr verfügbar. " +
            "Versuche es erneut oder wähle „Neues Spiel“.";
        if (Find(worldId) is not { } world || world.Package.PlayMode is not ("solo" or "shared"))
            return new(null, new(false, unavailable, null, null));

        lock (_runLock)
        {
            RemoveExpiredRuns();
            Run run;
            if (runId is null && resumeToken is null)
            {
                run = new Run(NewRuntime(world), resumeToken: Convert.ToHexString(RandomNumberGenerator.GetBytes(32)));
            }
            else
            {
                if (runId is null || resumeToken is null || !_runs.TryGetValue(runId, out var existing)
                    || existing.ResumeToken is null || existing.Connections.Count > 0 || existing.Runtime.Package.Id != world.Package.Id
                    || resumeToken.Length != existing.ResumeToken.Length
                    || !CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(existing.ResumeToken),
                        Encoding.UTF8.GetBytes(resumeToken)))
                    return new(null, new(false, unavailable, null, null));
                run = existing;
            }

            var result = Join(run, connectionId, displayName, characterId);
            return result.Success ? new(run.Runtime, result, run.ResumeToken) : new(null, result);
        }
    }

    public GroupJoin JoinGroup(string worldId, string connectionId, string? displayName, string? characterId,
        string? invitationCode = null)
    {
        if (Find(worldId) is not { } world || world.Package.FormatVersion is not ("1.22.0" or "1.23.0" or "1.24.0" or "1.25.0")
            || world.Package.PlayMode is not ("solo" or "shared"))
            return new(null, new(false, "Diese Spielart ist für die Welt nicht verfügbar.", null, null));

        lock (_runLock)
        {
            RemoveExpiredRuns();
            Run run;
            if (invitationCode is null)
            {
                var code = Convert.ToHexString(RandomNumberGenerator.GetBytes(16));
                run = new Run(NewRuntime(world), invitationCode: code);
            }
            else
            {
                if (invitationCode.Length != 32 || !_invitations.TryGetValue(invitationCode, out var existing)
                    || existing.Runtime.Package.Id != world.Package.Id)
                    return new(null, new(false, "Die Einladung ist ungültig oder abgelaufen.", null, null));
                run = existing;
            }

            var result = Join(run, connectionId, displayName, characterId);
            return result.Success ? new(run.Runtime, result, run.InvitationCode) : new(null, result);
        }
    }

    private Runtime NewRuntime(Runtime world)
    {
        var rooms = new RoomService(world.Rooms.GetAllRooms());
        var sessions = new RoomSessionManager(rooms, _pathfinder, _clock, world.Package.StartRoom);
        return new Runtime(world.Package, rooms, sessions, Guid.NewGuid().ToString("N"));
    }

    private JoinResult Join(Run run, string connectionId, string? displayName, string? characterId, SoloCheckpoint? save = null)
    {
        var result = run.Runtime.Sessions.JoinRoom(connectionId, save?.RoomId ?? run.Runtime.Package.StartRoom,
            displayName, save?.Position, characterId);
        if (!result.Success) return result;

        run.Connections.Add(connectionId);
        _runs[run.Runtime.RunId!] = run;
        if (run.InvitationCode is { } code) _invitations[code] = run;
        return result;
    }

    public void ReleaseRun(Runtime runtime, string connectionId)
    {
        lock (_runLock)
        {
            if (runtime.RunId is null || !_runs.TryGetValue(runtime.RunId, out var run)
                || !run.Connections.Remove(connectionId))
                return;
            if (run.Runtime.Sessions.GetPlayer(connectionId) is not null)
                run.Runtime.Sessions.Leave(connectionId);
            if (run.Connections.Count == 0) run.DetachedAt = _clock.GetUtcNow();
        }
    }

    public IReadOnlyList<string> ResetRuns(string worldId)
    {
        var connections = new List<string>();
        lock (_runLock)
        {
            foreach (var run in _runs.Values.Where(run => string.Equals(run.Runtime.Package.Id, worldId,
                StringComparison.OrdinalIgnoreCase)).ToArray())
            {
                RemoveRun(run);
                foreach (var connectionId in run.Connections)
                {
                    run.Runtime.Sessions.Leave(connectionId);
                    connections.Add(connectionId);
                }
            }
        }
        return connections;
    }

    internal IReadOnlyList<Runtime> ActiveRuntimes()
    {
        lock (_runLock)
        {
            RemoveExpiredRuns();
            return [.. _worlds.Values, .. _runs.Values.Where(run => run.Connections.Count > 0).Select(run => run.Runtime)];
        }
    }

    private void RemoveExpiredRuns()
    {
        var cutoff = _clock.GetUtcNow() - IdleLimit;
        foreach (var run in _runs.Values.Where(run => run.Connections.Count == 0 && run.DetachedAt <= cutoff).ToArray())
            RemoveRun(run);
    }

    private void RemoveRun(Run run)
    {
        _runs.Remove(run.Runtime.RunId!);
        if (run.InvitationCode is { } code) _invitations.Remove(code);
    }
}
