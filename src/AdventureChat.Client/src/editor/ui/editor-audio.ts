import type { RoomAudio } from '../../types.js';
import type { EditorState } from '../core/editor-state.js';
import type { RoomView } from '../core/editor-types.js';
import type { EditorFormat } from './editor-format.js';
import { InteractionFields, updateInteractionForm } from './interaction-fields.js';

type ActionSound = NonNullable<RoomAudio['actions']>[number];

function choices(room: RoomView): Map<string, Map<string, string>> {
  const result = new Map<string, Map<string, string>>();
  for (const object of room.objects ?? []) {
    const actions = object.interaction?.actions;
    if (actions?.length) result.set(object.id, new Map(actions.map(action => [action.id, action.name])));
  }
  return result;
}

export class EditorAudio {
  private readonly root = document.querySelector<HTMLElement>('#room-audio')!;
  private readonly form = this.root.querySelector<HTMLElement>('.interaction-panel')!;
  private readonly error = this.root.querySelector<HTMLElement>('[role="alert"]')!;
  private enabled = false;
  private index = 0;

  public constructor(private readonly state: EditorState, private readonly changed: () => void) {}

  public update(format: EditorFormat, reset = false): void {
    if (reset) this.index = 0;
    this.enabled = format.supportsAudio();
    this.root.hidden = !this.enabled;
    this.error.hidden = true;
    if (this.enabled) this.render();
    else this.form.replaceChildren();
  }

  public validate(): boolean {
    const room = this.state.getRoom();
    const audio = room.audio;
    if (!audio) return true;
    if (!this.enabled) return this.report('Wähle Weltformat 1.25.0, um die Raumklänge zu bearbeiten oder zu entfernen.');
    const wav = /^assets\/audio\/[a-zA-Z0-9_-]{1,64}\.wav$/;
    const hint = 'Verwende einen WAV-Pfad wie assets/audio/glocke.wav.';
    if (audio.music && !wav.test(audio.music) || audio.ambience && !wav.test(audio.ambience))
      return this.report(hint);
    const available = choices(room);
    const assigned = new Set<string>();
    for (const [i, cue] of (audio.actions ?? []).entries()) {
      if (!available.get(cue.objectId)?.has(cue.actionId))
        return this.report('Die zugeordnete Aktion fehlt. Wähle eine andere oder entferne den Klang.', i);
      if (!wav.test(cue.sound)) return this.report(hint, i);
      const key = cue.objectId + '/' + cue.actionId;
      if (assigned.has(key)) return this.report('Pro Objekt und Aktion ist nur ein Klang möglich.', i);
      assigned.add(key);
    }
    this.error.hidden = true;
    return true;
  }

  private report(message: string, index?: number): false {
    if (index !== undefined) { this.index = index; this.render(); }
    this.root.hidden = this.error.hidden = false;
    this.error.textContent = message;
    this.error.scrollIntoView({ block: 'nearest' });
    return false;
  }

  private render(): void {
    this.error.hidden = true;
    const next = document.createElement('div');
    const fields = new InteractionFields(next);
    const room = this.state.getRoom();
    const audio = room.audio ?? {};
    const save = (patch: RoomAudio) => {
      this.state.setAudio({ ...audio, ...patch });
      this.changed();
      this.render();
    };
    fields.text('Musik-WAV', audio.music ?? '', music => save({ music: music || null }));
    fields.text('Umgebungs-WAV', audio.ambience ?? '', ambience => save({ ambience: ambience || null }));
    const actions = audio.actions ?? [];
    const available = choices(room);
    this.index = Math.min(this.index, Math.max(0, actions.length - 1));
    const cue = actions[this.index];
    if (cue) {
      const group = fields.group('Bestätigte Aktion');
      group.select('Aktionsklang auswählen', String(this.index), actions.map((item, i) =>
        [String(i), `${item.objectId} · ${item.actionId}`] as const),
        value => { this.index = Number(value); this.render(); });
      const change = (patch: Partial<ActionSound>) =>
        save({ actions: actions.map(item => item === cue ? { ...item, ...patch } : item) });
      const objects = [...available.keys()].map(id => [id, id] as const);
      if (!available.has(cue.objectId)) objects.push([cue.objectId, cue.objectId + ' (fehlt)']);
      group.select('Klangobjekt', cue.objectId, objects, objectId => {
        const actionId = available.get(objectId)?.keys().next().value;
        if (actionId) change({ objectId, actionId });
      });
      const list: [string, string][] = [...(available.get(cue.objectId) ?? [])].map(([id, name]) => [id, `${name} (${id})`]);
      if (!available.get(cue.objectId)?.has(cue.actionId)) list.push([cue.actionId, cue.actionId + ' (fehlt)']);
      group.select('Klangaktion', cue.actionId, list, actionId => change({ actionId }));
      group.text('Aktions-WAV', cue.sound, sound => change({ sound }));
      group.button('Aktionsklang entfernen', () =>
        save({ actions: actions.length === 1 ? null : actions.filter(item => item !== cue) }));
    }
    if (actions.length < 64) {
      for (const [objectId, options] of available) {
        const actionId = [...options.keys()].find(id => !actions.some(a => a.objectId === objectId && a.actionId === id));
        if (!actionId) continue;
        fields.button('Aktionsklang hinzufügen', () => {
          this.index = actions.length;
          save({ actions: [...actions, { objectId, actionId, sound: '' }] });
        });
        break;
      }
    }
    updateInteractionForm(this.form, next);
  }
}
