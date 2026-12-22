import { writeFileSync } from 'node:fs';
import { pixelArtRaster } from './pixel-art-raster.mjs';

const output = new URL('../worlds/reference/assets/images/', import.meta.url);
const brass = ['#372529', '#7d4829', '#b97836', '#e3ad52', '#ffdb83', '#fff0b0'];
const oak = ['#33252c', '#713d2d', '#a46c44', '#ce925b', '#e2b280'];
const tin = ['#29252b', '#4b5360', '#7c8390', '#bbc9bf', '#eef0d3'];
const red = ['#492634', '#8e3040', '#b3413f', '#d45042', '#f28160', '#ffd5ab'];
const water = ['#112d53', '#144472', '#1d5e8b', '#3688a5', '#71b9bb'];

function cork({ ellipse, line, rect }, x, y) {
  ellipse(x, y, 7, 9, (nx, ny) => {
    const distance = nx * nx + ny * ny;
    if (distance > .80) return red[0];
    if (ny > .53) return red[1];
    if (nx + ny < -.50) return red[4];
    return nx > .40 ? red[2] : red[3];
  });
  line(x - 4, y - 5, x - 1, y - 7, red[5]);
  rect(x + 2, y - 3, 1, 1, red[1]);
  rect(x - 3, y + 3, 1, 1, red[2]);
  line(x - 1, y + 1, x + 5, y - 1, '#8a513e');
  line(x - 1, y, x + 5, y - 2, '#c6a579');
}

function key({ ellipse, line, rect }, x, y, compact = false) {
  const radius = compact ? 4 : 5;
  const length = compact ? 9 : 12;
  ellipse(x, y, radius, radius, (nx, ny) => {
    const distance = nx * nx + ny * ny;
    if (distance < .18) return undefined;
    if (distance < .35 || distance > .79) return brass[0];
    return nx + ny < -.10 ? brass[4] : brass[2];
  });
  line(x + radius - 1, y, x + length, y + 3, brass[0], 4);
  line(x + radius - 1, y + 1, x + length, y + 4, brass[3], 2);
  line(x + radius, y + 1, x + length, y + 4, brass[4]);
  rect(x + length - 4, y + 4, 3, 4, brass[1]);
  rect(x + length - 3, y + 4, 1, 3, brass[4]);
  rect(x + length, y + 5, 3, 3, brass[1]);
  rect(x + length + 1, y + 5, 1, 2, brass[3]);
  rect(x - 2, y - radius + 1, 4, 1, brass[5]);
}

function wax({ ellipse, rect, line }) {
  const x = 4;
  const y = 5;
  rect(x + 1, y + 6, 22, 12, tin[0]);
  rect(x + 2, y + 6, 20, 12, tin[2]);
  ellipse(x + 12, y + 17, 11, 5, (nx, ny) =>
    nx * nx + ny * ny > .78 ? tin[0] : ny < .45 ? tin[3] : tin[1]);
  rect(x + 4, y + 10, 15, 7, '#a1582e');
  rect(x + 5, y + 11, 13, 5, '#d6a750');
  line(x + 6, y + 15, x + 17, y + 15, '#f3d683');
  ellipse(x + 12, y + 7, 12, 7, (nx, ny) => {
    const distance = nx * nx + ny * ny;
    if (distance > .82) return tin[0];
    if (distance > .58) return nx + ny < .15 ? tin[4] : tin[2];
    if (distance > .39) return brass[2];
    return nx + ny < .1 ? brass[4] : brass[3];
  });
  line(x + 7, y + 6, x + 11, y + 4, brass[5]);
  line(x + 15, y + 7, x + 18, y + 8, brass[2]);
  rect(x + 7, y + 13, 8, 1, '#76482b');
}

function boatHook(sprite, x, y, dx, dy) {
  const scale = Math.hypot(dx, dy);
  // Draw along the shaft, with offsets perpendicular to it.
  const stroke = (start, side, end, endSide, color, width = 1) => {
    sprite.line(
      Math.round(x + start * dx - side * dy),
      Math.round(y + start * dy + side * dx),
      Math.round(x + end * dx - endSide * dy),
      Math.round(y + end * dy + endSide * dx),
      color, Math.max(1, Math.round(width * scale))
    );
  };
  stroke(0, -2, 70, -2, oak[0], 5);
  stroke(0, -1, 70, -1, oak[2], 3);
  stroke(3, -1, 68, -1, oak[4]);
  stroke(2, 1, 18, 1, oak[1]);
  stroke(31, 1, 45, 1, oak[1]);
  stroke(52, 1, 63, 1, oak[1]);
  stroke(0, -2, 2, -2, '#68473d', 4);
  stroke(64, -2, 74, -2, brass[0], 5);
  stroke(65, -1, 73, -1, brass[3], 3);
  stroke(66, -1, 68, -1, brass[5]);
  stroke(73, -1, 81, -1, brass[1], 3);
  stroke(74, -1, 81, -1, brass[4]);
  stroke(75, 0, 76, 5, brass[1], 3);
  stroke(76, 5, 74, 8, brass[1], 3);
  stroke(74, 8, 70, 8, brass[1], 3);
  stroke(74, 0, 75, 5, brass[4]);
  stroke(75, 5, 73, 8, brass[4]);
  stroke(73, 8, 69, 8, brass[3]);
}

