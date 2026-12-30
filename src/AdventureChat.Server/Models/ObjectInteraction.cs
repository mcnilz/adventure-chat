using YamlDotNet.Core;
using YamlDotNet.Serialization;

namespace AdventureChat.Server.Models;

public sealed class ObjectInteraction
{
    public string Name { get; set; } = "";
    public string InitialState { get; set; } = "";
    public RoomPointYamlDto? UsePoint { get; set; }
    public double UseRadius { get; set; }
    public List<ObjectState> States { get; set; } = [];
    public List<ObjectAction> Actions { get; set; } = [];
    public List<ObjectTransition>? Transitions { get; set; }
}

public sealed class ObjectTransition
{
    public string From { get; set; } = "";
    public string To { get; set; } = "";
    public int DurationMs { get; set; }
    public List<ObjectFrame>? Frames { get; set; }
    public Dictionary<string, string>? Sprites { get; set; }
}

public sealed record ObjectFrame(string Image, int DurationMs)
{
    public ObjectFrame() : this("", 0) { }
}

public sealed class ObjectState
{
    public List<RoomPolygonYamlDto>? Obstacles { get; set; }
    public List<string>? BlockedExits { get; set; }
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public string Image { get; set; } = "";
    public RoomPointYamlDto Position { get; set; } = new();
    public RoomSizeYamlDto Size { get; set; } = new();
    public double DepthY { get; set; }
    public InventoryItem? InventoryItem { get; set; }
    public string? TargetName { get; set; }
}

public sealed record InventoryItem(string Id, string Name, string Description, string Image, ReadableDocument? Document = null)
{
    public InventoryItem() : this("", "", "", "") { }
}

public sealed class ObjectAction
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public string From { get; set; } = "";
    public string To { get; set; } = "";
    public List<ObjectEffect>? Effects { get; set; }
    public ObjectActorAnimation? ActorAnimation { get; set; }
    public ObjectNpcReaction? NpcReaction { get; set; }
    public string? UseItem { get; set; }
    public string? GiveToNpc { get; set; }
    public List<ActionRequirement>? Requirements { get; set; }
    [YamlMember(ScalarStyle = ScalarStyle.DoubleQuoted)]
    public string? GrantDiscovery { get; set; }
}

public sealed class ActionRequirement
{
    [YamlMember(ScalarStyle = ScalarStyle.DoubleQuoted)]
    public string Hint { get; set; } = "";
    public List<ActionAlternative> AnyOf { get; set; } = [];
}

public sealed class ActionAlternative
{
    [YamlMember(ScalarStyle = ScalarStyle.DoubleQuoted)]
    public string? Room { get; set; }
    [YamlMember(ScalarStyle = ScalarStyle.DoubleQuoted)]
    public string? Object { get; set; }
    [YamlMember(ScalarStyle = ScalarStyle.DoubleQuoted)]
    public string? State { get; set; }
    [YamlMember(ScalarStyle = ScalarStyle.DoubleQuoted)]
    public string? Item { get; set; }
    [YamlMember(ScalarStyle = ScalarStyle.DoubleQuoted)]
    public string? Discovery { get; set; }
}

public sealed record ObjectNpcReaction(string Npc, Point2D Position)
{
    public ObjectNpcReaction() : this("", new(double.NaN, double.NaN)) { }
}

public sealed class ObjectActorAnimation
{
    public int Point { get; set; }
    public string Direction { get; set; } = "";
    public int? DurationMs { get; set; }
    public Dictionary<string, string>? Sprites { get; set; }
}

public sealed class ObjectEffect
{
    public string Room { get; set; } = "";
    public string Object { get; set; } = "";
    public string State { get; set; } = "";
}
