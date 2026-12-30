import type { ActionAlternative, ActionRequirement, ObjectAction } from '../../types.js';
import type { RoomView } from '../core/editor-types.js';
import type { InteractionFields } from './interaction-fields.js';

interface Target {
  label: string;
  value: ActionAlternative;
  states?: readonly { id: string; name: string }[];
}

function targetKey(value: ActionAlternative): string {
  if (value.discovery != null) return 'discovery:' + value.discovery;
  if (value.item != null) return 'item:' + value.item;
  return value.room + '/' + value.object;
}

function targetsFor(rooms: readonly RoomView[]): Map<string, Target> {
  const targets = new Map<string, Target>();
  const add = (target: Target) => targets.set(targetKey(target.value), target);
  const discovery = (id: string) => add({ label: 'Erkenntnis · ' + id, value: { discovery: id } });
  for (const room of rooms) {
    for (const detail of room.details ?? []) if (detail.discovery) discovery(detail.discovery.id);
    for (const object of room.objects ?? []) {
      const interaction = object.interaction;
      if (!interaction?.states.length) continue;
      add({ label: room.name + ' / ' + interaction.name, states: interaction.states,
        value: { room: room.id, object: object.id, state: interaction.initialState } });
      for (const state of interaction.states) {
        const item = state.inventoryItem;
        if (item) add({ label: 'Fund · ' + item.name + ' (' + item.id + ')', value: { item: item.id } });
      }
      for (const action of interaction.actions) if (action.grantDiscovery) discovery(action.grantDiscovery);
    }
  }
  return targets;
}

export function editRequirements(fields: InteractionFields, action: ObjectAction, rooms: readonly RoomView[],
  update: (next: ObjectAction) => void): void {
  const grant = fields.text('Erkenntnis-ID bei Erfolg (optional)', action.grantDiscovery ?? '',
    id => update({ ...action, grantDiscovery: id || null }));
  grant.pattern = '[A-Za-z0-9_\\-]{1,64}';
  grant.title = '1 bis 64 Buchstaben (A–Z, a–z), Ziffern, Unterstriche oder Bindestriche';
  const groups = action.requirements ?? [];
  const targets = targetsFor(rooms);
  const choices = [...targets].map(([key, target]) => [key, target.label] as const);
  const save = (next: ActionRequirement[]) => update({ ...action, requirements: next.length ? next : null });
  const first = choices[0] && targets.get(choices[0][0])?.value;
  const panel = fields.group('Voraussetzungen · alle Gruppen müssen zutreffen', 'requirements');
  groups.forEach((group, i) => {
    const number = i + 1;
    const section = panel.group('Gruppe ' + number + ' · eine Möglichkeit genügt');
    const replace = (next: ActionRequirement) => save(groups.map((current, index) => index === i ? next : current));
    const hint = section.text('Hinweis ' + number, group.hint, hint => replace({ ...group, hint }));
    hint.required = true;
    hint.title = 'Die erste nicht erfüllte Gruppe liefert den Hinweis (1 bis 200 Zeichen).';
    const options = group.anyOf;
    const change = (anyOf: ActionAlternative[]) => replace({ ...group, anyOf });
    options.forEach((option, j) => {
      const label = number + '.' + (j + 1);
      const set = (next: ActionAlternative) => change(options.map((alt, index) => index === j ? next : alt));
      const key = targetKey(option);
      const selected = targets.get(key);
      section.select('Möglichkeit ' + label, key, selected ? choices : [...choices, [key, key + ' (fehlt)']],
        value => { const target = targets.get(value); if (target) set(target.value); });
      if (selected?.states) {
        const states = selected.states.map(state => [state.id, state.name] as const);
        const current = option.state ?? '';
        if (!selected.states.some(state => state.id === current)) states.push([current, current + ' (fehlt)']);
        section.select('Erforderlicher Zustand ' + label, current, states, state => set({ ...option, state }));
      }
      if (options.length > 1) section.button('Möglichkeit ' + label + ' löschen',
        () => change(options.filter((_, index) => index !== j)));
    });
    if (first && options.length < 8) section.button('Alternative für Gruppe ' + number + ' hinzufügen',
      () => change([...options, first]));
    if (i > 0) section.button('Gruppe ' + number + ' nach oben', () => {
      const reordered = [...groups];
      reordered.splice(i - 1, 2, group, groups[i - 1]!);
      save(reordered);
    });
    section.button('Gruppe ' + number + ' löschen', () => save(groups.filter((_, index) => index !== i)));
  });
  if (first && groups.length < 8) panel.button('Voraussetzung hinzufügen', () => save([...groups, { hint: '', anyOf: [first] }]));
}
