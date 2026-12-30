import { forgetRun, rememberRun } from './state/solo-run.js';
import { npcActorId } from './state/npc-cast.js';
import { DEFAULT_ROOM } from './constants.js';
import type { InputHandler } from './input/input-handler.js';
import type { ConfirmedAction } from './input/object-action-flow.js';
import type { ChooseDialogueOption } from './input/npc-dialogue-flow.js';
import { NpcTourFlow } from './input/npc-tour-flow.js';
import { PlayerInteractions, type InteractionEvents } from './input/player-interactions.js';
import { PlayerNavigation } from './input/player-navigation.js';
import { RoomNetworkClient } from './network/room-client.js';
import { RoomRenderer } from './rendering/renderer.js';
import { updateCharacterMovement } from './simulation/movement.js';
import { RoomState } from './state/room-state.js';
import type {
  Character,
  CharacterCatalog,
  ChatMessageDto,
  DialogueOption,
  NpcPresence,
  NpcTourStatus,
  PlayEntry,
  Point,
  RoomDefinition,
  RoomExit,
  RoomSnapshotDto,
  SendChatMessageResultDto,
  InteractionVerb,
} from './types.js';

export { DEFAULT_ROOM } from './constants.js';

export class AdventureGame implements InteractionEvents {
  public readonly state: RoomState;
  public readonly networkClient: RoomNetworkClient;
  public readonly renderer: RoomRenderer;
  public readonly inputHandler: InputHandler;

  public onChatMessage?: (message: ChatMessageDto) => void;
  public onConnectionStatusChanged?: (status: 'connected' | 'connecting' | 'disconnected') => void;
  public onRoomChanged?: (room: RoomDefinition) => void;
  public onStopped?: () => void;
  public onLocalMotion?: (foot: Point, moved: boolean, seconds: number) => void;
  public onActionChanged?: (actionText: string) => void;
  public onActionFeedback?: (text: string) => void;
  public onWorldUnavailable?: (message: string) => void;
  public onGroupJoined?: (code: string) => void;
  public onObjectsChanged?: () => void;
  public onInventorySelectionChanged?: () => void;
  public onRead?: NonNullable<InteractionEvents['onRead']>;
  public onObjectActionConfirmed?: (action: ConfirmedAction) => void;
  public onActionSound?: (objectId: string, actionId: string) => void;
  public onVerbSelected?: (verb: InteractionVerb) => void;
  public onDialogueOpened?: (npc: NpcPresence, options: readonly DialogueOption[], choose: ChooseDialogueOption) => void;
  public onDialogueClosed?: () => void;
  public onTourStatus?: (status: NpcTourStatus) => void;
  private readonly tour: NpcTourFlow;
  private readonly interactions: PlayerInteractions;
  private readonly navigation: PlayerNavigation;

  private lastTimestamp = 0;
  private isRunning = false;
  private animationFrameId: number | null = null;
  private changingRoom = false;
  private pendingEvents: Array<() => void> = [];

