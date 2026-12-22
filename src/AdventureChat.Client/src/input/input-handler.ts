import { screenToRoom } from '../rendering/camera.js';
import type { InteractionVerb, NpcPresence, Point, RoomDefinition, RoomExit, RoomObject } from '../types.js';
import { actionForVerb, VERB_PHRASES } from './object-action.js';
import { exitAt, withinExitReach } from './exit-hit.js';
import { observationLabel, type InteractionTarget } from './observation.js';
import type { targetsAt } from './interaction-hit.js';

interface InputContext {
  room(): RoomDefinition;
  playerPosition(): Point;
  cameraOffset(): number;
  verb(): InteractionVerb;
  selectedItem?(): string | undefined;
  selectedItemName?(): string | undefined;
  legacyActionFallback?(): boolean;
  targetsAt(point: Point): ReturnType<typeof targetsAt>;
  objectState(objectId: string): string | undefined;
}

export interface InputHandlerCallbacks {
  onHoverExitChanged: (exit: RoomExit | null, actionText: string) => void;
  onNavigateToExit: (exit: RoomExit, isImmediate: boolean) => Promise<void>;
  onNavigateToPoint: (point: Point) => Promise<void>;
  onToggleDebug: () => void;
  onObjectAction: (object: RoomObject) => Promise<void>;
  onNavigateToObject: (object: RoomObject) => Promise<void>;
  onUnavailableTarget: () => void;
  onCanvasAction: (objectId: string | undefined, leavingRoom?: boolean) => void;
  onTalk: (npc: NpcPresence) => Promise<void>;
  onGive: (npc: NpcPresence) => Promise<void>;
  onLook: (target: InteractionTarget | null) => void;
  onDetail: (detail: import('../types.js').RoomDetail, verb: InteractionVerb) => void;
  canInteract?: () => boolean;
}

export class InputHandler {
  public onDefaultVerbChanged?: (verb: 'look' | 'talk' | null) => void;
  private pointer: Point | null = null;
  public constructor(
    private readonly canvas: HTMLCanvasElement,
    private readonly callbacks: InputHandlerCallbacks,
    private readonly current: InputContext,
  ) {
    this.setupListeners();
  }

  public screenToLogical(clientX: number, clientY: number): Point {
    const room = this.current.room();
    const rect = this.canvas.getBoundingClientRect();
    return screenToRoom(clientX, clientY, rect, room, this.current.cameraOffset());
  }

  public findClickedExit(point: Point): RoomExit | null {
    return exitAt(this.current.room().exits ?? [], point) ?? null;
  }

  public handleMouseMove(clientX: number, clientY: number): void {
    this.pointer = { x: clientX, y: clientY };
    const logical = this.screenToLogical(clientX, clientY);
    const verb = this.current.verb();
    const phrase = this.phrase();
    const hit = this.current.targetsAt(logical);
    const target = hit.forVerb(verb);
    const shortcut = this.defaultTarget(hit);
    this.onDefaultVerbChanged?.(shortcut ? shortcut.kind === 'npc' ? 'talk' : 'look' : null);
    if (verb === 'look') {
      const label = observationLabel(target, this.current.objectState);
      this.canvas.style.cursor = label ? 'pointer' : 'default';
      this.callbacks.onHoverExitChanged(target?.kind === 'exit' ? target.exit : null, label ? `Sieh ${label} an` : phrase);
      return;
    }
    this.canvas.style.cursor = target || (verb === 'walk' && shortcut) ? 'pointer' : 'default';
    if (target?.kind === 'npc') {
      this.callbacks.onHoverExitChanged(null, this.phrase(target.npc.name));
      return;
    }
    if (verb === 'walk' && shortcut?.kind === 'npc') {
      this.callbacks.onHoverExitChanged(null, `${phrase} ${shortcut.npc.name}`);
      return;
    }
    if (target?.kind === 'detail') {
      this.callbacks.onHoverExitChanged(null, this.phrase(target.detail.name));
      return;
    }
    if (target?.kind === 'object') {
      const { object } = target;
      const available = verb === 'walk' || actionForVerb(object, this.current.objectState(object.id), verb,
        this.current.selectedItem?.(), this.current.legacyActionFallback?.()) !== null;
      const label = observationLabel(target, this.current.objectState) ?? (verb === 'walk' ? '' : 'Objekt');
      const text = this.phrase(label);
      this.callbacks.onHoverExitChanged(null, `${text}${available ? '' : ' (derzeit nicht möglich)'}`);
      return;
    }

    if (target?.kind === 'exit') {
      const { exit } = target;
      const label = exit.label || exit.targetRoomId;
      this.callbacks.onHoverExitChanged(verb === 'walk' ? exit : null, `${this.phrase(label)}${verb === 'walk' ? '' : ' (derzeit nicht möglich)'}`);
    } else {
      this.callbacks.onHoverExitChanged(null, phrase);
    }
  }

