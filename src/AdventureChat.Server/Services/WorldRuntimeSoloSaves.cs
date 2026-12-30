using System.Security.Cryptography;

namespace AdventureChat.Server.Services;

public sealed partial class WorldRuntimeCatalog
{
    internal (SoloCheckpoint? Save, string? Error) CaptureSolo(Runtime? runtime, string connectionId)
    {
        lock (_runLock)
        {
            if (runtime?.RunId is null || !_runs.TryGetValue(runtime.RunId, out var run) ||
                run.ResumeToken is null || !run.Connections.Contains(connectionId) ||
                runtime.Sessions is not RoomSessionManager sessions)
                return (null, "Nur aktive Solospiele können gespeichert werden.");
            return sessions.CaptureSolo(connectionId, runtime.Package);
        }
    }

    internal SoloJoin LoadSolo(Runtime world, string connectionId, string? displayName, SoloCheckpoint save)
    {
        static SoloJoin Reject(string message) => new(null, new(false, message, null, null));
        lock (_runLock)
        {
            RemoveExpiredRuns();
            if (world.Package.PlayMode is not ("solo" or "shared"))
                return Reject("Diese Welt unterstützt kein Solospiel.");
            var runtime = NewRuntime(world);
            if (save.Incompatibility(world.Package, runtime.Rooms) is { } error) return Reject(error);
            if (runtime.Sessions is not RoomSessionManager sessions || !sessions.RestoreSolo(save))
                return Reject("Die gespeicherte Position oder ein Objekt ist nicht mehr gültig.");

            var run = new Run(runtime, resumeToken: Convert.ToHexString(RandomNumberGenerator.GetBytes(32)));
            var result = Join(run, connectionId, displayName, save.CharacterId, save);
            return result.Success ? new(runtime, result, run.ResumeToken) : new(null, result);
        }
    }
}
