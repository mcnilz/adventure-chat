import type { InteractionVerb, NpcPresence, RoomObject } from '../types.js';

export const VERB_PHRASES: Record<InteractionVerb, string> = {
  give: 'Gib', take: 'Nimm', walk: 'Gehe zu', open: 'Öffne', close: 'Schließe', pull: 'Ziehe', push: 'Drücke', use: 'Benutzen', talk: 'Spreche mit',
  look: 'Sieh an'
};

const aliases = {
  take: ['take', 'nehmen', 'nimm'],
  open: ['open', 'öffnen', 'oeffnen', 'öffne', 'oeffne'],
  close: ['close', 'schließen', 'schliessen', 'schließe', 'schliesse'],
  pull: ['pull', 'ziehen', 'ziehe'],
  push: ['push', 'drücken', 'druecken', 'drücke', 'druecke'],
};

export const ACTION_VERBS = [
  ['take', 'Nehmen'], ['open', 'Öffnen'], ['close', 'Schließen'], ['pull', 'Ziehen'], ['push', 'Drücken'], ['use', 'Benutzen']
] as const;

export function verbForActionName(name: string): string {
  return Object.entries(aliases).find(([, names]) => names.includes(name.toLowerCase()))?.[0]
    ?? (['use', 'benutzen', 'benutze'].includes(name.toLowerCase()) ? 'use' : '');
}

export function actionForVerb(object: RoomObject, state: string | undefined, verb: InteractionVerb, useItem?: string,
  legacyFallback = true): string | null {
  const actions = object.interaction?.actions ?? [];
  if (verb === 'walk' || verb === 'look' || verb === 'give') return null;
  const matchesVerb = (action: (typeof actions)[number]) =>
    verbForActionName(action.id) === verb || verbForActionName(action.name) === verb;
  const matching = actions.find(action => !action.giveToNpc && action.from === state && (useItem ? action.useItem === useItem : !action.useItem && matchesVerb(action)));
  if (matching) return matching.id;
  if (verb === 'use' && !useItem && !actions.some(action => !action.giveToNpc && matchesVerb(action)))
    return actions.find(action => !action.giveToNpc && action.from === state && !action.useItem &&
      (legacyFallback || (verbForActionName(action.id) !== 'take' && verbForActionName(action.name) !== 'take')))?.id ?? null;
  return null;
}

export function giftTarget(objects: readonly RoomObject[], stateOf: (id: string) => string | undefined,
  npc: NpcPresence, itemId: string): { object: RoomObject; actionId: string } | undefined {
  for (const object of objects) {
    const action = object.interaction?.actions.find(candidate => candidate.from === stateOf(object.id) &&
      candidate.giveToNpc === npc.id && candidate.useItem === itemId);
    if (action && object.interaction) return {
      object: { ...object, usePoints: null, interaction: { ...object.interaction, usePoint: npc.talkPoint, useRadius: 2 } },
      actionId: action.id
    };
  }
  return undefined;
}
