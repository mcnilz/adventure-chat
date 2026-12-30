import type { RoomAudio } from '../types.js';
import { bindAudioControls } from '../ui/audio-controls.js';

interface Track {
  path: string;
  element: HTMLAudioElement;
}

export class PackageAudio {
  private readonly controls: ReturnType<typeof bindAudioControls>;
  private room: RoomAudio | undefined;
  private music: Track | undefined;
  private ambience: Track | undefined;
  private readonly effects = new Set<HTMLAudioElement>();
  private levels = { music: 0, effects: 0 };
  private disposed = false;

  public constructor(private readonly resolve: (path: string) => string, toolbar?: HTMLElement) {
    this.controls = bindAudioControls(levels => {
      this.levels = levels;
      this.updateLoops();
      for (const effect of this.effects) {
        if (levels.effects) effect.volume = levels.effects;
        else this.stopEffect(effect);
      }
    }, toolbar);
    this.controls.ready();
    window.addEventListener('pagehide', this.dispose);
  }

  public enter(audio: RoomAudio | null | undefined): void {
    if (this.disposed) return;
    this.room = audio ?? undefined;
    this.updateLoops();
  }

  private updateLoops(): void {
    this.music = this.loop(this.music, this.room?.music, this.levels.music);
    this.ambience = this.loop(this.ambience, this.room?.ambience, this.levels.effects);
  }

  private loop(previous: Track | undefined, path: string | null | undefined, volume: number): Track | undefined {
    if (previous && previous.path === path && volume) {
      previous.element.volume = volume;
      return previous;
    }
    previous?.element.pause();
    if (!path || !volume) return;
    const element = this.play(path, volume, true);
    return element ? { path, element } : undefined;
  }

  public confirmed(objectId: string, actionId: string): void {
    if (!this.levels.effects || this.effects.size >= 4) return;
    const match = this.room?.actions?.find(item => item.objectId === objectId && item.actionId === actionId);
    if (match) this.play(match.sound, this.levels.effects, false);
  }

  private play(path: string, volume: number, loop: boolean): HTMLAudioElement | undefined {
    try {
      const element = new Audio(this.resolve(path));
      element.loop = loop;
      element.volume = volume;
      if (!loop) {
        this.effects.add(element);
        element.onended = () => this.effects.delete(element);
      }
      void element.play().catch(error => {
        this.effects.delete(element);
        if (this.music?.element === element) this.music = undefined;
        if (this.ambience?.element === element) this.ambience = undefined;
        if (!this.disposed && error.name !== 'AbortError') console.warn('Ton konnte nicht starten', path, error);
      });
      return element;
    } catch (error) {
      console.warn('Ton ist nicht verfügbar', error);
      return undefined;
    }
  }

  private stopEffect(element: HTMLAudioElement): void {
    element.pause();
    this.effects.delete(element);
  }

  public readonly dispose = (): void => {
    if (this.disposed) return;
    this.disposed = true;
    window.removeEventListener('pagehide', this.dispose);
    this.room = undefined;
    this.updateLoops();
    for (const effect of this.effects) this.stopEffect(effect);
    this.controls.dispose();
  };
}
