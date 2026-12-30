import { savedRun, type RunCredentials } from '../state/solo-run.js';
import { loadCharacterCatalog } from '../network/character-catalog.js';
import { entranceScene } from './entrance-scene.js';
import { participantFields, type Participant } from './participant-picker.js';
import type { CharacterCatalog } from '../types.js';

export interface WorldSummary { readonly id: string; readonly name: string; readonly contentVersion: string; readonly formatVersion?: string; readonly playMode?: 'solo' | 'shared' | null; }

export function showStartupError(error: unknown): void {
  const panel = document.createElement('section');
  panel.id = 'world-picker';
  const message = document.createElement('p');
  message.textContent = `Start fehlgeschlagen: ${String(error)}`;
  const retry = document.createElement('button');
  retry.textContent = 'Erneut versuchen';
  retry.onclick = () => location.reload();
  panel.append(message, retry);
  document.body.prepend(panel);
}

export async function loadWorlds(): Promise<WorldSummary[]> {
  const response = await fetch('/api/worlds');
  if (!response.ok) throw new Error('Weltliste konnte nicht geladen werden.');
  return await response.json() as WorldSummary[];
}

// Called explicitly by each bootstrap; no DOM work at module import time.
export function chooseWorld(worlds: WorldSummary[], includeParticipant = true): Promise<{ worldId: string; catalog: CharacterCatalog; participant: Participant; playMode?: 'solo' | 'shared'; runCredentials?: RunCredentials }> {
  const panel = document.createElement('section');
  panel.id = 'world-picker';
  panel.className = 'entrance-card';
  panel.setAttribute('aria-labelledby', 'world-picker-title');
  const title = document.createElement('h1');
  title.id = 'world-picker-title';
  title.textContent = includeParticipant ? 'Adventure Chat' : 'Welt auswählen';
  const form = document.createElement('form');
  form.className = 'entrance-form';
  form.noValidate = true;
  const notice = document.createElement('p');
  notice.className = 'entrance-notice';
  const previousError = sessionStorage.getItem('world-selection-error');
  sessionStorage.removeItem('world-selection-error');
  notice.textContent = previousError ? `Bitte Welt und Figur erneut auswählen: ${previousError}` : '';
  const label = document.createElement('label');
  label.htmlFor = 'world-select';
  label.textContent = includeParticipant ? 'Deine Welt' : 'Verfügbare Welten';
  const select = document.createElement('select');
  select.id = 'world-select';
  for (const world of worlds) {
    const option = document.createElement('option');
    option.value = world.id;
    option.textContent = world.name;
    select.append(option);
  }
  const button = document.createElement('button');
  button.id = 'world-enter';
  button.type = 'submit';
  button.textContent = 'Welt betreten';
  button.disabled = worlds.length === 0;
  const modeLabel = document.createElement('label');
  modeLabel.htmlFor = 'play-mode';
  modeLabel.textContent = 'Spielmodus';
  const mode = document.createElement('select');
  mode.id = 'play-mode';
  for (const [value, text] of [['solo', 'Solo'], ['shared', 'Gemeinsam']] as const) {
    const option = document.createElement('option'); option.value = value; option.textContent = text; mode.append(option);
  }
  const entryLabel = document.createElement('label');
  entryLabel.htmlFor = 'solo-entry';
  entryLabel.textContent = 'Solospiel';
  const entry = document.createElement('select');
  entry.id = 'solo-entry';
  const updateEntry = (): void => {
    const show = includeParticipant && !mode.hidden && mode.value === 'solo';
    entryLabel.hidden = entry.hidden = !show;
    entry.replaceChildren();
    if (savedRun(select.value)) {
      const resume = document.createElement('option'); resume.value = 'resume'; resume.textContent = 'Spiel fortsetzen'; entry.append(resume);
    }
    const fresh = document.createElement('option'); fresh.value = 'new'; fresh.textContent = 'Neues Spiel'; entry.append(fresh);
  };
  mode.addEventListener('change', updateEntry);
  const fields = participantFields(includeParticipant);
  fields.element.hidden = !includeParticipant;
  const scene = includeParticipant ? entranceScene(fields.preview, fields.setPerspective) : undefined;
  const layout = document.createElement('div');
  if (scene) layout.className = 'entrance-layout';
  const error = document.createElement('p');
  error.setAttribute('role', 'alert');
  let catalog: CharacterCatalog | undefined;
  let revision = 0;
  const load = async (): Promise<void> => {
    const current = ++revision;
    button.disabled = true;
    catalog = undefined;
    error.textContent = '';
    const worldId = select.value;
    const defaultMode = worlds.find(world => world.id === worldId)?.playMode;
    modeLabel.hidden = mode.hidden = !includeParticipant || !defaultMode;
    if (defaultMode) mode.value = defaultMode;
    updateEntry();
    fields.setCatalog(undefined);
    void scene?.showWorld(worldId);
    try {
      const loaded = await loadCharacterCatalog(worldId);
      if (current !== revision) return;
      catalog = loaded;
      fields.setCatalog(loaded);
      button.disabled = false;
    } catch (e) { if (current === revision) error.textContent = String(e); }
  };
  select.addEventListener('change', () => { void load(); });
  form.append(label, select, modeLabel, mode, entryLabel, entry, fields.element, error, button);
  if (scene) layout.append(scene.element);
  layout.append(form);
  panel.append(title, notice, layout);
  document.body.prepend(panel);
  if (worlds.length) void load();
  return new Promise(resolve => {
    form.addEventListener('submit', event => {
      event.preventDefault();
      if (!catalog || (includeParticipant && !fields.valid())) return;
      scene?.dispose();
      panel.remove();
      const playMode = mode.hidden ? undefined : mode.value as 'solo' | 'shared';
      const runCredentials = playMode === 'solo' && entry.value === 'resume' ? savedRun(select.value) : undefined;
      resolve({ worldId: select.value, catalog, participant: fields.value(),
        ...(playMode && { playMode }), ...(runCredentials && { runCredentials }) });
    });
  });
}
