import type { NpcPresence, RoomDetail, RoomExit, RoomObject } from '../types.js';

export type InteractionTarget =
  | { kind: 'npc'; npc: NpcPresence }
  | { kind: 'object'; object: RoomObject }
  | { kind: 'detail'; detail: RoomDetail }
  | { kind: 'exit'; exit: RoomExit };

export function observationLabel(target: InteractionTarget | null, stateOf: (id: string) => string | undefined): string | undefined {
  switch (target?.kind) {
    case 'npc': return target.npc.name;
    case 'detail': return target.detail.name;
    case 'object': {
      const { id, interaction } = target.object;
      const state = stateOf(id) ?? interaction?.initialState;
      return interaction?.states.find(candidate => candidate.id === state)?.targetName ?? interaction?.name;
    }
    case 'exit': return target.exit.label?.trim() || 'Ausgang';
  }
  return undefined;
}

export function describeObservation(
  target: InteractionTarget | null,
  stateOf: (objectId: string) => string | undefined
): string {
  switch (target?.kind) {
    case 'npc':
      return `${target.npc.name} weiß bestimmt mehr über diesen Ort. Ich könnte nachfragen.`;
    case 'detail': return target.detail.description;
    case 'exit': {
      const label = target.exit.label?.trim();
      return label
        ? `„${label}“ steht am Ausgang. Mal sehen, was dahinter liegt.`
        : 'Ein Durchgang. Mal sehen, wo er hinführt.';
    }
    case 'object': {
      const { id, interaction } = target.object;
      if (!interaction) break;
      const stateId = stateOf(id) ?? interaction.initialState;
      const stateName = interaction.states.find(state => state.id === stateId)?.name?.trim();
      return stateName || interaction.name;
    }
  }
  return 'Hier fällt mir nichts Besonderes auf.';
}
