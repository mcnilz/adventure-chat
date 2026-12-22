namespace AdventureChat.Server.Models;

public sealed record RoomDetail(int X, int Y, int Width, int Height, string Name, string Description,
    Dictionary<string, string>? Replies = null)
{
    public RoomDetail() : this(-1, -1, 0, 0, "", "") { }
}