  public constructor(
    canvas: HTMLCanvasElement,
    initialRoom: RoomDefinition = DEFAULT_ROOM,
    playerName?: string,
    private readonly worldId?: string,
    private readonly characterId?: string,
    characterCatalog?: CharacterCatalog,
    legacyActionFallback = true,
    private entry: PlayEntry = { playMode: null }
  ) {
    this.state = new RoomState(initialRoom, playerName, characterCatalog);
    this.renderer = new RoomRenderer(canvas, this.state.room);

    this.state.onRoomChanged = room => {
      this.renderer.setRoom(room);
      this.interactions.roomChanged();
      this.onRoomChanged?.(room);
    };
    this.state.onChatMessage = message => this.onChatMessage?.(message);
    this.state.onObjectsChanged = () => {
      this.interactions.reconcileInventory();
      this.renderer.updateRoomState(this.state.room);
      this.onObjectsChanged?.();
    };
    this.state.onNavigationStopped = () => this.interactions.navigationStopped();
    this.state.onHeldPoseStarted = () => this.interactions.heldPoseStarted();

    this.networkClient = new RoomNetworkClient({
      onUserJoined: dto => this.dispatchRoomEvent(() => {
        if (dto.roomId === this.room.id) this.state.addOrUpdateRemotePlayer(dto.player);
      }),
      onUserLeft: dto => this.dispatchRoomEvent(() => {
        if (dto.roomId === this.room.id) this.state.removeRemotePlayer(dto.sessionId);
      }),
      onPlayerMoved: (dto) => this.dispatchRoomEvent(() => this.state.handlePlayerMoved(dto)),
      onChatMessageReceived: (dto) => this.dispatchRoomEvent(() => this.state.handleChatMessage(dto)),
      onObjectStatesChanged: (dto) => this.dispatchRoomEvent(() => this.state.handleObjectStates(dto)),
      onNpcMovement: dto => this.dispatchRoomEvent(() => this.state.handleNpcMovement(dto)),
      onNpcTourStatus: status => this.tour.update(status),
      onNpcTourRoomChanging: () => this.tour.beginRoomChange(),
      onNpcTourRoomChanged: snapshot => this.tour.finishRoomChange(snapshot),
      onActionSound: (room, object, action) => {
        if (this.room.id === room) this.onActionSound?.(object, action);
      },
      onObjectActionFeedback: ({ roomId, message }) => {
        if (this.room.id !== roomId) return;
        this.interactions.objectFeedback(message);
      },
      onWorldReset: () => {
        if (this.worldId) forgetRun(this.worldId);
        this.onWorldUnavailable?.('Die Welt wurde geändert und neu gestartet. Bitte erneut beitreten.');
      },
      onConnectionStatusChanged: (status) => {
        if (status !== 'connected') {
          if (this.tour.changingRoom) this.pendingEvents.length = 0;
          this.tour.interrupt();
          this.interactions.disconnected();
        }
        this.onConnectionStatusChanged?.(status);
      },
      onReconnected: async () => {
        try { await this.joinRoom(); }
        catch (error) { this.networkClient.setStatus('disconnected'); this.onWorldUnavailable?.(String(error)); }
      },
    });

    this.tour = new NpcTourFlow(() => this.state.sessionId, (status, starting) => {
      if (starting) {
        this.state.pendingExit = null;
        this.interactions.cancelDialogue();
      }
      if (status.speech) {
        this.renderer.setDialogueBubble(npcActorId(status.speech.npcId), {
          text: status.message, startTime: performance.now(), duration: status.speech.durationMs, spoken: true
        }, false);
      } else if (!status.active) {
        this.renderer.setDialogueBubble('', null);
      }
      this.onTourStatus?.(status);
    }, snapshot => {
      this.applyRoomSnapshot(snapshot);
      this.applyPendingRoomEvents();
    });

    this.navigation = new PlayerNavigation(this.state, this.networkClient, this.renderer,
      this.tour, exitId => this.changeRoom(exitId), worldId);
    this.interactions = new PlayerInteractions(canvas, {
      state: this.state, network: this.networkClient, renderer: this.renderer, navigation: this.navigation,
      tourActive: () => this.tour.active, changingRoom: () => this.changingRoom, legacyActionFallback
    }, this);
    this.inputHandler = this.interactions.inputHandler;
  }

  public selectVerb(verb: InteractionVerb): void { this.interactions.selectVerb(verb); }
  public chooseItem(id: string, inspect = false): void { this.interactions.chooseItem(id, inspect); }
  public get selectedInventoryItem(): string | undefined { return this.interactions.selectedInventoryItem; }
  public chooseVerb(verb: InteractionVerb): void { this.interactions.chooseVerb(verb); }
  public closeNpcDialogue(): void { this.interactions.closeNpcDialogue(); }

  // --- Properties for backwards compatibility with tests and callers ---
  public get room(): RoomDefinition { return this.state.room; }

  public set room(val: RoomDefinition) {
    this.state.room = val;
    this.state.npcCast.setRoom(val);
    this.renderer.setRoom(val);
  }

  public get character(): Character { return this.state.character; }

  public get remotePlayers(): Map<string, Character> { return this.state.remotePlayers; }

  public get chatMessages(): ChatMessageDto[] { return this.state.chatMessages; }

  public get sessionId(): string { return this.state.sessionId; }
  public set sessionId(val: string) { this.state.setSessionId(val); }

  public get playerName(): string { return this.state.playerName; }
  public set playerName(val: string) {
    this.state.playerName = val;
    this.state.character.name = val;
  }

  public get pendingExit(): RoomExit | null { return this.state.pendingExit; }
  public set pendingExit(val: RoomExit | null) { this.state.pendingExit = val; }

  public get connectionStatus(): 'connected' | 'connecting' | 'disconnected' { return this.networkClient.connectionStatus; }

  public setConnectionStatus(status: 'connected' | 'connecting' | 'disconnected'): void {
    this.networkClient.setStatus(status);
  }

  // --- Lifecycle Methods ---
  public async start(): Promise<void> {
    if (this.isRunning) return;
    this.isRunning = true;
    this.lastTimestamp = performance.now();
    this.loop = this.loop.bind(this);
    this.animationFrameId = requestAnimationFrame(this.loop);

    const connected = await this.networkClient.connect();
    if (!connected && this.worldId) throw new Error('Verbindung zur gewählten Welt fehlgeschlagen.');
    if (connected) {
      await this.joinRoom();
    }
  }

  public stop(): void {
    this.isRunning = false;
    this.onStopped?.();
    this.interactions.stop();
    if (this.animationFrameId !== null) {
      cancelAnimationFrame(this.animationFrameId);
      this.animationFrameId = null;
    }
    this.networkClient.disconnect();
  }

