import type { RoomNetworkClient } from '../network/room-client.js';
import type { RoomRenderer } from '../rendering/renderer.js';
import { assignPathToCharacter } from '../simulation/movement.js';
import type { RoomState } from '../state/room-state.js';
import type { Point, RoomExit } from '../types.js';
import { withinExitReach } from './exit-hit.js';
import type { NpcTourFlow } from './npc-tour-flow.js';

const EXIT_RETRY_DELAY_MS = 150;
const MAX_EXIT_ATTEMPTS = 5;

export class PlayerNavigation {
  private currentRequestId = 0;
  private exitRequestInFlight = false;
  private exitRetries = 0;
  private nextExitAttempt = 0;

  public constructor(
    private readonly state: RoomState,
    private readonly network: RoomNetworkClient,
    private readonly renderer: RoomRenderer,
    private readonly tour: NpcTourFlow,
    private readonly changeRoom: (exitId: string) => Promise<boolean>,
    private readonly worldId?: string
  ) {}

  public async setTarget(target: Point): Promise<{ accepted: boolean; waypoints?: Point[]; error?: string }> {
    if (this.tour.active) return { accepted: false, error: 'Beende zuerst die Führung.' };
    const requestId = ++this.currentRequestId;
    const startPos = { ...this.state.character.position };

    if (this.network.connectionStatus === 'connected') {
      const result = await this.network.requestMove(startPos, target);
      if (result.success) {
        this.renderer.addClickMarker(target.x, target.y, 'valid');
        return { accepted: true };
      }

      this.renderer.addClickMarker(target.x, target.y, 'invalid');
      return { accepted: false, error: result.error || 'Server rejected target' };
    }

    if (this.worldId) return { accepted: false, error: 'Nicht mit der Welt verbunden.' };
    const fallback = await this.network.calculatePathFallback(this.state.room.id, startPos, target);
    if (!fallback.success || !fallback.waypoints) {
      this.renderer.addClickMarker(target.x, target.y, 'invalid');
      return { accepted: false, error: fallback.error || 'No path found' };
    }
    if (requestId !== this.currentRequestId) {
      return { accepted: false, error: 'Superseded by newer target' };
    }

    this.renderer.addClickMarker(target.x, target.y, 'valid');
    this.applyPath(fallback.waypoints);
    return { accepted: true, waypoints: fallback.waypoints };
  }

  public applyPath(waypoints: Point[]): void {
    assignPathToCharacter(this.state.character, waypoints);
  }

  public async toExit(exit: RoomExit, immediate: boolean): Promise<void> {
    this.exitRetries = 0;
    this.nextExitAttempt = 0;
    this.state.pendingExit = exit;
    if (!immediate || this.state.character.state === 'walk') await this.setTarget(exit.position);
  }

  public async toPoint(point: Point): Promise<void> {
    this.state.pendingExit = null;
    await this.setTarget(point);
  }

  public update(): void {
    const exit = this.state.pendingExit;
    const { character } = this.state;
    if (!exit || character.state !== 'idle' || !withinExitReach(exit, character.position) ||
      this.exitRequestInFlight || performance.now() < this.nextExitAttempt) return;

    this.exitRequestInFlight = true;
    void this.changeRoom(exit.id).then(success => {
      if (!success && this.state.pendingExit === exit) {
        this.exitRetries++;
        this.nextExitAttempt = performance.now() + EXIT_RETRY_DELAY_MS;
        if (this.exitRetries >= MAX_EXIT_ATTEMPTS) this.state.pendingExit = null;
      }
    }).finally(() => { this.exitRequestInFlight = false; });
  }
}
