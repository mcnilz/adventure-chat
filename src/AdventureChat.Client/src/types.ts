export interface Point {
  readonly x: number;
  readonly y: number;
}

export interface RoomGeometry {
  readonly outerBoundary: ReadonlyArray<Point>;
  readonly obstacles: ReadonlyArray<ReadonlyArray<Point>>;
}

export type FacingDirection = 'left' | 'right' | 'up' | 'down';
export type Direction = FacingDirection;
export type CharacterState = 'idle' | 'walk';

export type SpeechGesture = 'wave';

export interface SpeechBubble {
  readonly spoken?: boolean;
  readonly observation?: boolean;
  readonly gesture?: SpeechGesture | null;
  readonly text: string;
  readonly startTime: number;
  readonly duration: number; // in milliseconds (e.g. 6000ms = 6s)
}

export interface CharacterAppearance {
  readonly id: string;
  readonly name: string;
  readonly imageUrl: string;
  readonly topDownImageUrl: string | null;
  readonly npcOnly: boolean;
  readonly speechImageUrl: string | null;
  readonly topDownSpeechImageUrl: string | null;
  readonly waveImageUrl: string | null;
  readonly frameWidth: number;
  readonly frameHeight: number;
}
export interface CharacterCatalog {
  readonly defaultCharacterId: string | null;
  readonly characters: ReadonlyArray<CharacterAppearance>;
}

export interface Character {
  actorAnimation?: ActorAnimationDto & { readonly startedAt: number } | null;
  appearance?: CharacterAppearance | undefined;
  characterId?: string | null | undefined;
  id: string;
  name: string;
  position: Point;
  target: Point | null;
  waypoints: Point[];
  state: CharacterState;
  facing: FacingDirection;
  speed: number; // logical pixels per second
  walkFrame: number;
  frameTimer: number;
  speechBubble?: SpeechBubble | null;
}

export interface RoomSpawn {
  readonly id: string;
  readonly position: Point;
}

export interface Rect {
  readonly x: number;
  readonly y: number;
  readonly width: number;
  readonly height: number;
}

export interface RoomExit {
  readonly id: string;
  readonly position: Point;
  readonly radius?: number;
  readonly bounds?: Rect;
  readonly label?: string;
  readonly targetRoomId: string;
  readonly targetSpawnId: string;
}

export interface RoomViewport {
  width: number;
  height: number;
  scrollMode: 'horizontal';
}

export interface RoomObject {
 readonly id: string;
 readonly image: string;
 readonly position: Point;
 readonly size: { readonly width: number; readonly height: number };
 readonly depthY: number;
 readonly interaction?: ObjectInteraction | null;
 readonly usePoints?: ReadonlyArray<Point> | null;
}

export interface RenderedRoomObject extends RoomObject {
 readonly movement?: ObjectMovement | null;
}

export interface ObjectInteraction {
 readonly name: string;
 readonly initialState: string;
 readonly usePoint?: Point | null;
 readonly useRadius: number;
 readonly states: ReadonlyArray<ObjectAppearance>;
 readonly actions: ReadonlyArray<ObjectAction>;
 readonly transitions?: ReadonlyArray<ObjectTransition> | null;
}
export interface TransitionFrame {
  readonly image: string;
  readonly durationMs: number;
}
export interface ObjectTransition {
  readonly frames?: readonly TransitionFrame[] | null;
  readonly sprites?: Readonly<Record<string, string>> | null;
 readonly from: string;
 readonly to: string;
 readonly durationMs: number;
}
export interface ObjectMovement {
  readonly sequence?: ObjectTransition | undefined;
  readonly actorId?: string | null | undefined;
 readonly from: ObjectAppearance;
 readonly startedAtMs: number;
 readonly startTime: number;
 readonly durationMs: number;
}
export interface DocumentPage {
  readonly text?: string | null;
  readonly image?: string | null;
}

export interface ReadingDocument { readonly pages: readonly DocumentPage[] }

