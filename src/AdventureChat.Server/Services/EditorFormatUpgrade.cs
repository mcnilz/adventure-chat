using AdventureChat.Server.Models;
using YamlDotNet.Core.Events;
using YamlDotNet.RepresentationModel;

namespace AdventureChat.Server.Services;

internal static class EditorFormatUpgrade
{
    public const string Target = "1.8.0";
    public const string TransitionTarget = "1.9.0";
    public const string ActorAnimationTarget = "1.10.0";
    public const string NpcTarget = "1.11.0";
    public const string DialogueConditionsTarget = "1.12.0";
    public const string NpcWaypointsTarget = "1.13.0";
    public const string NpcTourTarget = "1.14.0";
    public const string NpcReactionTarget = "1.15.0";
    public const string SpeechAnimationTarget = "1.16.0";
    public const string InventoryTarget = "1.17.0";
    public const string PlayModeTarget = "1.18.0";
    public const string DiscoveryTarget = "1.19.0";
    public const string RequirementsTarget = "1.20.0";
    public const string DocumentTarget = "1.21.0";
    public const string GroupTarget = "1.22.0";
    public const string TopicTarget = "1.23.0";
    public const string FrameTarget = "1.24.0";
    public const string AudioTarget = "1.25.0";

    public static bool CanUpgrade(string source, string target) =>
        target is Target or TransitionTarget or ActorAnimationTarget or NpcTarget or DialogueConditionsTarget or NpcWaypointsTarget
            or NpcTourTarget or NpcReactionTarget or SpeechAnimationTarget or InventoryTarget or PlayModeTarget or DiscoveryTarget
            or RequirementsTarget or DocumentTarget or GroupTarget or TopicTarget or FrameTarget or AudioTarget
        && Version.Parse(source) < Version.Parse(target);

    public static void Save(WorldPackage world, string sourceVersion, string targetVersion, string roomFile, RoomYamlDto room,
        IReadOnlyList<RoomYamlDto> existing, IReadOnlyList<RoomYamlDto> candidates, string? playMode)
    {
        if (world.FormatVersion != sourceVersion)
            throw new InvalidOperationException("Das Weltformat hat sich geändert. Bitte den Editor neu laden.");

        var manifest = WorldPackage.SafePath(world.Root, "world.yaml", true);
        var original = WorldPackage.ReadYaml(manifest);
        var targetManifest = sourceVersion == targetVersion ? original : ChangeVersion(original, targetVersion);
        if (playMode is not null) targetManifest = ChangePlayMode(targetManifest, playMode);
        var updatedWorld = WorldPackage.ReadManifest(world.Root, manifest, targetManifest);
        var schema = WorldPackage.FindSchema("room.schema.json", targetVersion);
        var serializer = new RoomYamlSerializer(schema, Path.GetDirectoryName(roomFile));
        var validator = new RoomValidator(schema);
        var yaml = serializer.Serialize(room);
        WorldPackage.EnsureYamlSize(yaml);
        foreach (var saved in existing)
        {
            var content = WorldPackage.ReadYaml(WorldPackage.SafePath(world.Root, $"rooms/{saved.Id}.yaml", true));
            RequireValid(validator.ValidateJson(YamlJsonConverter.Convert(content)));
        }
        RequireValid(validator.ValidateWorld(existing));
        RequireValid(validator.ValidateWorld(candidates));
        RequireValid(validator.ValidateJson(YamlJsonConverter.Convert(yaml)));
        world.ValidateBackground(room);

        // The existing rooms were validated against the target schema. Replacing
        // the manifest first therefore keeps the world readable between writes.
        var manifestTemp = $"{manifest}.{Guid.NewGuid():N}.tmp";
        var roomTemp = $"{roomFile}.{Guid.NewGuid():N}.tmp";
        var backup = $"{manifestTemp}.backup";
        try
        {
            File.WriteAllText(manifestTemp, targetManifest);
            File.WriteAllText(roomTemp, yaml);
            File.Replace(manifestTemp, manifest, backup);
            try { File.Move(roomTemp, roomFile, overwrite: true); }
            catch
            {
                File.Move(backup, manifest, overwrite: true);
                throw;
            }
            world.AdoptFormat(targetVersion);
            world.PlayMode = updatedWorld.PlayMode;
            DeleteQuietly(backup);
        }
        finally
        {
            DeleteQuietly(manifestTemp);
            DeleteQuietly(roomTemp);
        }
    }

    private static string ChangeVersion(string original, string targetVersion)
    {
        var yaml = new YamlStream();
        yaml.Load(new StringReader(original));
        var mapping = (YamlMappingNode)yaml.Documents.Single().RootNode;
        var node = mapping.Children[new YamlScalarNode("formatVersion")];
        return ReplaceValue(original, node, targetVersion);
    }

    private static string ReplaceValue(string original, YamlNode node, string value)
    {
        var before = checked((int)node.Start.Index);
        var after = checked((int)node.End.Index);
        // Keep quoted flow values quoted, including compact mappings with no spaces.
        if (original[before] == '"') value = $"\"{value}\"";
        if (original[after - 1] == '\n') value += original.Contains("\r\n") ? "\r\n" : "\n";
        return original[..before] + value + original[after..];
    }

    private static string ChangePlayMode(string original, string playMode)
    {
        var yaml = new YamlStream();
        yaml.Load(new StringReader(original));
        var mapping = (YamlMappingNode)yaml.Documents.Single().RootNode;
        var keys = mapping.Children.Keys.ToList();
        var index = keys.IndexOf(new YamlScalarNode("playMode"));
        if (index < 0)
        {
            if (playMode.Length == 0) return original;
            var first = checked((int)keys[0].Start.Index);
            if (mapping.Style == MappingStyle.Flow)
                return original.Insert(first, $"playMode: {playMode}, ");
            var indent = original[(original.LastIndexOf('\n', first) + 1)..first];
            var newline = original.Contains("\r\n") ? "\r\n" : "\n";
            return original.Insert(first, $"playMode: {playMode}{newline}{indent}");
        }

        var key = keys[index];
        var value = mapping.Children[key];
        if (playMode.Length > 0) return ReplaceValue(original, value, playMode);

        var start = checked((int)key.Start.Index);
        var end = checked((int)value.End.Index);
        // Remove only the entry and one delimiter so comments on other keys survive.
        if (mapping.Style == MappingStyle.Flow)
        {
            var following = index + 1 < keys.Count;
            var left = following ? end : checked((int)mapping.Children[keys[index - 1]].End.Index);
            var right = following ? checked((int)keys[index + 1].Start.Index) : start;
            var separator = original.IndexOf(',', left, right - left);
            if (separator < 0) throw new InvalidOperationException("Trennzeichen im Weltmanifest fehlt.");
            return following
                ? original.Remove(separator, 1).Remove(start, end - start)
                : original.Remove(start, end - start).Remove(separator, 1);
        }
        return original.Remove(start, end - start);
    }

    private static void RequireValid(ValidationResult result)
    {
        if (!result.IsValid) throw new InvalidOperationException(string.Join(Environment.NewLine, result.Errors));
    }

    private static void DeleteQuietly(string path)
    {
        try { File.Delete(path); }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException) { }
    }
}
