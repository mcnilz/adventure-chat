import { isNpcActor } from '../state/npc-cast.js';
import type { Character, Point, RoomDefinition, RoomExit, RoomObject } from '../types.js';
import { actorHeightAt } from './depth-scale.js';

const glyphs = {
  object: [
    '   #   ',
    '  ###  ',
    ' ## ## ',
    '## # ##',
    ' ## ## ',
    '  ###  ',
    '   #   ',
  ],
  npc: [
    ' ##### ',
    '#######',
    '# # # #',
    '#######',
    ' ##### ',
    '  ##   ',
    '  #    ',
  ],
  exit: [
    '   #   ',
    '   ##  ',
    '   ### ',
    '#######',
    '   ### ',
    '   ##  ',
    '   #   ',
  ],
};

function drawBadge(ctx: CanvasRenderingContext2D, point: Point, kind: keyof typeof glyphs, left: number, right: number): void {
  if (point.x + 9 < left || point.x - 9 >= right) return;
  const x = left + Math.round(point.x - left);
  const y = Math.max(9, Math.round(point.y));
  ctx.fillStyle = '#211923';
  ctx.fillRect(x - 9, y - 6, 19, 13);
  ctx.fillRect(x - 7, y - 8, 15, 17);
  ctx.fillStyle = kind === 'exit' ? '#7ef4dc' : '#ffcf73';
  const glyph = glyphs[kind];
  for (const [row, line] of glyph.entries()) {
    for (let column = 0; column < line.length; column++) {
      if (line[column] === '#') ctx.fillRect(x + column * 2 - 6, y + row * 2 - 6, 2, 2);
    }
  }
}

function exitAnchor(exit: RoomExit): Point {
  const bounds = exit.bounds;
  return bounds
    ? { x: bounds.x + bounds.width / 2, y: bounds.y + Math.min(18, bounds.height / 2) }
    : { x: exit.position.x, y: exit.position.y - 16 };
}

function representsPassage(object: RoomObject, exit: RoomExit): boolean {
  // A remote switch can also block an exit, so the state link and placement must both agree.
  const exitId = exit.id.toLowerCase();
  if (!object.interaction?.states.some(state => state.blockedExits?.some(id => id.toLowerCase() === exitId))) return false;
  const { position, size } = object;
  const anchor = exitAnchor(exit);
  return anchor.x >= position.x && anchor.x <= position.x + size.width &&
    anchor.y >= position.y && anchor.y <= position.y + size.height;
}

export function drawInteractionHints(ctx: CanvasRenderingContext2D, room: RoomDefinition,
  objects: readonly RoomObject[], characters: readonly Character[], left: number, right: number): void {
  const exits = room.exits ?? [];
  for (const object of objects) {
    if (!object.interaction || exits.some(exit => representsPassage(object, exit))) continue;
    drawBadge(ctx, { x: object.position.x + object.size.width / 2, y: object.position.y - 10 }, 'object', left, right);
  }

  for (const character of characters) {
    if (!isNpcActor(character)) continue;
    const { x, y } = character.position;
    drawBadge(ctx, { x, y: y - actorHeightAt(room, y) - 27 }, 'npc', left, right);
  }

  for (const exit of exits) drawBadge(ctx, exitAnchor(exit), 'exit', left, right);
}
