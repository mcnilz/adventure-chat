import type { ObjectActionResultDto, ObjectActorAnimation, Point, RoomObject } from '../types.js';
import { nearestUsePoints, objectUsePoints } from './object-use-points.js';

export interface ConfirmedAction {
  readonly objectId: string;
  readonly actionId: string;
  readonly targetState: string;
}

interface PendingAction {
  readonly useItem: string | undefined;
  readonly roomId: string;
  readonly objectId: string;
  readonly actionId: string | null;
  readonly expectedState: string | undefined;
  readonly resultName: string | undefined;
  readonly missingItemHint: string | undefined;
  readonly targetState: string | undefined;
  point: Point;
  readonly points: ReadonlyArray<Point>;
  readonly radius: number;
  ready: boolean;
  inFlight: boolean;
  retries: number;
  nextAttempt: number;
  approached: boolean;
}

export class ObjectActionFlow {
  private pending: PendingAction | null = null;

  public constructor(
    private readonly current: () => { roomId: string; position: Point; idle: boolean; revision: number; stateOf: (objectId: string) => string | undefined },
    private readonly walk: (point: Point) => Promise<{ accepted: boolean; error?: string }>,
    private readonly execute: (roomId: string, objectId: string, actionId: string, revision: number, approach: boolean, useItem?: string) => Promise<ObjectActionResultDto>,
    private readonly finish: (error: string | null, pending?: boolean, resultName?: string,
      confirmed?: ConfirmedAction) => void,
    private readonly prepareAnimation: (animation: ObjectActorAnimation) => Promise<void>,
    private readonly serverApproach = false
  ) {}

  public get hasPending(): boolean { return this.pending !== null; }

  // The server broadcasts inventory consumption before the caller gets its action result.
  public get awaitingResult(): boolean { return this.pending?.inFlight === true; }

  public cancel(): boolean {
    const hadPending = this.pending !== null;
    this.pending = null;
    return hadPending;
  }

  public async start(roomId: string, object: RoomObject, actionId: string | null, expectedState: string | undefined, useItem?: string): Promise<void> {
    const interaction = object.interaction;
    const action = interaction?.actions.find(candidate => candidate.id === actionId && candidate.from === expectedState);
    const animation = action?.actorAnimation;
    const resultName = action && action.to !== expectedState && !animation && !action.npcReaction
      ? interaction?.states.find(state => state.id === action.to)?.name
      : undefined;
    const missingItemHint = !action && !useItem && interaction?.actions.some(a => a.from === expectedState && a.useItem)
      ? interaction.states.find(state => state.id === expectedState)?.name
      : undefined;
    const usePoints = objectUsePoints(object, this.current().position);
    const configuredPoint = animation ? usePoints[animation.point] : undefined;
    const points = configuredPoint ? [configuredPoint] : nearestUsePoints(usePoints, this.current().position);
    // A held pose is confirmed by the actor update, even after a server-side approach.
    const intent: PendingAction = { useItem, roomId, objectId: object.id, actionId, expectedState, resultName, missingItemHint,
      targetState: animation ? undefined : action?.to,
      point: points[0]!, points, radius: configuredPoint ? 1 : interaction?.useRadius ?? 40,
      ready: false, inFlight: false, retries: 0, nextAttempt: 0, approached: false };
    this.pending = intent;
    if (animation) {
      await this.prepareAnimation(animation);
      if (this.pending !== intent) return;
    }
    const current = this.current(), position = current.position;
    if (animation && this.serverApproach) {
      await this.tryExecute(intent, true);
      return;
    }
    if (current.idle && points.some(point => Math.hypot(position.x - point.x, position.y - point.y) <= intent.radius)) {
      await this.tryExecute(intent);
      return;
    }
    await this.approach(intent);
  }

  private async approach(intent: PendingAction): Promise<void> {
    intent.approached = true;
    for (const point of intent.points) {
      const result = await this.walk(point);
      if (this.pending !== intent) return;
      if (result.accepted) { intent.point = point; intent.ready = true; return; }
    }
    this.pending = null;
    this.finish('Der Weg zum Objekt ist nicht erreichbar.');
  }

  public update(): void {
    const intent = this.pending;
    if (!intent || !intent.ready || intent.inFlight || performance.now() < intent.nextAttempt) return;
    const current = this.current();
    if (current.roomId !== intent.roomId) { this.cancel(); return; }
    if (!current.idle || Math.hypot(current.position.x - intent.point.x, current.position.y - intent.point.y) > intent.radius) return;
    void this.tryExecute(intent);
  }

  private async tryExecute(intent: PendingAction, approach = false): Promise<void> {
    const current = this.current();
    if (current.roomId !== intent.roomId) { this.cancel(); return; }
    if (current.stateOf(intent.objectId) !== intent.expectedState) {
      this.pending = null; this.finish('Der Objektzustand hat sich geändert. Bitte erneut versuchen.'); return;
    }
    if (intent.actionId === null) { this.pending = null; this.finish(intent.missingItemHint ?? 'Das geht nicht.'); return; }
    intent.inFlight = true;
    const result = await this.execute(intent.roomId, intent.objectId, intent.actionId, current.revision, approach, intent.useItem);
    if (this.pending !== intent) return;
    if (!result.success && result.errorCode === 'too_far' && !intent.approached) {
      intent.inFlight = false;
      await this.approach(intent);
      return;
    }
    if (!result.success && result.errorCode === 'too_far' && intent.retries++ < 5) {
      intent.inFlight = false; intent.ready = true; intent.nextAttempt = performance.now() + 150;
      return;
    }
    this.pending = null;
    if (!result.success) this.finish(result.error ?? 'Aktion abgelehnt.');
    else if (result.pending) this.finish(null, true);
    else this.finish(null, false, intent.resultName, intent.targetState
      ? { objectId: intent.objectId, actionId: intent.actionId, targetState: intent.targetState } : undefined);
  }
}
