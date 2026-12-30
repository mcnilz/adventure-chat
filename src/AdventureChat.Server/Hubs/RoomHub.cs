using AdventureChat.Server.Models;
using AdventureChat.Server.Services;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.SignalR;

namespace AdventureChat.Server.Hubs;

public class RoomHub : Hub
{
    private readonly IRoomSessionManager _legacySessions;
    private readonly WorldRuntimeCatalog _worlds;
    private readonly IDataProtectionProvider _protection;
    private WorldRuntimeCatalog.Runtime? CurrentWorld => Context.Items.TryGetValue("world", out var value) ? value as WorldRuntimeCatalog.Runtime : null;
    private IRoomSessionManager Sessions => CurrentWorld?.Sessions ?? _legacySessions;
    private string Group(string roomId) => CurrentWorld?.Group(roomId) ?? roomId;
    private readonly WorldPackage? _world;

    public RoomHub(IRoomSessionManager sessionManager, WorldRuntimeCatalog worlds,
        IDataProtectionProvider protection, WorldPackage? world = null)
    {
        _legacySessions = sessionManager;
        _worlds = worlds;
        _protection = protection;
        _world = world;
    }

    public SoloSaveResultDto SaveSolo()
    {
        var (save, error) = _worlds.CaptureSolo(CurrentWorld, Context.ConnectionId);
        return save is null ? new(null, error) : SoloSaveProtection.Protect(_protection, Context.GetHttpContext(), save);
    }

    public async Task<JoinRoomResultDto> JoinRoom(JoinRoomRequestDto request)
    {
        if (Sessions.GetPlayer(Context.ConnectionId) is not null)
            return new JoinRoomResultDto(false, "Connection has already joined a room.", null);
        var selected = request.WorldId is null ? (_world is null ? null : _worlds.Find(_world.Id)) : _worlds.Find(request.WorldId);
        if (request.WorldId is not null && selected is null)
            return new JoinRoomResultDto(false, "Unknown world.", null);
        if (selected is not null && !string.Equals(request.RoomId, selected.Package.StartRoom, StringComparison.OrdinalIgnoreCase))
            return new JoinRoomResultDto(false, "Join the world at its start room.", null);
        var characterId = request.CharacterId ?? selected?.Package.DefaultCharacterId;
        if (characterId is not null && (selected is null || !selected.Package.Characters.Any(c => c.Id == characterId && !c.NpcOnly)))
            return new JoinRoomResultDto(false, "Figur nicht verfügbar. Bitte erneut auswählen.", null);
        var playMode = request.PlayMode ?? selected?.Package.PlayMode ?? "shared";
        if (playMode is not ("solo" or "shared" or "group")
            || (playMode != "shared" && selected?.Package.PlayMode is not ("solo" or "shared"))
            || (playMode != "solo" && (request.RunId is not null || request.ResumeToken is not null))
            || (request.SavedGame is not null && (playMode != "solo" || request.RunId is not null || request.ResumeToken is not null))
            || (playMode != "group" && request.InvitationCode is not null))
            return new(false, "Diese Spielart ist für die Welt nicht verfügbar.", null);

        string? resumeToken = null;
        string? invitationCode = null;
        JoinResult result;
        if (request.SavedGame is { } token)
        {
            var save = SoloSaveProtection.Read(_protection, Context.GetHttpContext(), token);
            if (save is null) return new(false, "Der Spielstand ist beschädigt oder gehört zu einem anderen Browserprofil oder Server.", null);
            (selected, result, resumeToken) = _worlds.LoadSolo(selected!, Context.ConnectionId, request.DisplayName, save);
        }
        else if (playMode == "solo")
        {
            var joined = _worlds.JoinSolo(selected!.Package.Id, Context.ConnectionId, request.DisplayName, characterId,
                request.RunId, request.ResumeToken);
            (selected, result, resumeToken) = joined;
        }
        else if (playMode == "group")
        {
            var joined = _worlds.JoinGroup(selected!.Package.Id, Context.ConnectionId, request.DisplayName,
                characterId, request.InvitationCode);
            (selected, result, invitationCode) = joined;
        }
        else
        {
            result = (selected?.Sessions ?? _legacySessions).JoinRoom(Context.ConnectionId, request.RoomId,
                request.DisplayName, characterId: characterId);
        }
        if (!result.Success || result.Session is null || result.Snapshot is null)
        {
            return new JoinRoomResultDto(false, result.Error ?? "Could not join room.", null);
        }

        if (selected is not null) Context.Items["world"] = selected;
        else Context.Items.Remove("world");

        var roomId = result.Session.RoomId;
        var group = Group(roomId);
        try
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, group);
            var snapshot = Sessions.GetSnapshot(Context.ConnectionId, includeHistory: true);
            if (snapshot is null)
            {
                await Groups.RemoveFromGroupAsync(Context.ConnectionId, group);
                Context.Items.Remove("world");
                return new(false, "Session not found.", null);
            }