  private async joinRoom(): Promise<void> {
    this.changingRoom = true;
    try {
      const response = await fetch(this.worldId ? `/api/worlds/${encodeURIComponent(this.worldId)}/start` : '/api/world/start');
      if (!response.ok) throw new Error('Weltstart konnte nicht geladen werden.');
      const start = await response.json() as { roomId: string; external: boolean };
      const roomId = this.worldId || start.external ? start.roomId : this.state.room.id;
      const request = {
        roomId, displayName: this.state.playerName,
        worldId: this.worldId ?? null, characterId: this.state.character.characterId ?? this.characterId ?? null,
        ...this.entry
      };
      let result = await this.networkClient.joinRoom(request);
      // A reload can briefly overlap the old connection's disconnect processing.
      if (!result.success && this.entry.playMode === 'solo' && this.entry.runId) {
        await new Promise(resolve => setTimeout(resolve, 750));
        result = await this.networkClient.joinRoom(request);
      }
      if (!result.success) throw new Error(result.error ?? 'Weltbeitritt fehlgeschlagen.');
      if (this.entry.playMode === 'solo' && this.worldId)
        this.entry = { playMode: 'solo', ...rememberRun(this.worldId, result) };
      if (this.entry.playMode === 'group') {
        if (!result.invitationCode) throw new Error('Der Einladungscode für die Gruppe fehlt.');
        this.entry = { playMode: 'group', invitationCode: result.invitationCode };
        this.onGroupJoined?.(result.invitationCode);
      }
      if (result.snapshot) {
        this.applyRoomSnapshot(result.snapshot);
        this.state.chatMessages.length = 0;
        if (result.snapshot.recentMessages) {
          for (const msg of result.snapshot.recentMessages) {
            this.state.chatMessages.push(msg);
            this.onChatMessage?.(msg);
          }
        }
      }
    } finally {
      this.changingRoom = false;
      this.applyPendingRoomEvents();
    }
  }

  public async changeRoom(exitId: string): Promise<boolean> {
    if (this.changingRoom || this.tour.active) return false;
    this.changingRoom = true;
    try {
      const result = await this.networkClient.changeRoom(exitId);
      if (result.success && result.snapshot) {
        this.applyRoomSnapshot(result.snapshot);
        return true;
      }
      return false;
    } finally {
      this.changingRoom = false;
      this.applyPendingRoomEvents();
    }
  }

  private dispatchRoomEvent(event: () => void): void {
    if (this.changingRoom || this.tour.changingRoom) this.pendingEvents.push(event);
    else event();
  }

  private applyPendingRoomEvents(): void {
    for (const event of this.pendingEvents.splice(0)) event();
  }

  public applyRoomSnapshot(snapshot: RoomSnapshotDto): void {
    this.state.applySnapshot(snapshot);
  }

  public async sendChatMessage(text: string): Promise<SendChatMessageResultDto> {
    return this.networkClient.sendChatMessage(text, this.room.id);
  }

  // --- Movement & Target Navigation ---
  public setTarget(target: Point): Promise<{ accepted: boolean; waypoints?: Point[]; error?: string }> {
    return this.navigation.setTarget(target);
  }

  public applyPath(waypoints: Point[]): void { this.navigation.applyPath(waypoints); }

  // --- Input & Hit Testing Delegation ---
  public screenToLogical(clientX: number, clientY: number): Point {
    return this.inputHandler.screenToLogical(clientX, clientY);
  }

  public findClickedExit(point: Point): RoomExit | null {
    return this.inputHandler.findClickedExit(point);
  }

  public handleMouseMove(clientX: number, clientY: number): void {
    this.inputHandler.handleMouseMove(clientX, clientY);
  }

  public handleMouseLeave(): void {
    this.inputHandler.handleMouseLeave();
  }

  public async handleCanvasClick(
    clientX: number,
    clientY: number
  ): Promise<{ accepted: boolean; point: Point; waypoints?: Point[] }> {
    const res = await this.inputHandler.handleCanvasClick(clientX, clientY);
    return { accepted: true, point: res.point };
  }

  // --- Game Loop & Simulation Update ---
  public update(deltaSeconds: number): void {
    if (deltaSeconds <= 0) return;

    const before = this.character.position;
    updateCharacterMovement(this.character, deltaSeconds);
    const foot = this.character.position;
    this.onLocalMotion?.(foot, before.x !== foot.x || before.y !== foot.y,
      this.connectionStatus === 'connected' && !this.changingRoom && !this.tour.changingRoom ? deltaSeconds : 0);
    for (const remote of this.remotePlayers.values()) updateCharacterMovement(remote, deltaSeconds);
    this.interactions.update();
    this.navigation.update();
  }

  private loop(timestamp: number): void {
    if (!this.isRunning) return;

    const deltaSeconds = (timestamp - this.lastTimestamp) / 1000;
    this.lastTimestamp = timestamp;

    this.update(deltaSeconds);
    this.state.npcCast.advance(deltaSeconds);
    this.state.expireSpeechBubbles(timestamp);
    this.renderer.render(
      this.state.character,
      [...this.state.remotePlayers.values(), ...this.state.npcCast.characters],
      this.networkClient.connectionStatus
    );
    this.inputHandler.refreshHover();

    this.animationFrameId = requestAnimationFrame(this.loop);
  }
}
