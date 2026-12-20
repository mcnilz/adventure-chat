import { WALK_FRAME_INTERVAL } from '../constants.js';
import type { Point } from '../types.js';

const surfaces = ['wood', 'stone', 'earth', 'grass'] as const;
export type Surface = typeof surfaces[number];
export const walkingEffects = [
  ...surfaces.flatMap(surface => [`step-${surface}-a`, `step-${surface}-b`]),
  'clock-tick', 'clock-tock'
];

export interface Soundscape {
  surface(room: string, foot: Point): Surface;
  nearClock(room: string, foot: Point): boolean;
}

// Use the local simulation's elapsed time. Neither snapshots nor a stalled
// animation frame should create a backlog of footsteps or pendulum beats.
export class WalkingSounds {
  private untilStep = WALK_FRAME_INTERVAL;
  private left = true;
  private untilTick = 1;
  private tick = true;

  public constructor(private readonly soundscape: Soundscape, private readonly play: (name: string) => void) {}

  public reset(): void {
    this.untilStep = WALK_FRAME_INTERVAL;
    this.untilTick = 1;
    this.tick = true;
  }

  public advance(room: string, foot: Point, moved: boolean, seconds: number): void {
    if (seconds > 0.25) {
      this.reset();
      return;
    }
    if (this.soundscape.nearClock(room, foot)) {
      this.untilTick -= seconds;
      if (this.untilTick <= 0) {
        this.untilTick += 1;
        this.play(this.tick ? 'clock-tick' : 'clock-tock');
        this.tick = !this.tick;
      }
    } else {
      this.untilTick = 1;
    }

    if (moved) {
      this.untilStep -= seconds;
      if (this.untilStep > 0) return;
      // One soft accent per four-frame walking cycle.
      this.untilStep += 4 * WALK_FRAME_INTERVAL;
      const variant = this.left ? 'a' : 'b';
      this.left = !this.left;
      this.play(`step-${this.soundscape.surface(room, foot)}-${variant}`);
    } else {
      this.untilStep = WALK_FRAME_INTERVAL;
    }
  }
}
