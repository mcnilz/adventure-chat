using AdventureChat.Server.Models;

namespace AdventureChat.Server.Services;

public partial class RoomSessionManager
{
    internal (SoloCheckpoint? Save, string? Error) CaptureSolo(string connectionId, WorldPackage world)
    {
        lock (_lock)
        {
            ProcessActorActivities();
            if (!_sessionsByConnection.TryGetValue(connectionId, out var player) ||
                _roomService.GetRoom(player.RoomId) is not { } room)
                return (null, "Bitte dem Solospiel erneut beitreten.");
            if (TourControlsPlayer(connectionId) || player.AnimationApproach is not null ||
                player.ObjectAnimation?.DurationMs is not null)
                return (null, "Bitte erst die laufende Aktion oder Führung beenden.");
            AdvanceMovement(player);
            if (!_navigation.Geometry(room).IsWalkable(player.Position))
                return (null, "Bitte vor dem Speichern einen begehbaren Ort wählen.");

            var save = new SoloCheckpoint(world.Id, world.ContentVersion, world.FormatVersion,
                SoloCheckpoint.Signature(_roomService), room.Id, player.Position, player.CharacterId,
                _interactions.SaveObjects(), [.. _interactions.Discoveries]);
            return (save, null);
        }
    }

    // Only called on a fresh, unpublished runtime. Failed restores are discarded as a whole.
    internal bool RestoreSolo(SoloCheckpoint save)
    {
        if (_roomService.GetRoom(save.RoomId) is not { } room || !room.Geometry.IsWalkable(save.Position)) return false;
        if (!_interactions.RestoreObjects(save.Objects)) return false;
        _interactions.Discoveries.UnionWith(save.Discoveries);
        return _navigation.Geometry(room).IsWalkable(save.Position);
    }
}
