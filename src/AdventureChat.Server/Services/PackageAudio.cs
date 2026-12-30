using System.Text.RegularExpressions;
using AdventureChat.Server.Models;

namespace AdventureChat.Server.Services;

internal static partial class PackageAudio
{
    [GeneratedRegex(@"\Aassets/audio/[a-zA-Z0-9_-]{1,64}\.wav\z")]
    private static partial Regex LocalWave();

    public static void Validate(RoomYamlDto room, bool supported, List<string> errors)
    {
        if (room.Audio is not { } audio) return;
        if (!supported) errors.Add("Room audio requires format 1.25.0.");
        if (audio.Music is null && audio.Ambience is null && audio.Actions is not { Count: > 0 })
            errors.Add("Audio requires music, ambience or an action sound.");
        if (audio.Actions is { Count: > 64 }) errors.Add("Audio supports at most 64 action sounds.");
        var seen = new HashSet<(string, string)>();
        foreach (var item in audio.Actions ?? [])
        {
            if (item is null || string.IsNullOrEmpty(item.Sound))
            {
                errors.Add("Audio action requires a sound.");
                continue;
            }
            var interaction = room.Objects?.Find(obj => obj.Id == item.ObjectId)?.Interaction;
            if (interaction?.Actions.Any(a => a.Id == item.ActionId) != true)
                errors.Add($"Audio references unknown action '{item.ObjectId}/{item.ActionId}'.");
            if (!seen.Add((item.ObjectId, item.ActionId)))
                errors.Add($"Duplicate sound for '{item.ObjectId}/{item.ActionId}'.");
        }
        foreach (var path in Paths(audio))
            if (!LocalWave().IsMatch(path))
                errors.Add($"Invalid audio path '{path}'. Use assets/audio/name.wav.");
    }

    private static IEnumerable<string> Paths(RoomAudio audio)
    {
        if (audio.Music is not null) yield return audio.Music;
        if (audio.Ambience is not null) yield return audio.Ambience;
        foreach (var item in audio.Actions ?? [])
            if (item?.Sound is { } sound) yield return sound;
    }

    public static void ValidateFiles(string root, RoomAudio? audio)
    {
        if (audio is null) return;
        foreach (var path in Paths(audio).Distinct()) CheckFile(root, path);
    }

    public static string CheckFile(string root, string path)
    {
        if (!LocalWave().IsMatch(path)) throw new InvalidOperationException($"Invalid audio path '{path}'.");
        var file = WorldPackage.SafePath(root, path, true);
        using var stream = File.OpenRead(file);
        if (stream.Length is <= 44 or > 8 * 1024 * 1024 || !IsPcmWave(stream))
            throw new InvalidOperationException($"Audio '{path}' requires PCM WAV (16 bit, mono/stereo, 8–48 kHz, max 8 MiB).");
        return file;
    }

    // Only canonical PCM files with a single fmt and data chunk are part of the package format.
    private static bool IsPcmWave(Stream stream)
    {
        using var reader = new BinaryReader(stream);
        if (!reader.ReadBytes(4).AsSpan().SequenceEqual("RIFF"u8) || reader.ReadUInt32() != stream.Length - 8 ||
            !reader.ReadBytes(8).AsSpan().SequenceEqual("WAVEfmt "u8) || reader.ReadUInt32() != 16 ||
            reader.ReadUInt16() != 1) return false;
        var channels = reader.ReadUInt16();
        var rate = reader.ReadUInt32();
        return channels is 1 or 2 && rate is >= 8000 and <= 48000 &&
            reader.ReadUInt32() == rate * channels * 2 && reader.ReadUInt16() == channels * 2 &&
            reader.ReadUInt16() == 16 && reader.ReadBytes(4).AsSpan().SequenceEqual("data"u8) &&
            reader.ReadUInt32() == stream.Length - 44 && (stream.Length - 44) % (channels * 2) == 0;
    }
}