  private phrase(target?: string): string {
    const verb = this.current.verb();
    const item = this.current.selectedItemName?.();
    if (item && verb === 'give') return `Gib ${item} an ${target || '…'}`;
    if (item && verb === 'use') return `Benutze ${item} mit ${target || '…'}`;
    return target ? `${VERB_PHRASES[verb]} ${target}` : VERB_PHRASES[verb];
  }

  public handleMouseLeave(): void {
    this.pointer = null;
    this.onDefaultVerbChanged?.(null);
    this.canvas.style.cursor = 'default';
    this.callbacks.onHoverExitChanged(null, this.phrase());
  }

  public refreshHover(): void {
    if (this.pointer) this.handleMouseMove(this.pointer.x, this.pointer.y);
  }

  public updateVerb(): void {
    if (this.pointer) this.refreshHover();
    else this.callbacks.onHoverExitChanged(null, this.phrase());
  }

  public async handleCanvasClick(clientX: number, clientY: number): Promise<{ point: Point; exit: RoomExit | null }> {
    const logical = this.screenToLogical(clientX, clientY);
    if (this.callbacks.canInteract?.() === false) return { point: logical, exit: null };
    const verb = this.current.verb();
    const target = this.current.targetsAt(logical).forVerb(verb);
    if (verb === 'look') {
      this.callbacks.onLook(target);
      return { point: logical, exit: null };
    }

    const exit = verb === 'walk' && target?.kind === 'exit' ? target.exit : null;
    const object = target?.kind === 'object' ? target.object : undefined;
    this.callbacks.onCanvasAction(object?.id, exit !== null);
    if (target?.kind === 'npc') {
      if (verb === 'give') await this.callbacks.onGive(target.npc);
      else await this.callbacks.onTalk(target.npc);
    } else if (exit) {
      await this.callbacks.onNavigateToExit(exit, withinExitReach(exit, this.current.playerPosition()));
    } else if (object && verb !== 'walk') {
      await this.callbacks.onObjectAction(object);
    } else if (target?.kind === 'detail' && verb !== 'walk') {
      this.callbacks.onDetail(target.detail, verb);
    } else if (verb === 'walk') {
      if (object && (object.interaction || object.usePoints?.length)) {
        await this.callbacks.onNavigateToObject(object);
      } else {
        await this.callbacks.onNavigateToPoint(logical);
      }
    } else if (verb === 'talk' || verb === 'give' || target?.kind === 'exit') {
      this.callbacks.onUnavailableTarget();
    }
    return { point: logical, exit };
  }

  private defaultTarget(hit: ReturnType<typeof targetsAt>): InteractionTarget | null {
    if (this.current.legacyActionFallback?.() || this.callbacks.canInteract?.() === false) return null;
    return hit.forVerb('look');
  }

  private setupListeners(): void {
    this.canvas.addEventListener('contextmenu', event => {
      const target = this.defaultTarget(this.current.targetsAt(this.screenToLogical(event.clientX, event.clientY)));
      if (!target) return;
      event.preventDefault();
      this.callbacks.onCanvasAction(undefined);
      if (target.kind === 'npc') void this.callbacks.onTalk(target.npc);
      else this.callbacks.onLook(target);
    });

    this.canvas.addEventListener('mousemove', (e: MouseEvent) => {
      this.handleMouseMove(e.clientX, e.clientY);
    });

    this.canvas.addEventListener('mouseleave', () => {
      this.handleMouseLeave();
    });

    this.canvas.addEventListener('click', (e: MouseEvent) => {
      void this.handleCanvasClick(e.clientX, e.clientY);
    });

    window.addEventListener('keydown', (e: KeyboardEvent) => {
      if (e.key === 'd' || e.key === 'D') {
        this.callbacks.onToggleDebug();
      }
    });
  }
}
