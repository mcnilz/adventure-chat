import type { ObjectInteraction, ObjectTransition, TransitionFrame } from '../../types.js';
import { editSpriteSheets } from './editor-actor-animation-fields.js';
import type { InteractionFields } from './interaction-fields.js';

export function editObjectTransitions(fields: InteractionFields, interaction: ObjectInteraction,
  supportsFrames: boolean, update: (value: ObjectInteraction) => void,
  error: (message: string, field: string) => void): void {
  const transitions = interaction.transitions ?? [];
  if (interaction.states.length < 2 && !transitions.length) return;
  const group = fields.group('Sichtbare Übergänge', 'object-transitions');
  const states = interaction.states.map(state => [state.id, state.name] as const);
  const assign = (next: readonly ObjectTransition[]) => update({ ...interaction, transitions: next.length ? next : null });
  transitions.forEach((transition, index) => {
    const label = `Übergang ${index + 1}`;
    const row = group.group(label);
    const replace = (next: ObjectTransition) => assign(transitions.map(item => item === transition ? next : item));
    row.select(label + ' von', transition.from, states, from => replace({ ...transition, from }));
    row.select(label + ' nach', transition.to, states, to => replace({ ...transition, to }));
    if (supportsFrames) {
      row.check(label + ' mit Bildfolge', !!transition.frames, enabled => replace(enabled
        ? initialSequence(transition, interaction)
        : { ...transition, frames: null, sprites: null }));
    }
    if (transition.frames && supportsFrames) {
      editFrames(row, label, transition.frames, frames =>
        replace({ ...transition, frames, durationMs: frames.reduce((sum, frame) => sum + frame.durationMs, 0) }));
      const sheets = row.group(`Figurenreaktion · PNG mit ${transition.frames.length} quadratischen Spalten`);
      editSpriteSheets(sheets, label + ' ', transition.sprites, sprites => replace({ ...transition, sprites }), error);
    } else if (!transition.frames) {
      row.number(label + ' Dauer (ms)', transition.durationMs, durationMs => replace({ ...transition, durationMs }));
    }
    row.button(label + ' löschen', () => assign(transitions.filter(item => item !== transition)));
  });
  const available = states.flatMap(([from]) => states
    .filter(([to]) => to !== from && !transitions.some(item => item.from === from && item.to === to))
    .map(([to]) => ({ from, to, durationMs: 600 })));
  const next = available[0];
  if (next && transitions.length < 64) group.button('Übergang hinzufügen', () => assign([...transitions, next]));
}

function initialSequence(transition: ObjectTransition, interaction: ObjectInteraction): ObjectTransition {
  const image = (id: string) => interaction.states.find(state => state.id === id)?.image ?? '';
  const durationMs = Math.max(100, Math.min(5000, Math.round(transition.durationMs)));
  return { ...transition, durationMs, frames: [
    { image: image(transition.from), durationMs: Math.floor(durationMs / 2) },
    { image: image(transition.to), durationMs: Math.ceil(durationMs / 2) }
  ] };
}

function editFrames(fields: InteractionFields, label: string, frames: readonly TransitionFrame[],
  update: (next: readonly TransitionFrame[]) => void): void {
  const total = frames.reduce((sum, frame) => sum + frame.durationMs, 0);
  const group = fields.group(`Bildfolge · ${total} / 5000 ms · danach Zielzustand`);
  frames.forEach((frame, i) => {
    const prefix = `${label} Bild ${i + 1}`;
    const change = (patch: Partial<TransitionFrame>) =>
      update(frames.map((item, index) => index === i ? { ...frame, ...patch } : item));
    group.text(prefix + ' PNG', frame.image, image => change({ image }));
    group.number(prefix + ' Dauer (ms)', frame.durationMs, durationMs => change({ durationMs }));
    if (i > 0) group.button(prefix + ' nach oben', () => {
      const next = [...frames];
      next.splice(i - 1, 2, frame, frames[i - 1]!);
      update(next);
    });
    if (frames.length > 2) group.button(prefix + ' löschen', () => update(frames.filter((_, index) => i !== index)));
  });
  if (frames.length < 16) group.button(label + ' Bild hinzufügen', () =>
    update([...frames, { image: frames.at(-1)!.image, durationMs: 200 }]));
}