function wallMounts(withHook) {
  const art = pixelArtRaster(22, 86);
  const { ellipse, line, rect } = art;
  for (const [x, y] of [[11, 27], [9, 64]]) {
    ellipse(x + 1, y + 2, 7, 5, () => '#1d1824ab');
    rect(x - 5, y - 2, 11, 5, '#3c2930');
    rect(x - 5, y - 2, 11, 1, '#956540');
    rect(x - 4, y, 1, 1, '#dcb383');
    rect(x + 4, y, 1, 1, '#dcb383');
  }
  if (withHook) {
    line(12, 83, 16, 5, '#211725b0', 4);
    boatHook(art, 8, 81, .057, -.94);
  }
  for (const [x, y] of [[11, 27], [9, 64]]) {
    line(x - 3, y, x - 3, y + 3, tin[0], 2);
    line(x - 3, y + 3, x + 3, y + 3, tin[0], 2);
    line(x + 3, y + 2, x + 3, y, tin[1], 2);
    line(x - 3, y + 2, x + 2, y + 2, tin[2]);
    rect(x - 3, y + 1, 1, 2, tin[3]);
  }
  return art;
}

function ripples({ ellipse, line }, x, y) {
  ellipse(x, y, 15, 4, (nx, ny) => {
    const distance = nx * nx + ny * ny;
    return distance > .61 && (nx + ny < -.55 || nx + ny > .64) ? water[3] : undefined;
  });
  ellipse(x - 2, y + 2, 8, 3, (nx, ny) => {
    return nx * nx + ny * ny > .61 && ny + nx > .4 ? water[4] : undefined;
  });
  line(x - 15, y + 5, x - 6, y + 5, water[2]);
  line(x + 7, y - 2, x + 13, y - 2, water[4]);
}

function floatingKey() {
  const art = pixelArtRaster(38, 27);
  const { line, rect, ellipse } = art;
  ripples(art, 18, 17);
  ellipse(16, 16, 10, 4, () => '#10315cb8');
  for (const [x, y, length, color] of [
    [11, 18, 7, red[1]], [14, 20, 4, '#a24f57c7'], [11, 22, 5, '#793b58a8'], [18, 23, 3, '#4e375d9a']
  ]) {
    rect(x, y, length, 1, color);
  }
  cork(art, 15, 10);
  line(15, 17, 10, 17, water[4]);
  line(22, 8, 25, 10, '#594454', 2);
  line(25, 10, 25, 13, '#d0aa81');
  key(art, 25, 14, true);
  rect(26, 11, 2, 1, brass[5]);
  return art;
}

function landedHook() {
  const art = pixelArtRaster(100, 70);
  ripples(art, 35, 17);
  art.line(7, 52, 89, 60, '#271d3094', 3);
  boatHook(art, 6, 49, .99, .10);
  return art;
}

function coiledRope() {
  const art = pixelArtRaster(25, 13);
  const { ellipse, line, dot } = art;
  ellipse(12, 8, 11, 4, () => '#271d3070');
  ellipse(12, 6, 11, 5, (nx, ny) => {
    const distance = nx * nx + ny * ny;
    if (distance < .15) return undefined;
    if (distance > .87) return '#49333c';
    if (distance > .71 || distance < .27) return '#81533e';
    if (distance > .51 || distance < .37) return ny < .2 ? '#c39a69' : '#a17452';
    return '#a77b54';
  });
  line(9, 8, 16, 9, '#b78c60');
  line(16, 9, 22, 7, '#c6a174');
  line(22, 7, 24, 9, '#a97c54');
  dot(18, 3, '#d6ae77');
  return art;
}

function item(draw) {
  const art = pixelArtRaster(32, 32);
  draw(art);
  return art;
}

const assets = {
  'boat-hook-wall': wallMounts(true),
  'boat-hook-wall-empty': wallMounts(false),
  'harbour-key-float': floatingKey(),
  'harbour-hook-landed': landedHook(),
  'harbour-cleared-rope': coiledRope(),
  'item-hook': item(art => boatHook(art, 4, 27, .29, -.28)),
  'item-key': item(art => {
    cork(art, 10, 10);
    art.line(16, 9, 18, 16, '#bb9671');
    key(art, 16, 19);
  }),
  'item-wax': item(wax)
};

for (const [name, art] of Object.entries(assets)) {
  writeFileSync(new URL(`${name}.png`, output), art.png());
}
