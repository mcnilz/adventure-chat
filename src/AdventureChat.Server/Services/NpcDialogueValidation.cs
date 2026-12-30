using AdventureChat.Server.Models;

namespace AdventureChat.Server.Services;

internal static partial class NpcValidation
{
    private static void ValidateTopics(NpcDefinition npc, List<string> errors)
    {
        var topics = npc.Options.ToLookup(option => option.Topic ?? "start", StringComparer.Ordinal);
        if (!topics.Contains("start"))
            errors.Add($"NPC '{npc.Id}' requires a start topic.");
        foreach (var topic in topics)
        {
            if (!IsId(topic.Key) || topic.Key == "end" || topic.Count() > 8)
                errors.Add($"NPC '{npc.Id}': topic '{topic.Key}' needs a valid ID other than end and at most 8 options.");
            foreach (var option in topic)
            {
                var label = $"NPC '{npc.Id}', dialogue option '{option.Id}'";
                if (option.Next is { } next && next != "end" && !topics.Contains(next))
                    errors.Add($"{label} references unknown topic '{next}'.");
                if (option.Lines is not { } lines) continue;
                if (lines.Count is < 1 or > 8 || lines.Any(line =>
                        line?.Speaker is not ("player" or "npc") || !HasText(line.Text, 400)))
                    errors.Add($"{label}: lines requires 1–8 entries with speaker player or npc and 1–400 characters.");
            }
        }
        if (errors.Count != 0) return;

        var reached = new HashSet<string>(StringComparer.Ordinal) { "start" };
        var pending = new Queue<string>();
        pending.Enqueue("start");
        while (pending.TryDequeue(out var current))
            foreach (var option in topics[current])
                if (option.Next is { } next && next != "end" && reached.Add(next))
                    pending.Enqueue(next);

        foreach (var topic in topics)
            if (!reached.Contains(topic.Key))
                errors.Add($"NPC '{npc.Id}': topic '{topic.Key}' is unreachable from start.");
    }
}
