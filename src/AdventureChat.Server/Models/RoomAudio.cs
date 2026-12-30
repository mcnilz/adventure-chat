namespace AdventureChat.Server.Models;

public sealed class RoomAudio
{
    public string? Music { get; set; }
    public string? Ambience { get; set; }
    public List<ActionSound>? Actions { get; set; }
}

public sealed class ActionSound
{
    public string ObjectId { get; set; } = "";
    public string ActionId { get; set; } = "";
    public string Sound { get; set; } = "";
}
