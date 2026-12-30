using System.Security.Cryptography;
using System.Text.Json;
using AdventureChat.Server.Models;

namespace AdventureChat.Server.Services;

internal sealed record SavedObject(string Room, string Object, string State);

internal sealed record SoloCheckpoint(string WorldId, string ContentVersion, string FormatVersion, string RoomSignature,
    string RoomId, Point2D Position, string? CharacterId, SavedObject[] Objects, string[] Discoveries)
{
    // Editing a room in place does not automatically advance contentVersion.
    internal static string Signature(IRoomService rooms)
    {
        using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        foreach (var room in rooms.GetAllRooms().OrderBy(room => room.Id, StringComparer.Ordinal))
            hash.AppendData(JsonSerializer.SerializeToUtf8Bytes(room));
        return Convert.ToHexString(hash.GetHashAndReset());
    }

    internal string? Incompatibility(WorldPackage world, IRoomService rooms)
    {
        if (WorldId != world.Id) return "Der Spielstand gehört zu einer anderen Welt.";
        if (ContentVersion != world.ContentVersion || FormatVersion != world.FormatVersion)
            return "Der Spielstand gehört zu einer anderen Inhalts- oder Formatversion.";
        if (CharacterId is not null && !world.Characters.Any(c => c.Id == CharacterId && !c.NpcOnly))
            return "Die gespeicherte Figur ist nicht mehr verfügbar.";
        if (RoomSignature != Signature(rooms)) return "Die Räume wurden seit dem Speichern verändert.";
        return null;
    }
}
