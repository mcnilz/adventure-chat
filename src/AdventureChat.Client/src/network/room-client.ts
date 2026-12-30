import type {
  ChangeRoomResultDto,
  ChatMessageDto,
  JoinRoomRequestDto,
  JoinRoomResultDto,
  SoloSaveResultDto,
  MoveResultDto,
  PlayerMovedDto,
  Point,
  SendChatMessageResultDto,
  UserJoinedDto,
  UserLeftDto,
  ObjectStatesChangedDto,
  ObjectActionResultDto,
  ObjectActionFeedbackDto,
  DialogueOption,
  NpcDialogueResult,
  NpcTourStatus,
  RoomSnapshotDto,
} from '../types.js';
import type { HubConnection } from '@microsoft/signalr';

declare global {
  interface Window { signalR?: typeof import('@microsoft/signalr'); }
}

export interface RoomClientEvents {
  onUserJoined: (dto: UserJoinedDto) => void;
  onUserLeft: (dto: UserLeftDto) => void;
  onPlayerMoved: (dto: PlayerMovedDto) => void;
  onChatMessageReceived: (dto: ChatMessageDto) => void;
  onConnectionStatusChanged: (status: 'connected' | 'connecting' | 'disconnected') => void;
  onReconnected: () => Promise<void>;
  onObjectStatesChanged: (dto: ObjectStatesChangedDto) => void;
  onNpcMovement: (dto: import('../types.js').NpcMovementDto) => void;
  onNpcTourStatus: (dto: NpcTourStatus) => void;
  onNpcTourRoomChanging: () => void;
  onNpcTourRoomChanged: (snapshot: RoomSnapshotDto) => void;
  onActionSound: (room: string, object: string, action: string) => void;
  onObjectActionFeedback: (dto: ObjectActionFeedbackDto) => void;
  onWorldReset: () => void;
}

export class RoomNetworkClient {
  public connectionStatus: 'connected' | 'connecting' | 'disconnected' = 'disconnected';
  private hubConnection: HubConnection | null = null;

  public constructor(private readonly events: RoomClientEvents) {}

  public async connect(): Promise<boolean> {
    const signalR = typeof window !== 'undefined' ? window.signalR : null;
    if (!signalR) {
      console.warn('SignalR library not found on window. Running in standalone mode.');
      return false;
    }

    try {
      this.setStatus('connecting');
      this.hubConnection = new signalR.HubConnectionBuilder()
        .withUrl('/hub/room')
        .withAutomaticReconnect()
        .build();

      this.hubConnection.on('UserJoined', (dto: UserJoinedDto) => {
        this.events.onUserJoined(dto);
      });

      this.hubConnection.on('UserLeft', (dto: UserLeftDto) => {
        this.events.onUserLeft(dto);
      });

      this.hubConnection.on('PlayerMoved', (dto: PlayerMovedDto) => {
        this.events.onPlayerMoved(dto);
      });

      this.hubConnection.on('ChatMessageReceived', (dto: ChatMessageDto) => {
        this.events.onChatMessageReceived(dto);
      });
      this.hubConnection.on('ObjectStatesChanged', (dto: ObjectStatesChangedDto) => this.events.onObjectStatesChanged(dto));
      this.hubConnection.on('NpcMovement', (dto: import('../types.js').NpcMovementDto) => this.events.onNpcMovement(dto));
      this.hubConnection.on('NpcTourStatus', this.events.onNpcTourStatus);
      this.hubConnection.on('NpcTourRoomChanging', this.events.onNpcTourRoomChanging);
      this.hubConnection.on('NpcTourRoomChanged', this.events.onNpcTourRoomChanged);
      this.hubConnection.on('ActionSound', this.events.onActionSound);
      this.hubConnection.on('ObjectActionFeedback', (dto: ObjectActionFeedbackDto) => this.events.onObjectActionFeedback(dto));
      this.hubConnection.on('WorldReset', () => this.events.onWorldReset());

      this.hubConnection.onreconnecting(() => {
        this.setStatus('connecting');
      });

      this.hubConnection.onreconnected(async () => {
        await this.events.onReconnected();
      });

      this.hubConnection.onclose(() => {
        this.setStatus('disconnected');
      });

      await this.hubConnection.start();
      return true;
    } catch (e) {
      console.error('Failed to initialize SignalR connection:', e);
      this.setStatus('disconnected');
      return false;
    }
  }

  public disconnect(): void {
    if (this.hubConnection) {
      try {
        this.hubConnection.stop();
      } catch {
        // ignore disconnect errors
      }
    }
  }

  public setStatus(status: 'connected' | 'connecting' | 'disconnected'): void {
    this.connectionStatus = status;
    this.events.onConnectionStatusChanged(status);
  }

  public async leaveWorld(): Promise<void> {
    if (!this.hubConnection) return;
    try { await this.hubConnection.invoke('LeaveWorld'); }
    finally { await this.hubConnection.stop(); this.setStatus('disconnected'); }
  }

  public async joinRoom(request: JoinRoomRequestDto): Promise<JoinRoomResultDto> {
    if (!this.hubConnection) {
      return { success: false, error: 'No connection', snapshot: null };
    }

    try {
      const result: JoinRoomResultDto = await this.hubConnection.invoke('JoinRoom', request);

      if (result.success) {
        this.setStatus('connected');
      } else {
        this.setStatus('disconnected');
      }
      return result;
    } catch (e) {
      this.setStatus('disconnected');
      return { success: false, error: String(e), snapshot: null };
    }
  }