export interface InventoryItem {
  readonly id: string;
  readonly name: string;
  readonly description: string;
  readonly image: string;
  readonly document?: ReadingDocument | null;
}
export interface ActionAlternative {
  readonly room?: string | null;
  readonly object?: string | null;
  readonly state?: string | null;
  readonly item?: string | null;
  readonly discovery?: string | null;
}
export interface ActionRequirement {
  readonly hint: string;
  readonly anyOf: readonly ActionAlternative[];
}
export interface ObjectAction {
  readonly requirements?: readonly ActionRequirement[] | null;
  readonly grantDiscovery?: string | null;
 readonly useItem?: string | null;
  readonly giveToNpc?: string | null;
 readonly id: string;
 readonly name: string;
 readonly from: string;
 readonly to: string;
 readonly effects?: ReadonlyArray<{ readonly room: string; readonly object: string; readonly state: string }> | null;
 readonly actorAnimation?: ObjectActorAnimation | null;
 readonly npcReaction?: { readonly npc: string; readonly position: Point } | null;
}
export interface ObjectActorAnimation {
 readonly point: number;
 readonly direction: FacingDirection;
 readonly durationMs?: number | null;
 readonly sprites?: Readonly<Record<string, string>> | null;
}
export interface ActorAnimationDto {
 readonly image: string | null;
 readonly durationMs: number | null;
 readonly elapsedMs: number;
}
export type InteractionVerb = 'walk' | 'take' | 'give' | 'open' | 'close' | 'pull' | 'push' | 'use' | 'talk' | 'look';
export interface NpcPresence {
  readonly id: string;
  readonly name: string;
  readonly characterId: string;
  readonly position: Point;
  readonly talkPoint: Point;
  readonly motion?: { readonly direction: Direction; readonly route: readonly Point[] } | null;
}
export interface NpcMovementDto {
  readonly roomId: string;
  readonly sample: number;
  readonly npcs: readonly NpcPresence[];
}
export interface NpcTourStatus {
  readonly sessionId: string;
  readonly active: boolean;
  readonly message: string;
  readonly speech: { readonly npcId: string; readonly durationMs: number } | null;
}
export interface DialogueLine {
  readonly speaker: 'player' | 'npc';
  readonly text: string;
}

export interface DialogueOption {
  readonly topic?: string | null;
  readonly next?: string | null;
  readonly lines?: readonly DialogueLine[] | null;
  readonly id: string;
  readonly text: string;
  readonly reply: string;
  readonly gesture: SpeechGesture | null;
}
export interface NpcDialogueResult {
  readonly error: string | null;
  readonly options: readonly DialogueOption[] | null;
  readonly tooFar: boolean;
  readonly selected: DialogueOption | null;
  readonly talkPoint?: Point | null;
  readonly tourStarted: boolean;
}
export interface ObjectAppearance {
 readonly targetName?: string | null;
 readonly inventoryItem?: InventoryItem | null;
 readonly obstacles?: ReadonlyArray<{ readonly id: string; readonly points: ReadonlyArray<Point> }> | null;
 readonly blockedExits?: ReadonlyArray<string> | null;
 readonly id: string;
 readonly name: string;
 readonly image: string;
 readonly position: Point;
 readonly size: { readonly width: number; readonly height: number };
 readonly depthY: number;
}
export interface ObjectStateDto {
 readonly objectId: string;
 readonly stateId: string;
 readonly transition?: {
    readonly actorId?: string | null;
  readonly from: string;
  readonly startedAtMs: number;
  readonly durationMs: number;
  readonly elapsedMs: number;
 } | null;
}
export interface PreviewObjectStates { readonly roomId: string; readonly states: ReadonlyArray<ObjectStateDto> }
export interface ObjectStatesChangedDto {
 readonly inventory?: ReadonlyArray<InventoryItem> | null;
 readonly roomId: string;
 readonly revision: number;
 readonly states: ReadonlyArray<ObjectStateDto>;
 readonly geometry?: RoomGeometry | null;
 readonly exits?: ReadonlyArray<RoomExit> | null;
 readonly players?: ReadonlyArray<PlayerDto> | null;
 readonly stoppedSessions?: ReadonlyArray<string> | null;
 readonly npcMovement?: NpcMovementDto | null;
}

export interface DepthScale {
  readonly back: { readonly y: number; readonly factor: number };
  readonly front: { readonly y: number; readonly factor: number };
}

export interface RoomDetail {
  readonly document?: ReadingDocument | null;
  readonly discovery?: { readonly id: string; readonly knownDescription: string } | null;
  readonly x: number; readonly y: number; readonly width: number; readonly height: number;
  readonly name: string; readonly description: string;
  readonly replies?: Readonly<Partial<Record<'take' | 'open' | 'close' | 'push' | 'pull' | 'use', string>>> | null;
}

