import { WALK_FRAME_INTERVAL } from '../constants.js';
import type { RenderedSong } from 'chipcadence';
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
  private readonly buffers = new Map<string, AudioBuffer>();

  public constructor(private readonly soundscape: Soundscape) {}

  // ChipCadence 0.2 keeps each of its four real-time SFX slots for a
  // two-second tail. Reuse its rendered PCM for these frequent short sounds.
  public add(name: string, song: RenderedSong): void {
    const buffer = new AudioBuffer({ numberOfChannels: 2, length: song.frames, sampleRate: song.sampleRate });
    buffer.getChannelData(0).set(song.left);
    buffer.getChannelData(1).set(song.right);
    this.buffers.set(name, buffer);
  }

  private play(name: string, output: GainNode): void {
    const buffer = this.buffers.get(name);
    if (!buffer) return;
    try {
      const source = output.context.createBufferSource();
      source.buffer = buffer;
      source.connect(output);
      source.start();
    } catch (error) {
      this.buffers.delete(name);
      console.warn('Geräusch nicht abspielbar', name, error);
    }
  }

  public reset(): void {
    this.untilStep = WALK_FRAME_INTERVAL;
    this.untilTick = 1;
    this.tick = true;
  }

  public advance(room: string, foot: Point, moved: boolean, seconds: number, output: GainNode): void {
    if (seconds > 0.25) {
      this.reset();
      return;
    }
    if (this.soundscape.nearClock(room, foot)) {
      this.untilTick -= seconds;
      if (this.untilTick <= 0) {
        this.untilTick += 1;
        this.play(this.tick ? 'clock-tick' : 'clock-tock', output);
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
      this.play(`step-${this.soundscape.surface(room, foot)}-${variant}`, output);
    } else {
      this.untilStep = WALK_FRAME_INTERVAL;
    }
  }
}
