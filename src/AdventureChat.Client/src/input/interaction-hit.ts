import type { NpcCast } from '../state/npc-cast.js';
import type { InteractionVerb, Point, RoomDefinition, RoomExit, RoomObject } from '../types.js';
import { exitAt } from './exit-hit.js';
import { npcAt } from './npc-hit.js';
import type { InteractionTarget } from './observation.js';
import { detailAt } from './room-detail.js';

/** Resolve both mouse buttons against the same visible pixels, including moving objects. */
export function targetsAt(room: RoomDefinition, cast: NpcCast, point: Point, object: RoomObject | undefined,
  exits: readonly RoomExit[] = room.exits ?? []) {
  const npc = npcAt(cast, room, point, object?.depthY ?? -Infinity);
  const exit = exitAt(exits, point);
  const detail = detailAt(room.details, point);

  function forVerb(verb: InteractionVerb): InteractionTarget | null {
    if (npc && (verb === 'talk' || verb === 'give' || verb === 'look')) return { kind: 'npc', npc };
    if (verb !== 'talk' && verb !== 'give') {
      if (verb === 'walk' && exit) return { kind: 'exit', exit };
      if (object && (verb !== 'look' || object.interaction)) return { kind: 'object', object };
      if (exit) return { kind: 'exit', exit };
    }
    return detail ? { kind: 'detail', detail } : null;
  }

  return { object, exit, forVerb };
}
