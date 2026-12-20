import type { ResolvedSong } from 'chipcadence';
import type { BrowserPlayer } from 'chipcadence/browser';
import type { ConfirmedAction } from '../input/object-action-flow.js';
import { bindAudioControls } from '../ui/audio-controls.js';
import type { Point } from '../types.js';
import { WalkingSounds, walkingEffects, type Soundscape } from './walking-sounds.js';

export interface Soundtrack {
  readonly assets: string;
  readonly scenes: ReadonlySet<string>;
  readonly effects: readonly string[];
  readonly environment: Soundscape | undefined;
  readonly ui: string;
  action(room: string, action: ConfirmedAction): { sound: string; cue?: string } | undefined;
}

async function readSong(url: string, signal: AbortSignal) {
  const { loadSong } = await import('chipcadence');
  const response = await fetch(url, { signal, mode: 'same-origin', redirect: 'error' });
  if (!response.ok) throw new Error(`${url}: HTTP ${response.status}`);
  const song = await loadSong(await response.text(), undefined, url);
  if (!song.ok) throw new Error(song.diagnostics.map(d => d.message).join(' '));
  return song.value;
}

export class GameAudio {
  private readonly lifetime = new AbortController();
  private readonly controls = bindAudioControls(levels => this.mix(levels));
  private player?: BrowserPlayer;
  private activate?: () => BrowserPlayer;
  private context?: AudioContext;
  private environmentGain?: GainNode;
  private scene?: string;
  private started = false;
  private playing = false;
  private lastTick = -Infinity;
  private levels = { music: 0, effects: 0 };
  private readonly effects = new Map<string, ResolvedSong>();
  private readonly walking?: WalkingSounds;

  public constructor(private readonly score: Soundtrack) {
    if (score.environment) this.walking = new WalkingSounds(score.environment);
    window.addEventListener('pagehide', () => this.dispose(), { signal: this.lifetime.signal });
    void this.prepare().catch(this.fail);
  }

  private async prepare(): Promise<void> {
    const [{ createPlayer }, song] = await Promise.all([
      import('chipcadence/browser'),
      readSong(this.score.assets + 'rooms.txt', this.lifetime.signal),
      Promise.all(this.score.effects.map(async name => {
        try {
          const effect = await readSong(this.score.assets + name + '.txt', this.lifetime.signal);
          if (this.walking && walkingEffects.includes(name)) {
            const { renderSong } = await import('chipcadence');
            this.walking.add(name, renderSong(effect, { tailSeconds: 0.1, maxVoices: 8 }));
          } else this.effects.set(name, effect);
        } catch (error) {
          if (!this.lifetime.signal.aborted) console.warn('Geräusch fehlt', name, error);
        }
      }))
    ]);
    if (this.lifetime.signal.aborted) return;
    if (!window.AudioContext || !window.AudioWorkletNode) throw new Error('AudioWorklet fehlt.');
    this.activate = () => {
      const context = new AudioContext();
      this.context = context;
      if (this.walking) {
        this.environmentGain = context.createGain();
        this.environmentGain.connect(context.destination);
      }
      const player = createPlayer({
        context,
        onDiagnostic: diagnostic => console.warn('Audio', diagnostic.message),
        onState: state => {
          if (state.status === 'error') this.fail(new Error('AudioWorklet'));
        }
      });
      player.load(song);
      player.setLoop(true);
      if (this.scene) player.setScene(this.scene);
      return player;
    };
    if (this.scene) this.controls.ready();
  }

  public enter(scene: string): void {
    this.walking?.reset();
    if (this.lifetime.signal.aborted || this.scene === scene) return;
    if (!this.score.scenes.has(scene)) { this.dispose(); return; }
    this.scene = scene;
    if (!this.player) {
      if (this.activate) this.controls.ready();
      return;
    }
    try {
      this.player.setScene(scene);
    } catch (error) { this.fail(error); }
  }

  public advance(foot: Point, moved: boolean, seconds: number): void {
    if (!this.walking || !this.environmentGain || !this.scene || !this.playing || this.lifetime.signal.aborted) return;
    if (!this.levels.effects || document.hidden || !seconds || this.context?.state !== 'running') {
      this.walking.reset();
      return;
    }
    this.walking.advance(this.scene, foot, moved, seconds, this.environmentGain);
  }

  public action(action: ConfirmedAction): void {
    if (!this.scene || !this.playing || this.lifetime.signal.aborted) return;
    const accent = this.score.action(this.scene, action);
    if (!accent) return;
    this.sound(accent.sound);
    if (accent.cue && this.levels.music) {
      try { this.player?.playCue(accent.cue, 'beat', 'insert'); }
      catch (error) { console.warn('Musikeinschub', error); }
    }
  }

  public uiFeedback(): void {
    const now = performance.now();
    if (now - this.lastTick < 300) return;
    this.lastTick = now;
    this.sound(this.score.ui);
  }

  private sound(name: string): void {
    const effect = this.effects.get(name);
    if (!effect || !this.player || !this.playing || !this.levels.effects || this.lifetime.signal.aborted) return;
    // Keep room for game actions when the four one-shot slots are busy.
    if (this.player.state.activeSfx >= (name === this.score.ui ? 1 : 4)) return;
    try { void this.player.playSfx(effect).catch(error => console.warn('Geräusch', error)); }
    catch (error) { console.warn('Geräusch', error); }
  }

  private mix({ music, effects }: { music: number; effects: number }): void {
    if (!this.activate || this.lifetime.signal.aborted) return;
    try {
      this.levels = { music, effects };
      if (!this.player && !music && !effects) return;
      this.player ??= this.activate();
      if (this.environmentGain) this.environmentGain.gain.value = effects;
      this.player.setMusicGain(music);
      this.player.setSfxGain(effects);
      if (!this.started && (music || effects)) {
        this.started = true;
        void this.player.play().then(() => { this.playing = true; }).catch(this.fail);
      }
    } catch (error) { this.fail(error); }
  }

  private readonly fail = (error: unknown): void => {
    if (this.lifetime.signal.aborted) return;
    console.warn('Audio ist nicht verfügbar.', error);
    this.controls.unavailable();
    this.release();
  };

  private release(): void {
    if (this.lifetime.signal.aborted) return;
    this.lifetime.abort();
    void this.player?.dispose().catch(error => console.warn('Audio', error));
    if (this.context && this.context.state !== 'closed') void this.context.close().catch(error => console.warn('Audio', error));
  }

  public dispose(): void {
    this.release();
    this.controls.dispose();
  }
}