export interface RoomAudio {
  readonly music?: string | null;
  readonly ambience?: string | null;
  readonly actions?: readonly { objectId: string; actionId: string; sound: string }[] | null;
}

export interface RoomDefinition {
  readonly audio?: RoomAudio | null;
  readonly details?: readonly RoomDetail[] | null;
  readonly npcs?: readonly NpcPresence[] | null;
  readonly npcSample?: number;
  depthScale?: DepthScale | null;
  objects?: ReadonlyArray<RoomObject> | null;
  viewport?: RoomViewport | null;
  perspective?: 'adventure' | 'top-down';
  actorHeight?: number;
  walkSpeed?: number;
  readonly id: string;
  readonly name: string;
  readonly width: number;
  readonly height: number;
  readonly backgroundUrl: string;
  readonly geometry: RoomGeometry;
  readonly spawnPoint: Point;
  readonly spawns?: ReadonlyArray<RoomSpawn>;
  readonly exits?: ReadonlyArray<RoomExit>;
}

export type RenderedRoom = Omit<RoomDefinition, 'objects'> & {
  objects?: ReadonlyArray<RenderedRoomObject> | null;
};

export interface ChatMessageDto {
  readonly messageId: string;
  readonly sessionId: string;
  readonly senderName: string;
  readonly text: string;
  readonly timestamp: string;
  readonly roomId: string;
}

export interface SendChatMessageRequestDto {
  readonly text: string;
}

export interface SendChatMessageResultDto {
  readonly success: boolean;
  readonly error: string | null;
  readonly message: ChatMessageDto | null;
}

export interface PlayerDto {
  readonly actorAnimation?: ActorAnimationDto | null;
  readonly characterId?: string | null | undefined;
  readonly sessionId: string;
  readonly displayName: string;
  readonly position: Point;
  readonly direction: FacingDirection;
  readonly state: CharacterState;
  readonly target: Point | null;
  readonly waypoints: ReadonlyArray<Point>;
  readonly movementRevision: number;
}

export interface RoomSnapshotDto {
  readonly inventory?: ReadonlyArray<InventoryItem> | null;
  readonly roomId: string;
  readonly yourSessionId: string;
  readonly players: ReadonlyArray<PlayerDto>;
  readonly recentMessages?: ReadonlyArray<ChatMessageDto>;
  readonly room?: RoomDefinition;
  readonly objectRevision?: number;
  readonly objectStates?: ReadonlyArray<ObjectStateDto> | null;
}

export interface PlayerMovedDto {
  readonly sessionId: string;
  readonly target: Point;
  readonly waypoints: ReadonlyArray<Point>;
  readonly roomId: string;
  readonly revision: number;
}

export interface UserJoinedDto {
  readonly player: PlayerDto;
  readonly roomId: string;
}

export interface UserLeftDto {
  readonly sessionId: string;
  readonly displayName: string;
  readonly roomId: string;
}

export type PlayEntry =
  | { readonly playMode: 'shared' | null }
  | { readonly playMode: 'solo'; readonly runId?: string; readonly resumeToken?: string; readonly savedGame?: string }
  | { readonly playMode: 'group'; readonly invitationCode?: string };

export type JoinRoomRequestDto = PlayEntry & {
  readonly roomId: string;
  readonly displayName: string;
  readonly worldId?: string | null;
  readonly characterId?: string | null;
};

export interface JoinRoomResultDto {
  readonly invitationCode?: string | null;
  readonly runId?: string | null;
  readonly resumeToken?: string | null;
  readonly success: boolean;
  readonly error: string | null;
  readonly snapshot: RoomSnapshotDto | null;
}

export interface SoloSaveResultDto {
  readonly savedGame: string | null;
  readonly error: string | null;
}

export interface ChangeRoomRequestDto {
  readonly exitId: string;
}

export interface ChangeRoomResultDto {
  readonly success: boolean;
  readonly error: string | null;
  readonly snapshot: RoomSnapshotDto | null;
}

export interface MoveResultDto {
  readonly success: boolean;
  readonly error: string | null;
}

export interface ObjectActionResultDto {
  readonly success: boolean;
  readonly error: string | null;
  readonly errorCode?: string | null;
  readonly pending?: boolean;
}
export interface ObjectActionFeedbackDto { readonly roomId: string; readonly message: string }

export interface RequestMoveDto {
  readonly start?: Point | null;
  readonly target: Point;
}
