using YamlDotNet.Core;
using YamlDotNet.Serialization;

namespace AdventureChat.Server.Models;

public sealed record RoomDetail(int X, int Y, int Width, int Height, string Name, string Description,
    Dictionary<string, string>? Replies = null, RoomDiscovery? Discovery = null, ReadableDocument? Document = null)
{
    public RoomDetail() : this(-1, -1, 0, 0, "", "") { }
}

public sealed record RoomDiscovery(
    [property: YamlMember(ScalarStyle = ScalarStyle.DoubleQuoted)] string Id,
    [property: YamlMember(ScalarStyle = ScalarStyle.DoubleQuoted)] string KnownDescription)
{
    public RoomDiscovery() : this("", "") { }
}
