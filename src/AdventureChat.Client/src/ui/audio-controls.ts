type Levels = { music: number; effects: number };
type Preferences = { music: boolean; effects: boolean; musicVolume: number; effectsVolume: number };
function loadPreferences(storageKey: string): Preferences {
  const defaults: Preferences = { music: false, effects: false, musicVolume: 0.5, effectsVolume: 0.5 };
  try {
    const saved: unknown = JSON.parse(localStorage.getItem(storageKey) ?? 'null');
    if (!saved || typeof saved !== 'object') return defaults;
    const value = saved as Partial<Preferences>;
    const volume = (v: unknown) => typeof v === 'number' && Number.isFinite(v) ? Math.max(0, Math.min(1, v)) : 0.5;
    return {
      music: value.music === true, effects: value.effects === true,
      musicVolume: volume(value.musicVolume), effectsVolume: volume(value.effectsVolume)
    };
  } catch { return defaults; }
}

export function bindAudioControls(onChange: (levels: Levels) => void, toolbar?: HTMLElement): {
  ready(): void; unavailable(): void; dispose(): void
} {
  const storageKey = toolbar ? 'adventure-chat-preview-audio' : 'adventure-chat-audio';
  const preferences = loadPreferences(storageKey);
  const details = document.createElement('details');
  details.id = 'audio-controls';
  details.innerHTML = `<summary>Ton</summary><div class="audio-panel" role="group" aria-label="Audioeinstellungen">
    <p id="audio-status" role="status">Audio wird geladen …</p>
    <button id="audio-activate" type="button" hidden>Ton aktivieren</button>
    <label><input id="audio-music" type="checkbox" disabled> Musik</label>
    <input id="audio-music-volume" aria-label="Musiklautstärke" type="range" min="0" max="100" disabled>
    <span aria-hidden="true"></span>
    <label><input id="audio-effects" type="checkbox" disabled> Soundeffekte</label>
    <input id="audio-effects-volume" aria-label="Effektlautstärke" type="range" min="0" max="100" disabled>
    <span aria-hidden="true"></span>
  </div>`;
  (toolbar ?? document.getElementById('game-toolbar')!).append(details);
  const music = details.querySelector<HTMLInputElement>('#audio-music')!;
  const effects = details.querySelector<HTMLInputElement>('#audio-effects')!;
  const musicVolume = details.querySelector<HTMLInputElement>('#audio-music-volume')!;
  const effectsVolume = details.querySelector<HTMLInputElement>('#audio-effects-volume')!;
  const activate = details.querySelector<HTMLButtonElement>('#audio-activate')!;
  const status = details.querySelector<HTMLElement>('#audio-status')!;
  const controls = [music, effects, musicVolume, effectsVolume];
  music.checked = preferences.music;
  effects.checked = preferences.effects;
  musicVolume.value = String(preferences.musicVolume * 100);
  effectsVolume.value = String(preferences.effectsVolume * 100);
  const displayLevels = () => {
    for (const slider of [musicVolume, effectsVolume]) {
      const label = slider.value + '%';
      slider.nextElementSibling!.textContent = label;
      slider.setAttribute('aria-valuetext', label);
    }
  };
  displayLevels();
  const outside = (event: Event) => {
    if (!details.contains(event.target as Node)) details.open = false;
  };
  document.addEventListener('pointerdown', outside);
  document.addEventListener('focusin', outside);
  details.addEventListener('keydown', event => {
    if (event.key === 'Escape' && details.open) {
      event.preventDefault();
      event.stopPropagation();
      details.open = false;
      details.querySelector('summary')!.focus();
    }
  });
  const apply = () => {
    displayLevels();
    preferences.music = music.checked;
    preferences.effects = effects.checked;
    preferences.musicVolume = Number(musicVolume.value) / 100;
    preferences.effectsVolume = Number(effectsVolume.value) / 100;
    try { localStorage.setItem(storageKey, JSON.stringify(preferences)); } catch { /* Storage is optional. */ }
    if (document.activeElement === activate) music.focus();
    activate.hidden = true;
    status.textContent = '';
    onChange({
      music: preferences.music ? preferences.musicVolume : 0,
      effects: preferences.effects ? preferences.effectsVolume : 0
    });
  };
  controls.forEach(control => control.addEventListener('input', apply));
  activate.addEventListener('click', apply);
  return {
    ready() {
      controls.forEach(control => control.disabled = false);
      activate.hidden = !(preferences.music || preferences.effects);
      status.textContent = activate.hidden ? '' : 'Deine Einstellungen sind gespeichert.';
    },
    unavailable() {
      controls.forEach(control => control.disabled = true);
      activate.hidden = true;
      status.textContent = 'Audio ist nicht verfügbar.';
    },
    dispose() {
      document.removeEventListener('pointerdown', outside);
      document.removeEventListener('focusin', outside);
      details.remove();
    }
  };
}