  public async saveSolo(): Promise<SoloSaveResultDto> {
    if (this.hubConnection && this.connectionStatus === 'connected') {
      try { return await this.hubConnection.invoke<SoloSaveResultDto>('SaveSolo'); }
      catch { return { savedGame: null, error: 'Speichern fehlgeschlagen. Bitte erneut versuchen.' }; }
    }
    return { savedGame: null, error: 'Zum Speichern bitte die Verbindung wiederherstellen.' };
  }

  public async changeRoom(exitId: string): Promise<ChangeRoomResultDto> {
    if (!this.hubConnection || this.connectionStatus !== 'connected') {
      return { success: false, error: 'Not connected', snapshot: null };
    }

    try {
      const result: ChangeRoomResultDto = await this.hubConnection.invoke('ChangeRoom', {
        exitId,
      });
      return result;
    } catch (e) {
      return { success: false, error: String(e), snapshot: null };
    }
  }

  public async requestMove(start: Point, target: Point): Promise<MoveResultDto> {
    if (!this.hubConnection || this.connectionStatus !== 'connected') {
      return { success: false, error: 'Not connected' };
    }

    try {
      const result: MoveResultDto = await this.hubConnection.invoke('RequestMove', {
        start: { x: start.x, y: start.y },
        target: { x: target.x, y: target.y },
      });
      return result;
    } catch (e) {
      return { success: false, error: String(e) };
    }
  }

  public async requestObjectAction(roomId: string, objectId: string, actionId: string, expectedRevision: number,
    approach: boolean, useItem?: string): Promise<ObjectActionResultDto> {
    if (!this.hubConnection || this.connectionStatus !== 'connected') return { success: false, error: 'Nicht verbunden.' };
    try { return await this.hubConnection.invoke('RequestObjectAction', { roomId, objectId, actionId, expectedRevision, approach, useItem }) as ObjectActionResultDto; }
    catch (error) { return { success: false, error: String(error) }; }
  }

  public async examineDetail(roomId: string, discoveryId: string): Promise<string> {
    if (!this.hubConnection || this.connectionStatus !== 'connected') return 'Nicht verbunden.';
    try {
      const reply = await this.hubConnection.invoke<string | null>('ExamineDetail', roomId, discoveryId);
      return reply ?? 'Das kann ich hier nicht untersuchen.';
    } catch {
      return 'Die Untersuchung ist fehlgeschlagen.';
    }
  }

  public async cancelObjectApproach(): Promise<void> {
    if (!this.hubConnection || this.connectionStatus !== 'connected') return;
    try { await this.hubConnection.invoke('CancelObjectApproach'); }
    catch { /* A disconnected session has no pending approach. */ }
  }

  public async requestNpcDialogue(roomId: string, npcId: string, choice?: DialogueOption,
    approachId?: string, prepare = false): Promise<NpcDialogueResult> {
    if (!this.hubConnection || this.connectionStatus !== 'connected') {
      return { error: 'Nicht verbunden.', options: null, tooFar: false, selected: null, tourStarted: false };
    }
    try { return await this.hubConnection.invoke<NpcDialogueResult>('RequestNpcDialogue', { roomId, npcId, choice, approachId, prepare }); }
    catch { return { error: 'Das Gespräch konnte nicht geladen werden.', options: null, tooFar: false, selected: null, tourStarted: false }; }
  }

  public async endNpcDialogue(approachId: string): Promise<void> {
    if (this.connectionStatus !== 'connected' || !this.hubConnection) return;
    try { await this.hubConnection.invoke('EndNpcDialogue', approachId); }
    catch { /* Room departure or disconnection also releases the NPC. */ }
  }

  public async cancelNpcTour(): Promise<boolean> {
    if (!this.hubConnection || this.connectionStatus !== 'connected') return false;
    try {
      await this.hubConnection.invoke('CancelNpcTour');
      return true;
    } catch {
      return false;
    }
  }

  public async sendChatMessage(text: string, roomId?: string): Promise<SendChatMessageResultDto> {
    if (!this.hubConnection || this.connectionStatus !== 'connected') {
      return { success: false, error: 'Nicht mit dem Server verbunden.', message: null };
    }

    try {
      const result: SendChatMessageResultDto = await this.hubConnection.invoke('SendChatMessage', {
        text,
        roomId,
      });
      return result;
    } catch (e) {
      return { success: false, error: String(e), message: null };
    }
  }

  public async calculatePathFallback(roomId: string, start: Point, target: Point): Promise<{ success: boolean; waypoints?: Point[]; error?: string }> {
    try {
      const response = await fetch(`/api/rooms/${roomId}/path`, {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json',
        },
        body: JSON.stringify({
          start,
          target,
        }),
      });

      if (!response.ok) {
        const errData = await response.json().catch(() => ({}));
        return { success: false, error: errData.error || 'Server rejected target' };
      }

      const data = await response.json();
      if (!data.success || !Array.isArray(data.waypoints) || data.waypoints.length === 0) {
        return { success: false, error: data.error || 'No path found' };
      }

      return { success: true, waypoints: data.waypoints };
    } catch (e) {
      return { success: false, error: String(e) };
    }
  }
}
