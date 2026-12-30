using AdventureChat.Server.Models;

namespace AdventureChat.Server.Services;

public interface IRoomService
{
    RoomDefinition? GetRoom(string roomId);
    IReadOnlyList<RoomDefinition> GetAllRooms();
    void RegisterOrUpdateRoom(RoomDefinition room);
    void ReloadRooms();
}

public sealed class RoomService : IRoomService
{
    private static readonly RoomDefinition DefaultLounge = new(
        Id: "lounge",
        Name: "Lounge",
        Width: 640,
        Height: 360,
        BackgroundUrl: "assets/images/lounge.png",
        SpawnPoint: new Point2D(120, 300),
        Geometry: new RoomGeometry(
            OuterBoundary: new Polygon([
                new Point2D(40, 240),
                new Point2D(300, 220),
                new Point2D(600, 240),
                new Point2D(600, 345),
                new Point2D(40, 345)
            ]),
            Obstacles: [
                new Polygon([
                    new Point2D(250, 255),
                    new Point2D(390, 255),
                    new Point2D(390, 310),
                    new Point2D(250, 310)
                ])
            ]
        ),
        Spawns: [
            new RoomSpawn("entry", new Point2D(120, 300)),
            new RoomSpawn("from-garden", new Point2D(540, 300))
        ],
        Exits: [
            new RoomExit(
                "to-garden",
                new Point2D(580, 300),
                45.0,
                "garden",
                "from-lounge",
                new Rect2D(535, 75, 80, 260),
                "Tavernen-Garten"
            )
        ],
        Notes: "Der gemütliche Gastraum der Taverne."
    );

    private static readonly RoomDefinition DefaultGarden = new(
        Id: "garden",
        Name: "Tavernen-Garten",
        Width: 640,
        Height: 360,
        BackgroundUrl: "assets/images/garden.png",
        SpawnPoint: new Point2D(80, 300),
        Geometry: new RoomGeometry(
            OuterBoundary: new Polygon([
                new Point2D(40, 240),
                new Point2D(600, 240),
                new Point2D(600, 345),
                new Point2D(40, 345)
            ]),
            Obstacles: [
                new Polygon([
                    new Point2D(260, 260),
                    new Point2D(380, 260),
                    new Point2D(380, 310),
                    new Point2D(260, 310)
                ])
            ]
        ),
        Spawns: [
            new RoomSpawn("entry", new Point2D(80, 300)),
            new RoomSpawn("from-lounge", new Point2D(80, 300))
        ],
        Exits: [
            new RoomExit(
                "to-lounge",
                new Point2D(60, 300),
                45.0,
                "lounge",
                "from-garden",
                new Rect2D(25, 95, 75, 240),
                "Lounge"
            )
        ],
        Notes: "Der lauschige Gartenbereich hinter der Taverne."
    );

    private readonly IContentPathProvider? _pathProvider;
    private readonly IRoomYamlSerializer? _yamlSerializer;
    private readonly IRoomValidator? _validator;
    private readonly WorldPackage? _world;
    private readonly Dictionary<string, RoomDefinition> _rooms = new(StringComparer.OrdinalIgnoreCase);
    private readonly object _lock = new();

    // Editor saves replace whole definitions. Keep each run on a consistent set until reset.
    internal RoomService(IReadOnlyList<RoomDefinition> definitions)
    {
        foreach (var room in definitions) _rooms.Add(room.Id, room);
    }

    public RoomService(IContentPathProvider? pathProvider = null, IRoomYamlSerializer? yamlSerializer = null, IRoomValidator? validator = null, WorldPackage? world = null)
    {
        _pathProvider = pathProvider;
        _yamlSerializer = yamlSerializer;
        _validator = validator;
        _world = world;

        if (world is not null)
        {
            foreach (var dto in world.LoadRooms())
            {
                var room = dto.ToRoomDefinition();
                _rooms.Add(room.Id, WithWorldAsset(room));
            }
            return;
        }

        // Seed with built-in defaults
        _rooms[DefaultLounge.Id] = DefaultLounge;
        _rooms[DefaultGarden.Id] = DefaultGarden;

        ReloadRooms();
    }

    public RoomDefinition? GetRoom(string roomId)
    {
        lock (_lock)
        {
            return _rooms.GetValueOrDefault(roomId);
        }
    }

    public IReadOnlyList<RoomDefinition> GetAllRooms()
    {
        lock (_lock)
        {
            return _rooms.Values.ToList();
        }
    }

    public void RegisterOrUpdateRoom(RoomDefinition room)
    {
        ArgumentNullException.ThrowIfNull(room);
        lock (_lock)
        {
            _rooms[room.Id] = WithWorldAsset(room);
        }
    }

