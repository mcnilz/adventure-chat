import type { DialogueOption } from '../../types.js';

export type EditorMode = 'edit' | 'preview';

export type EditorTool = 'select' | 'add-walkable' | 'add-obstacle' | 'add-spawn' | 'add-exit';

export interface RoomPointDto {
  x: number;
  y: number;
}

export interface RoomSpawnDto {
  id: string;
  position: RoomPointDto;
}

export interface RoomPolygonDto {
  id: string;
  points: RoomPointDto[];
}

export interface RoomRectDto {
  x: number;
  y: number;
  width: number;
  height: number;
}

export interface RoomExitTargetDto {
  room: string;
  spawn: string;
}

export interface RoomExitDto {
  id: string;
  position: RoomPointDto;
  radius: number;
  bounds?: RoomRectDto | null;
  label?: string | null;
  target: RoomExitTargetDto;
}

export interface RoomObjectDto {
 id: string; image: string; position: RoomPointDto; size: {width: number; height: number}; depthY: number;
 interaction?: import('../../types.js').ObjectInteraction | null;
 usePoints?: readonly RoomPointDto[] | null;
}

interface DialogueCondition {
  readonly object: string;
  readonly state: string;
}

export interface AuthoredDialogueOption extends Omit<DialogueOption, 'gesture'> {
  readonly gesture?: DialogueOption['gesture'];
  readonly when?: DialogueCondition | null;
  readonly replies?: readonly { readonly when: DialogueCondition; readonly reply: string }[] | null;
}

export interface AuthoredNpc extends Omit<import('../../types.js').NpcPresence, 'motion'> {
  readonly options: readonly AuthoredDialogueOption[];
  readonly waypoints?: readonly RoomPointDto[] | null;
  readonly tour: readonly { readonly position: RoomPointDto | null; readonly text: string | null; readonly exit: string | null }[] | null;
  readonly followDistance: number | null;
}

export interface RoomYamlDto {
  audio?: import('../../types.js').RoomAudio | null;
  details?: import('../../types.js').RoomDetail[] | null;
  npcs?: AuthoredNpc[] | null;
  depthScale?: import('../../types.js').DepthScale | null;
  objects?: RoomObjectDto[] | null;
  viewport?: import('../../types.js').RoomViewport | null;
  perspective?: 'adventure' | 'top-down';
  actorHeight?: number;
  walkSpeed?: number;
  version: number;
  id: string;
  name: string;
  background: string;
  size: {
    width: number;
    height: number;
  };
  spawns: RoomSpawnDto[];
  walkable: RoomPolygonDto[];
  obstacles?: RoomPolygonDto[] | null;
  exits?: RoomExitDto[] | null;
  notes?: string | null;
}

export type DeepReadonly<T> = T extends object ? { readonly [K in keyof T]: DeepReadonly<T[K]> } : T;
export type RoomView = DeepReadonly<RoomYamlDto>;

export interface RoomSummaryDto {
  id: string;
  name: string;
  background: string;
  width: number;
  height: number;
}

export interface SelectedEntity {
  type: 'vertex' | 'polygon' | 'spawn' | 'exit' | 'object' | null;
  polyType?: 'walkable' | 'obstacle';
  polyIndex?: number;
  vertexIndex?: number;
  objectId?: string;
  spawnId?: string;
  exitId?: string;
}

export type EntityEdit =
  | { type: 'vertex'; x: number; y: number }
  | { type: 'spawn'; id: string; x: number; y: number }
  | { type: 'exit'; id: string; x: number; y: number; radius: number; room: string; spawn: string; label: string };

export interface RoomPropertiesEdit {
  id: string;
  name: string;
  background: string;
  size: { width: number; height: number } | null;
  perspective: 'adventure' | 'top-down';
  actorHeight: number;
  walkSpeed: number;
  viewportWidth: number | null;
  depthScale: import('../../types.js').DepthScale | null;
  notes: string;
}

export interface HoveredEdge {
  polyType: 'walkable' | 'obstacle';
  polyIndex: number;
  edgeIndex: number;
  splitPoint: RoomPointDto;
}

export interface BackgroundItemDto {
  name: string;
  path: string;
  sizeBytes: number;
  lastModified: string;
}

export interface BackgroundsOverviewDto {
  filesystemDirectory: string;
  relativePath: string;
  backgrounds: BackgroundItemDto[];
}