            await Clients.OthersInGroup(group).SendAsync("UserJoined", new UserJoinedDto(result.Session.ToDto(), roomId));
            return new(true, null, snapshot, playMode == "solo" ? selected?.RunId : null, resumeToken, invitationCode);
        }
        catch
        {
            await LeaveWorld();
            throw;
        }
    }

    public async Task<ChangeRoomResultDto> ChangeRoom(ChangeRoomRequestDto request)
    {
        var result = Sessions.ChangeRoom(Context.ConnectionId, request.ExitId);
        if (!result.Success || result.Session is null || result.Snapshot is null)
        {
            return new ChangeRoomResultDto(false, result.Error ?? "Could not change room.", null);
        }

        var snapshot = await RoomTransfer.Publish(Sessions, Groups, Clients, Group, result.Session, result.OldRoomId!);
        return snapshot is null ? new(false, "Session not found.", null) : new(true, null, snapshot);
    }

    public async Task<MoveResultDto> RequestMove(RequestMoveDto request)
    {
        var session = Sessions.GetPlayer(Context.ConnectionId);
        if (session is null)
        {
            return new MoveResultDto(false, "Session not found. Please join room first.");
        }

        Point2D? start = request.Start is not null ? new Point2D(request.Start.X, request.Start.Y) : null;
        var moveResult = Sessions.RequestMove(Context.ConnectionId, new Point2D(request.Target.X, request.Target.Y), start);
        if (moveResult.AnimationChange is { } change)
            await Clients.Group(Group(change.RoomId)).SendAsync("ObjectStatesChanged", change);
        if (!moveResult.Success || moveResult.Waypoints is null || moveResult.Target is null)
        {
            return new MoveResultDto(false, moveResult.Error ?? "Move request rejected.");
        }

        var message = moveResult.ToMovementDto();
        await Clients.Group(Group(moveResult.RoomId!)).SendAsync("PlayerMoved", message);

        return new MoveResultDto(true, null);
    }

    public async Task<SendChatMessageResultDto> SendChatMessage(SendChatMessageRequestDto request)
    {
        var sessions = Sessions;
        if (sessions.GetPlayer(Context.ConnectionId) is not { } player)
            return new(false, "Player session not found. Please join room first.", null);
        await player.RoomMembership.WaitAsync();
        try
        {
            var result = sessions.SendChatMessage(Context.ConnectionId, request.Text, request.RoomId);
            if (!result.Success || result.Message is null)
                return new(false, result.Error ?? "Message rejected.", null);
            await Clients.Group(Group(result.Message.RoomId)).SendAsync("ChatMessageReceived", result.Message);
            return new(true, null, result.Message);
        }
        finally
        {
            player.RoomMembership.Release();
        }
    }

    public async Task<ObjectActionResultDto> RequestObjectAction(ObjectActionRequestDto request)
    {
        var result = Sessions.RequestObjectAction(Context.ConnectionId, request);
        if (result.Move is { } move)
            await Clients.Group(Group(move.RoomId!)).SendAsync("PlayerMoved", move.ToMovementDto());
        foreach (var change in result.Changes)
            await Clients.Group(Group(change.RoomId)).SendAsync("ObjectStatesChanged", change);
        if (result.Sound is { } sound)
            await Clients.Caller.SendAsync("ActionSound", sound.RoomId, sound.ObjectId, sound.ActionId);
        return new ObjectActionResultDto(result.Success, result.Error, result.ErrorCode, result.Pending);
    }

    public string? ExamineDetail(string roomId, string discoveryId) =>
        Sessions.ExamineDetail(Context.ConnectionId, roomId, discoveryId);

    public void CancelObjectApproach() => Sessions.CancelObjectApproach(Context.ConnectionId);

    public NpcDialogueResult RequestNpcDialogue(NpcDialogueRequest request) =>
        Sessions.RequestNpcDialogue(Context.ConnectionId, request, allowTours: CurrentWorld is not null);

    public void CancelNpcTour() => Sessions.CancelNpcTour(Context.ConnectionId);

    public void EndNpcDialogue(string approachId) => Sessions.EndNpcDialogue(Context.ConnectionId, approachId);

    public Task UpdateProgress(PointDto position, string direction, string state)
    {
        Sessions.UpdatePlayerProgress(Context.ConnectionId, new Point2D(position.X, position.Y), direction, state);
        return Task.CompletedTask;
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        await LeaveWorld();
        await base.OnDisconnectedAsync(exception);
    }

    public async Task LeaveWorld()
    {
        var runtime = CurrentWorld;
        var sessions = Sessions;
        try
        {
            if (sessions.GetPlayer(Context.ConnectionId) is { } player)
            {
                await player.RoomMembership.WaitAsync();
                try
                {
                    if (sessions.GetPlayer(Context.ConnectionId) == player && sessions.Leave(Context.ConnectionId) is { } left)
                    {
                        var group = runtime?.Group(left.RoomId) ?? left.RoomId;
                        var userLeft = new UserLeftDto(left.SessionId, left.DisplayName, left.RoomId);
                        await Clients.Group(group).SendAsync("UserLeft", userLeft);
                        await Groups.RemoveFromGroupAsync(Context.ConnectionId, group);
                    }
                }
                finally
                {
                    player.RoomMembership.Release();
                }
            }
        }
        finally
        {
            if (runtime?.RunId is not null) _worlds.ReleaseRun(runtime, Context.ConnectionId);
            Context.Items.Remove("world");
        }
    }
}
