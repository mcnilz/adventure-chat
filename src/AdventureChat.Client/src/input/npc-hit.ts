import { actorHeightAt } from '../rendering/depth-scale.js';
import type { NpcCast } from '../state/npc-cast.js';
import type { NpcPresence, Point, RoomDefinition } from '../types.js';

export function npcAt(cast: NpcCast, room: RoomDefinition, point: Point, occludingDepth: number): NpcPresence | undefined {
  let front: NpcPresence | undefined;
  let depth = -Infinity;
  for (const { character, npc } of cast.entries) {
    const position = character.position;
    if (occludingDepth > position.y || position.y <= depth || point.y > position.y) continue;
    const height = actorHeightAt(room, position.y);
    const aspect = character.appearance ? character.appearance.frameWidth / character.appearance.frameHeight : 0.75;
    if (Math.abs(position.x - point.x) <= height * aspect / 2 && point.y >= position.y - height) {
      front = npc;
      depth = position.y;
    }
  }
  return front;
}
