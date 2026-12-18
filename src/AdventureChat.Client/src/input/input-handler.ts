import { screenToRoom } from '../rendering/camera.js';
import type { InteractionVerb, NpcPresence, Point, RoomDefinition, RoomExit, RoomObject } from '../types.js';
import { actionForVerb, VERB_PHRASES } from './object-action.js';
import { exitAt, withinExitReach } from './exit-hit.js';
import { observationLabel, type InteractionTarget } from './observation.js';

interface InputContext {
  room(): RoomDefinition;
  playerPosition(): Point;
  cameraOffset(): number;
  verb(): InteractionVerb;
  objectAt(point: Point): RoomObject | undefined;
  objectState(objectId: string): string | undefined;
  npcAt(point: Point): NpcPresence | undefined;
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
  onLook: (target: InteractionTarget | null) => void;
  canInteract?: () => boolean;
}

export class InputHandler {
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
    const phrase = VERB_PHRASES[verb];
    const target = this.targetAt(logical, verb);
    if (verb === 'look') {
      const label = observationLabel(target);
      this.canvas.style.cursor = label ? 'pointer' : 'default';
      this.callbacks.onHoverExitChanged(target?.kind === 'exit' ? target.exit : null, label ? `Sieh ${label} an` : phrase);
      return;
    }
    this.canvas.style.cursor = target ? 'pointer' : 'default';
    if (target?.kind === 'npc') {
      this.callbacks.onHoverExitChanged(null, `${phrase} ${target.npc.name}`);
      return;
    }
    if (target?.kind === 'object') {
      const { object } = target;
      const available = verb === 'walk' || actionForVerb(object, this.current.objectState(object.id), verb) !== null;
      const label = object.interaction?.name ?? (verb === 'walk' ? '' : 'Objekt');
      const text = label ? `${phrase} ${label}` : phrase;
      this.callbacks.onHoverExitChanged(null, `${text}${available ? '' : ' (derzeit nicht möglich)'}`);
      return;
    }

    if (target?.kind === 'exit') {
      const { exit } = target;
      const label = exit.label || exit.targetRoomId;
      this.callbacks.onHoverExitChanged(verb === 'walk' ? exit : null, `${phrase} ${label}${verb === 'walk' ? '' : ' (derzeit nicht möglich)'}`);
    } else {
      this.callbacks.onHoverExitChanged(null, phrase);
    }
  }

  public handleMouseLeave(): void {
    this.pointer = null;
    this.canvas.style.cursor = 'default';
    this.callbacks.onHoverExitChanged(null, VERB_PHRASES[this.current.verb()]);
  }

  public refreshHover(): void {
    if (this.pointer) this.handleMouseMove(this.pointer.x, this.pointer.y);
  }

  public updateVerb(): void {
    if (this.pointer) this.refreshHover();
    else this.callbacks.onHoverExitChanged(null, VERB_PHRASES[this.current.verb()]);
  }

  public async handleCanvasClick(clientX: number, clientY: number): Promise<{ point: Point; exit: RoomExit | null }> {
    const logical = this.screenToLogical(clientX, clientY);
    if (this.callbacks.canInteract?.() === false) return { point: logical, exit: null };
    const verb = this.current.verb();
    const target = this.targetAt(logical, verb);
    if (verb === 'look') {
      this.callbacks.onLook(target);
      return { point: logical, exit: null };
    }

    const exit = verb === 'walk' && target?.kind === 'exit' ? target.exit : null;
    const object = target?.kind === 'object' ? target.object : undefined;
    this.callbacks.onCanvasAction(object?.id, exit !== null);
    if (target?.kind === 'npc') {
      await this.callbacks.onTalk(target.npc);
    } else if (exit) {
      await this.callbacks.onNavigateToExit(exit, withinExitReach(exit, this.current.playerPosition()));
    } else if (object && verb !== 'walk') {
      await this.callbacks.onObjectAction(object);
    } else if (verb === 'walk') {
      if (object && (object.interaction || object.usePoints?.length)) {
        await this.callbacks.onNavigateToObject(object);
      } else {
        await this.callbacks.onNavigateToPoint(logical);
      }
    } else if (verb === 'talk' || target?.kind === 'exit') {
      this.callbacks.onUnavailableTarget();
    }
    return { point: logical, exit };
  }

  private targetAt(point: Point, verb: InteractionVerb): InteractionTarget | null {
    if (verb === 'talk' || verb === 'look') {
      const npc = this.current.npcAt(point);
      if (npc) return { kind: 'npc', npc };
      if (verb === 'talk') return null;
    }

    const exit = this.findClickedExit(point);
    if (verb === 'walk' && exit) return { kind: 'exit', exit };
    const object = this.current.objectAt(point);
    if (object && (verb !== 'look' || object.interaction)) return { kind: 'object', object };
    return exit ? { kind: 'exit', exit } : null;
  }

  private setupListeners(): void {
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
