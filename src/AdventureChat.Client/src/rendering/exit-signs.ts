import { EXIT_TRIGGER_DISTANCE } from '../constants.js';
import type { Point, RoomDefinition, RoomExit } from '../types.js';

// Keep the arrow inside the actual clickable door or floor circle, even on small exits.
export function exitAnchor(exit: RoomExit, roomHeight: number): Point {
  const bounds = exit.bounds;
  if (bounds) return { x: bounds.x + bounds.width / 2, y: bounds.y + Math.min(18, bounds.height / 2) };
  // A floor exit can also be the spawn. Keep the standing figure visible above the sign.
  const offset = Math.max(0, Math.min(12, (exit.radius ?? EXIT_TRIGGER_DISTANCE) - 11));
  const { x, y } = exit.position;
  return { x, y: y + (y + offset + 10 <= roomHeight ? offset : -offset) };
}

function drawArrow(ctx: CanvasRenderingContext2D, leftward: boolean, highlighted: boolean): void {
  if (leftward) ctx.scale(-1, 1);
  // Stepped brass rim on the same pixel grid as the interaction hints.
  ctx.fillStyle = '#171422';
  ctx.fillRect(-12, -7, 25, 15);
  ctx.fillRect(-10, -9, 21, 19);
  ctx.fillStyle = highlighted ? '#ffdc88' : '#b88450';
  ctx.fillRect(-11, -6, 23, 13);
  ctx.fillRect(-9, -8, 19, 17);
  ctx.fillStyle = '#13272a';
  ctx.fillRect(-10, -5, 21, 11);
  ctx.fillRect(-8, -7, 17, 15);
  ctx.fillStyle = highlighted ? '#7ef4dc' : '#58d6c3';
  ctx.fillRect(-7, -1, 14, 3);
  for (let i = 0; i < 3; i++) ctx.fillRect(1 + i * 2, -5 + i * 2, 2, 11 - i * 4);
}

function drawLabel(ctx: CanvasRenderingContext2D, label: string, x: number, y: number,
  left: number, right: number, below: boolean): void {
  ctx.font = 'bold 12px sans-serif';
  ctx.textBaseline = 'middle';
  const width = Math.min(Math.ceil(ctx.measureText(label).width) + 14, right - left - 4);
  if (width <= 14) return;
  const start = Math.max(left + 2, Math.min(x - Math.floor(width / 2), right - width - 2));
  const top = Math.max(1, Math.min(ctx.canvas.height - 21, below || y < 35 ? y + 13 : y - 33));
  ctx.fillStyle = '#171422';
  ctx.fillRect(start - 1, top - 1, width + 2, 21);
  ctx.fillStyle = '#d7ab69';
  ctx.fillRect(start, top, width, 19);
  ctx.fillStyle = '#13272a';
  ctx.fillRect(start + 1, top + 1, width - 2, 17);
  ctx.fillStyle = '#fff2c9';
  ctx.fillText(label, start + 7, top + 10, width - 14);
}

export function drawExitSigns(ctx: CanvasRenderingContext2D, room: RoomDefinition,
  hovered: RoomExit | null, showLabels: boolean, left: number, right: number): void {
  for (const exit of room.exits ?? []) {
    const anchor = exitAnchor(exit, room.height);
    if (anchor.x < left || anchor.x >= right) continue;
    const x = left + Math.round(anchor.x - left);
    const y = Math.round(anchor.y);
    const highlighted = showLabels || exit.id === hovered?.id;
    ctx.save();
    if (highlighted) drawLabel(ctx, exit.label?.trim() || exit.targetRoomId, x, y, left, right, !exit.bounds && y + 34 <= room.height);
    ctx.translate(x, y);
    const bottomExit = exit.bounds && exit.bounds.y + exit.bounds.height === room.height;
    if (bottomExit) ctx.rotate(Math.PI / 2);
    drawArrow(ctx, !bottomExit && anchor.x < room.width / 2, highlighted);
    ctx.restore();
  }
}