    public void ReloadRooms()
    {
        if (_world is not null)
        {
            var rooms = _world.LoadRooms().Select(dto => dto.ToRoomDefinition()).ToList();
            lock (_lock)
            {
                _rooms.Clear();
                foreach (var room in rooms) _rooms.Add(room.Id, WithWorldAsset(room));
            }
            return;
        }
        if (_pathProvider is null || _yamlSerializer is null)
        {
            return;
        }

        var roomsDir = _pathProvider.GetRoomsDirectory();
        if (!Directory.Exists(roomsDir))
        {
            return;
        }

        var yamlFiles = Directory.GetFiles(roomsDir, "*.yaml");
        var candidates = new List<(string File, RoomYamlDto Dto)>();
        foreach (var file in yamlFiles)
        {
            try
            {
                var yaml = File.ReadAllText(file);
                var dto = _yamlSerializer.Deserialize(yaml);
                var json = YamlJsonConverter.Convert(yaml);
                var schema = _validator?.ValidateJson(json);
                var validation = _validator?.Validate(dto);
                if (schema is { IsValid: false } || validation is { IsValid: false })
                    throw new InvalidOperationException(string.Join("; ", (schema?.Errors ?? []).Concat(validation?.Errors ?? [])));
                candidates.Add((file, dto));
            }
            catch (Exception ex) { throw new InvalidOperationException($"Invalid room file '{file}': {ex.Message}", ex); }
        }
        if (candidates.Count > 0 && _validator is not null)
        {
            var world = _validator.ValidateWorld(candidates.Select(c => c.Dto).ToList());
            if (!world.IsValid) throw new InvalidOperationException($"Invalid world ({string.Join(", ", candidates.Select(c => c.File))}): {string.Join("; ", world.Errors)}");
        }
        lock (_lock)
        {
            foreach (var candidate in candidates)
                _rooms[candidate.Dto.Id] = candidate.Dto.ToRoomDefinition();
        }
    }

    private RoomDefinition WithWorldAsset(RoomDefinition room)
    {
        if (_world is null) return room;
        const string prefix = "assets/images/";
        var background = room.BackgroundUrl;
        if (background.StartsWith(prefix, StringComparison.Ordinal))
            background = $"/world-assets/{Uri.EscapeDataString(_world.Id)}/images/{background[prefix.Length..]}";
        return room with
        {
            BackgroundUrl = background,
            Details = room.Details?.Select(d => d with { Document = ConvertDocument(d.Document) }).ToList(),
            Objects = room.Objects?.Select(o => o with { Image = Asset(o.Image), Interaction = ConvertInteraction(o.Interaction) }).ToList(),
            SpawnPoint = room.Id == _world.StartRoom ? room.GetSpawnPosition(_world.StartSpawn) : room.SpawnPoint
        };

        string Asset(string path) => $"/world-assets/{Uri.EscapeDataString(_world.Id)}/images/{path[prefix.Length..]}";
        ReadableDocument? ConvertDocument(ReadableDocument? document) => document is null ? null :
            new(document.Pages.Select(page => page.Image is null ? page : page with { Image = Asset(page.Image) }).ToList());

        ObjectInteraction? ConvertInteraction(ObjectInteraction? interaction) => interaction is null ? null : new ObjectInteraction
        {
            Name = interaction.Name, InitialState = interaction.InitialState, UsePoint = interaction.UsePoint,
            UseRadius = interaction.UseRadius, Actions = interaction.Actions.Select(ConvertAction).ToList(),
            Transitions = interaction.Transitions?.Select(t => new ObjectTransition
            {
                From = t.From, To = t.To, DurationMs = t.DurationMs,
                Frames = t.Frames?.Select(frame => frame with { Image = Asset(frame.Image) }).ToList(),
                Sprites = t.Sprites?.ToDictionary(pair => pair.Key, pair => Asset(pair.Value))
            }).ToList(),
            States = interaction.States.Select(s => new ObjectState
            {
                Id = s.Id, Name = s.Name, Image = Asset(s.Image), Position = s.Position, Size = s.Size, DepthY = s.DepthY,
                Obstacles = s.Obstacles, BlockedExits = s.BlockedExits, TargetName = s.TargetName,
                InventoryItem = s.InventoryItem is { } item ? item with
                {
                    Image = Asset(item.Image), Document = ConvertDocument(item.Document)
                } : null
            }).ToList()
        };
        ObjectAction ConvertAction(ObjectAction action) => new()
        {
            Id = action.Id, Name = action.Name, From = action.From, To = action.To, Effects = action.Effects,
            NpcReaction = action.NpcReaction, UseItem = action.UseItem, GiveToNpc = action.GiveToNpc,
            Requirements = action.Requirements, GrantDiscovery = action.GrantDiscovery,
            ActorAnimation = action.ActorAnimation is not { } animation ? null : new()
            {
                Point = animation.Point, Direction = animation.Direction, DurationMs = animation.DurationMs,
                Sprites = animation.Sprites?.ToDictionary(pair => pair.Key, pair => Asset(pair.Value))
            }
        };
    }
}

public sealed class RoomStartupValidation(IRoomService rooms) : IHostedService
{
    public Task StartAsync(CancellationToken cancellationToken)
    {
        _ = rooms.GetAllRooms();
        return Task.CompletedTask;
    }
    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
