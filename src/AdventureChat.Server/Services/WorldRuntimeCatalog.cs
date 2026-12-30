using System.Security.Cryptography;
using System.Text;

namespace AdventureChat.Server.Services;

public sealed class WorldRuntimeCatalog
{
    public sealed record Runtime(WorldPackage Package, IRoomService Rooms, IRoomSessionManager Sessions, string? RunId = null)
    {
        internal string Group(string roomId) => RunId is null
            ? $"world:{Package.Id}:room:{roomId.ToLowerInvariant()}"
            : $"world:{Package.Id}:run:{RunId}:room:{roomId.ToLowerInvariant()}";
    }

    public sealed record SoloJoin(Runtime? Runtime, JoinResult Result, string? ResumeToken = null);

    private sealed class SoloRun(Runtime runtime, string resumeToken)
    {
        public Runtime Runtime { get; } = runtime;
        public string ResumeToken { get; } = resumeToken;
        public string? ConnectionId { get; set; }
        public DateTimeOffset DetachedAt { get; set; }
    }

    private static readonly TimeSpan SoloIdleLimit = TimeSpan.FromMinutes(30);
    private readonly Dictionary<string, Runtime> _worlds = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, SoloRun> _solo = new(StringComparer.Ordinal);
    private readonly object _soloLock = new();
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

        lock (_soloLock)
        {
            RemoveExpiredRuns();
            SoloRun run;
            if (runId is null && resumeToken is null)
            {
                var rooms = new RoomService(world.Rooms.GetAllRooms());
                var sessions = new RoomSessionManager(rooms, _pathfinder, _clock, world.Package.StartRoom);
                var runtime = new Runtime(world.Package, rooms, sessions, Guid.NewGuid().ToString("N"));
                run = new SoloRun(runtime, Convert.ToHexString(RandomNumberGenerator.GetBytes(32)));
            }
            else
            {
                if (runId is null || resumeToken is null || !_solo.TryGetValue(runId, out var existing)
                    || existing.ConnectionId is not null || existing.Runtime.Package.Id != world.Package.Id
                    || resumeToken.Length != existing.ResumeToken.Length
                    || !CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(existing.ResumeToken),
                        Encoding.UTF8.GetBytes(resumeToken)))
                    return new(null, new(false, unavailable, null, null));
                run = existing;
            }

            var result = run.Runtime.Sessions.JoinRoom(connectionId, world.Package.StartRoom, displayName,
                characterId: characterId);
            if (!result.Success)
                return new(null, result);

            run.ConnectionId = connectionId;
            _solo[run.Runtime.RunId!] = run;
            return new(run.Runtime, result, run.ResumeToken);
        }
    }

    public void ReleaseSolo(Runtime runtime, string connectionId)
    {
        lock (_soloLock)
        {
            if (runtime.RunId is null || !_solo.TryGetValue(runtime.RunId, out var run)
                || run.ConnectionId != connectionId)
                return;
            if (run.Runtime.Sessions.GetPlayer(connectionId) is not null)
                run.Runtime.Sessions.Leave(connectionId);
            run.DetachedAt = _clock.GetUtcNow();
            run.ConnectionId = null;
        }
    }

    public IReadOnlyList<string> ResetSolo(string worldId)
    {
        var connections = new List<string>();
        lock (_soloLock)
        {
            foreach (var pair in _solo.Where(pair => string.Equals(pair.Value.Runtime.Package.Id, worldId,
                StringComparison.OrdinalIgnoreCase)).ToArray())
            {
                _solo.Remove(pair.Key);
                var run = pair.Value;
                if (run.ConnectionId is not { } connectionId) continue;
                run.Runtime.Sessions.Leave(connectionId);
                connections.Add(connectionId);
            }
        }
        return connections;
    }

    internal IReadOnlyList<Runtime> ActiveRuntimes()
    {
        lock (_soloLock)
        {
            RemoveExpiredRuns();
            return [.. _worlds.Values, .. _solo.Values.Where(run => run.ConnectionId is not null).Select(run => run.Runtime)];
        }
    }

    private void RemoveExpiredRuns()
    {
        var cutoff = _clock.GetUtcNow() - SoloIdleLimit;
        foreach (var pair in _solo.Where(pair => pair.Value.ConnectionId is null && pair.Value.DetachedAt <= cutoff).ToArray())
            _solo.Remove(pair.Key);
    }
}
