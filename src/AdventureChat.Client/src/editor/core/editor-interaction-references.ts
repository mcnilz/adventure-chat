import type { ObjectAction } from '../../types.js';
import type { RoomView } from './editor-types.js';

export function hasActionReference(rooms: readonly RoomView[], room: string, object: string, state?: string): boolean {
  const matches = (target: { room?: string | null; object?: string | null; state?: string | null }) =>
    target.room === room && target.object === object && (state === undefined || target.state === state);
  return rooms.some(source => source.objects?.some(item => item.interaction?.actions.some(action =>
    action.effects?.some(matches) || action.requirements?.some(group => group.anyOf.some(matches)))));
}

export function referencesState(action: ObjectAction, state: string): boolean {
  return action.from === state || action.to === state;
}

export function blocksExit(room: RoomView, exitId: string): boolean {
  return room.objects?.some(object => object.interaction?.states.some(state =>
    state.blockedExits?.some(id => id.toLowerCase() === exitId.toLowerCase()))) ?? false;
}
