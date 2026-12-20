import type { ResolvedSong } from 'chipcadence';
import type { BrowserPlayer } from 'chipcadence/browser';
import type { ConfirmedAction } from '../input/object-action-flow.js';
import { bindAudioControls } from '../ui/audio-controls.js';

export interface Soundtrack {
  readonly assets: string;
  readonly scenes: ReadonlySet<string>;
  readonly effects: readonly string[];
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
  private scene?: string;
  private started = false;
  private playing = false;
  private lastTick = -Infinity;
  private levels = { music: 0, effects: 0 };
  private readonly effects = new Map<string, ResolvedSong>();

  public constructor(private readonly score: Soundtrack) {
    window.addEventListener('pagehide', () => this.dispose(), { signal: this.lifetime.signal });
    void this.prepare().catch(this.fail);
  }

  private async prepare(): Promise<void> {
    const [{ createPlayer }, song] = await Promise.all([
      import('chipcadence/browser'),
      readSong(this.score.assets + 'rooms.txt', this.lifetime.signal),
      Promise.all(this.score.effects.map(async name => {
        try {
          this.effects.set(name, await readSong(this.score.assets + name + '.txt', this.lifetime.signal));
        } catch (error) {
          if (!this.lifetime.signal.aborted) console.warn('Geräusch fehlt', name, error);
        }
      }))
    ]);
    if (this.lifetime.signal.aborted) return;
    if (!window.AudioContext || !window.AudioWorkletNode) throw new Error('AudioWorklet fehlt.');
    this.player = createPlayer({
      onDiagnostic: diagnostic => console.warn('Audio', diagnostic.message),
      onState: state => {
        if (state.status === 'error') this.fail(new Error('AudioWorklet'));
      }
    });
    this.player.load(song);
    this.player.setLoop(true);
    if (this.scene) {
      this.player.setScene(this.scene);
      this.controls.ready();
    }
  }

  public enter(scene: string): void {
    if (this.lifetime.signal.aborted || this.scene === scene) return;
    if (!this.score.scenes.has(scene)) { this.dispose(); return; }
    this.scene = scene;
    if (!this.player) return;
    try {
      this.player.setScene(scene);
      if (!this.started) this.controls.ready();
    } catch (error) { this.fail(error); }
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
    if (!this.player || this.lifetime.signal.aborted) return;
    try {
      this.levels = { music, effects };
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
  }

  public dispose(): void {
    this.release();
    this.controls.dispose();
  }
}
