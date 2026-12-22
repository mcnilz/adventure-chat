import { writeFileSync } from 'node:fs';
import { createPng } from './png.js';

const ink = '#1c1219';
const oak = ['#2b1721', '#3b211f', '#573022', '#713d24', '#8e4d28', '#ad6732', '#d08b43'];
const brass = ['#2a1c24', '#502b22', '#764425', '#a06531', '#ca9350', '#e7b767', '#ffe1a0'];
const iron = ['#141923', '#242b34', '#303b42', '#445153', '#65706a', '#8e8872'];
const slate = ['#162628', '#1d3331', '#253f39', '#324b43', '#496255'];
const clear = '#00000000';
const paint = new Map();

function raster(width, height) {
  const pixels = Array(width * height).fill(clear);
  const pixel = (x, y, color) => {
    if (x >= 0 && x < width && y >= 0 && y < height) pixels[y * width + x] = color;
  };
  const area = (x, y, w, h, colorAt) => {
    for (let dy = 0; dy < h; dy++) {
      for (let dx = 0; dx < w; dx++) {
        const color = colorAt(dx, dy);
        if (color) pixel(x + dx, y + dy, color);
      }
    }
  };
  const rect = (x, y, w, h, color) => area(x, y, w, h, () => color);
  const line = (x0, y0, x1, y1, color, weight = 1) => {
    const steps = Math.max(Math.abs(x1 - x0), Math.abs(y1 - y0), 1);
    for (let step = 0; step <= steps; step++) {
      const x = Math.round(x0 + (x1 - x0) * step / steps);
      const y = Math.round(y0 + (y1 - y0) * step / steps);
      rect(x, y, weight, weight, color);
    }
  };
  const bevel = (x, y, w, h, shades) => {
    rect(x, y, w, h, shades[0]);
    rect(x + 1, y + 1, w - 2, h - 2, shades[2]);
    rect(x + 1, y + 1, w - 2, 1, shades[4]);
    rect(x + 1, y + 2, 1, h - 4, shades[3]);
    rect(x + w - 2, y + 2, 1, h - 3, shades[1]);
  };
  const ellipse = (x, y, rx, ry, shade) => {
    area(x - rx, y - ry, rx * 2 + 1, ry * 2 + 1, (dx, dy) => {
      const nx = (dx - rx) / rx;
      const ny = (dy - ry) / ry;
      return nx * nx + ny * ny <= 1 ? shade(nx, ny) : undefined;
    });
  };
  const wood = (x, y, w, h, vertical, tone) => area(x, y, w, h, (dx, dy) => {
    const across = vertical ? dx : dy;
    const along = vertical ? dy : dx;
    const grain = Math.floor(across + Math.sin(along / 7 + x) * 1.15 + Math.sin(along / 19 + y));
    const variation = noise(grain + x, y + Math.floor(along / 15));
    if (across === 0) return oak[tone + 1];
    if (across === (vertical ? w : h) - 1) return oak[tone - 2];
    return oak[tone + (variation > .79 ? 1 : variation < .23 ? -1 : 0)];
  });
  return {
    pixel, area, rect, line, bevel, ellipse, wood,
    png: () => createPng(width, height, (x, y) => rgba(pixels[y * width + x]))
  };
}

function noise(x, y) {
  const bits = Math.imul(x + 1, 0x45d9f3b) ^ Math.imul(y + 1, 0x119de1f3);
  return ((bits ^ (bits >>> 13)) & 255) / 255;
}

function rgba(hex) {
  if (!paint.has(hex)) {
    const channels = hex.slice(1).match(/../g).map(channel => Number.parseInt(channel, 16));
    if (channels.length === 3) channels.push(255);
    paint.set(hex, channels);
  }
  return paint.get(hex);
}

function rivet(sprite, x, y) {
  sprite.ellipse(x, y, 2, 2, (nx, ny) => brass[nx + ny < -.5 ? 5 : nx + ny > .5 ? 1 : 3]);
}

function gear(sprite, x, y, radius, teeth, finish = brass) {
  sprite.area(x - radius, y - radius, radius * 2 + 1, radius * 2 + 1, (dx, dy) => {
    const px = dx - radius;
    const py = dy - radius;
    const angle = Math.atan2(py, px);
    const distance = Math.hypot(px, py);
    const tooth = Math.cos(angle * teeth) > -.15;
    const outer = radius - (tooth ? 0 : 2);
    const spoke = Math.cos(angle * (teeth / 2)) > .79;
    if (distance > outer || (distance > 3 && distance < radius - 5 && !spoke)) return undefined;
    if (distance > outer - 1 || Math.abs(distance - (radius - 5)) < .55) {
      return finish[px + py < 0 ? 4 : 0];
    }
    return finish[px + py < -radius / 3 ? 3 : 2];
  });
  rivet(sprite, x, y);
}

function door() {
  const sprite = raster(40, 100);
  const { rect, wood, bevel, ellipse } = sprite;
  rect(0, 98, 40, 2, ink);
  bevel(1, 7, 38, 91, oak);
  rect(3, 5, 34, 3, oak[2]);
  rect(6, 3, 28, 2, oak[4]);
  rect(10, 1, 20, 2, oak[3]);
  rect(16, 0, 8, 1, oak[2]);
  for (let slat = 0; slat < 4; slat++) wood(5 + 8 * slat, 10, 7, 85, true, slat < 2 ? 3 : 2);
  for (const y of [15, 80]) {
    bevel(4, y, 32, 9, iron);
    rect(6, y + 2, 18, 1, brass[2]);
    for (const x of [7, 18, 32]) rivet(sprite, x, y + 4);
  }
  bevel(26, 49, 9, 17, brass);
  ellipse(30, 55, 3, 4, (nx, ny) =>
    nx * nx + ny * ny < .35 ? ink : brass[nx + ny < 0 ? 5 : 2]);
  rect(29, 61, 2, 3, ink);
  return sprite;
}

function board(written) {
  const sprite = raster(82, 56);
  const { rect, bevel, wood, area, line, ellipse } = sprite;
  rect(2, 3, 80, 52, '#100d149c');
  bevel(0, 0, 81, 53, oak);
  wood(1, 2, 78, 4, false, 4);
  wood(2, 6, 4, 42, true, 3);
  wood(75, 6, 4, 42, true, 2);
  rect(6, 6, 69, 43, ink);
  area(7, 7, 67, 41, (x, y) => slate[1 + Number(x < 37) + Number(noise(x >> 2, y) > .84)]);
  wood(1, 49, 79, 5, false, 3);
  rect(5, 54, 72, 1, oak[1]);
  rect(56, 49, 12, 2, '#c7ae8a');
  rect(67, 50, 1, 1, '#786957');
  for (const [x, y] of [[4, 4], [76, 4], [4, 50], [76, 50]]) rivet(sprite, x, y);
  if (written) {
    const chalk = '#d7c6a2';
    const faint = '#8f9b80';
    const yellowChalk = '#e8b870';
    // Cross-section of a pipe with a leaky collar, beside a tin of beeswax.
    for (const y of [26, 37]) line(14, y, 44, y, chalk);
    ellipse(14, 31, 4, 6, (nx, ny) => nx * nx + ny * ny > .59 ? faint : undefined);
    rect(26, 24, 8, 16, chalk);
    rect(27, 25, 6, 14, slate[2]);
    line(30, 25, 29, 30, faint);
    line(29, 30, 31, 33, faint);
    line(31, 33, 30, 38, faint);
    line(30, 23, 28, 19, chalk);
    line(28, 19, 30, 15, chalk);
    line(31, 22, 36, 16, chalk);
    line(26, 22, 23, 18, faint);
    line(44, 26, 44, 37, faint);
    line(50, 32, 50, 40, chalk);
    line(69, 32, 69, 40, chalk);
    ellipse(59, 40, 10, 4, (nx, ny) => ny >= 0 && nx * nx + ny * ny > .56 ? chalk : undefined);
    ellipse(59, 32, 10, 4, (nx, ny) => nx * nx + ny * ny > .52 ? chalk : yellowChalk);
    line(55, 31, 62, 31, '#fbdfa0');
    ellipse(61, 19, 6, 3, (nx, ny) => Math.abs(nx) < .24 ? faint : yellowChalk);
    line(61, 17, 58, 12, chalk);
    line(62, 17, 66, 13, chalk);
    line(54, 18, 56, 19, faint);
  }
  return sprite;
}

function chair() {
  const sprite = raster(40, 50);
  const { ellipse, rect, line, wood, bevel } = sprite;
  ellipse(20, 45, 18, 4, () => '#0c0a146e');
  line(8, 25, 6, 41, oak[1], 3);
  line(29, 23, 33, 40, oak[1], 3);
  line(13, 3, 10, 29, ink, 4);
  line(29, 3, 27, 29, ink, 4);
  line(13, 4, 11, 28, oak[4], 2);
  line(30, 4, 28, 28, oak[3], 2);
  bevel(9, 2, 27, 16, oak);
  wood(11, 4, 22, 3, false, 4);
  rect(13, 8, 18, 6, '#293a38');
  rect(14, 8, 16, 1, '#546052');
  ellipse(22, 10, 3, 2, () => brass[4]);
  for (let y = 22; y < 31; y++) {
    const edge = Math.floor((30 - y) / 2);
    rect(3 + edge, y, 34 - edge * 2, 1, oak[y < 24 ? 6 : 4]);
  }
  wood(4, 28, 32, 8, false, 4);
  rect(5, 35, 29, 2, oak[1]);
  line(6, 36, 5, 46, ink, 4);
  line(29, 36, 32, 46, ink, 4);
  line(7, 36, 6, 45, oak[4], 2);
  line(30, 36, 33, 45, oak[3], 2);
  line(8, 41, 32, 42, oak[2], 2);
  for (const x of [8, 31]) rivet(sprite, x, 32);
  return sprite;
}

function switchPanel(on) {
  const sprite = raster(40, 40);
  const { rect, bevel, ellipse, line } = sprite;
  bevel(1, 3, 38, 35, oak);
  bevel(4, 5, 32, 31, brass);
  bevel(8, 9, 24, 23, iron);
  rect(16, 9, 7, 19, ink);
  const y = on ? 13 : 26;
  line(18, 21, 21, y, brass[0], 4);
  line(18, 21, 21, y, brass[4], 2);
  ellipse(22, y, 4, 3, (nx, ny) => brass[nx + ny < -.4 ? 5 : nx + ny < .5 ? 3 : 1]);
  const lamp = on ? ['#173d2b', '#528a56', '#bbdf84', '#e6f4a8'] : ['#382024', '#7b3627', '#ae5440', '#d6915e'];
  ellipse(11, 20, 3, 4, (nx, ny) => lamp[nx + ny < -.6 ? 3 : nx + ny < 0 ? 2 : nx + ny < .6 ? 1 : 0]);
  for (const [x, y] of [[6, 7], [33, 7], [6, 33], [33, 33]]) rivet(sprite, x, y);
  return sprite;
}

function liftButton(up) {
  const sprite = raster(27, 28);
  const { bevel, ellipse, line } = sprite;
  bevel(0, 1, 27, 26, oak);
  bevel(2, 3, 23, 22, brass);
  ellipse(13, 14, 9, 9, (x, y) => brass[x + y < -.4 ? 4 : 0]);
  const enamel = up ? ['#24413e', '#34605a', '#4b8270'] : ['#57312b', '#7d4230', '#b56843'];
  ellipse(13, 14, 7, 7, (x, y) => enamel[x + y < -.45 ? 2 : x + y < .55 ? 1 : 0]);
  const tip = up ? 9 : 18;
  const shoulder = up ? 13 : 14;
  line(12, 10, 12, 17, brass[6], 2);
  line(9, shoulder, 13, tip, brass[6]);
  line(13, tip, 17, shoulder, brass[5]);
  for (const [x, y] of [[4, 5], [22, 5], [4, 22], [22, 22]]) rivet(sprite, x, y);
  return sprite;
}

function gate(open) {
  const sprite = raster(100, 100);
  const { bevel, rect, line, wood } = sprite;
  for (const x of [2, 86]) {
    bevel(x, 9, 12, 85, oak);
    wood(x + 2, 11, 8, 79, true, x === 2 ? 3 : 2);
    for (const y of [14, 32, 83]) {
      bevel(x - 1, y, 14, 7, iron);
      rivet(sprite, x + 5, y + 3);
    }
  }
  bevel(1, 2, 98, 12, oak);
  wood(3, 4, 94, 6, false, 4);
  bevel(7, 10, 86, 6, iron);
  bevel(1, 91, 98, 9, iron);
  rect(12, 92, 75, 1, brass[2]);
  const beam = open ? 23 : 79;
  for (let x = 18; x < 86; x += 8) {
    bevel(x, 15, 4, beam - 7, iron);
    line(x, beam + 5, x + 2, beam + 11, iron[2]);
    line(x + 2, beam + 11, x + 4, beam + 5, iron[0]);
  }
  bevel(12, beam - 2, 76, 7, iron);
  rect(15, beam, 70, 1, brass[3]);
  for (const x of [18, 34, 50, 66, 82]) rivet(sprite, x, beam + 1);
  if (!open) {
    for (const x of [30, 50, 70]) {
      line(x, 33, x - 5, 45, iron[4]);
      line(x - 5, 45, x, 57, iron[3]);
      line(x, 57, x + 5, 45, iron[2]);
      line(x + 5, 45, x, 33, iron[3]);
      rivet(sprite, x, 45);
    }
    bevel(42, 59, 17, 26, brass);
    bevel(46, 63, 9, 12, iron);
    rect(49, 68, 3, 5, ink);
  }
  return sprite;
}

function liftBase() {
  const sprite = raster(112, 92);
  const { ellipse, rect, bevel, wood, line } = sprite;
  ellipse(56, 87, 54, 4, () => '#100d15af');
  bevel(6, 81, 101, 9, oak);
  wood(8, 82, 96, 4, false, 3);
  for (const x of [14, 87]) {
    bevel(x, 10, 11, 74, oak);
    wood(x + 2, 12, 7, 64, true, x === 14 ? 4 : 3);
    bevel(x + 1, 12, 4, 66, iron);
    for (let y = 16; y < 80; y += 6) rect(x + 3, y, 3, 1, brass[3]);
    bevel(x - 3, 75, 18, 9, brass);
    rivet(sprite, x + 5, 79);
  }
  bevel(25, 73, 62, 9, oak);
  bevel(39, 57, 14, 24, brass);
  for (let y = 59; y < 77; y += 3) line(41, y + 2, 50, y, brass[4]);
  gear(sprite, 62, 69, 14, 12);
  gear(sprite, 81, 76, 8, 8, iron);
  line(62, 68, 70, 58, brass[0], 4);
  line(62, 68, 70, 58, brass[4], 2);
  line(70, 57, 76, 57, oak[0], 4);
  line(70, 57, 76, 57, oak[5], 2);
  return sprite;
}

function liftPlate() {
  const sprite = raster(112, 24);
  const { rect, bevel, wood } = sprite;
  for (let y = 1; y < 15; y++) {
    const edge = Math.ceil((15 - y) * .55);
    rect(edge, y, 112 - edge * 2, 1, oak[0]);
    wood(edge + 1, y, 110 - edge * 2, 3, false, 5);
    if (y % 4 === 1) rect(edge + 3, y, 106 - edge * 2, 1, oak[3]);
  }
  bevel(0, 15, 112, 8, oak);
  wood(3, 16, 106, 5, false, 3);
  bevel(1, 15, 11, 8, brass);
  bevel(100, 15, 11, 8, brass);
  for (const x of [6, 27, 55, 83, 105]) rivet(sprite, x, 18);
  return sprite;
}

for (const [name, sprite] of Object.entries({
  'lift-base': liftBase(),
  'lift-plate': liftPlate(),
  'lift-up': liftButton(true),
  'lift-down': liftButton(false),
  'board-empty': board(false),
  'board-written': board(true),
  chair: chair(),
  'switch-on': switchPanel(true),
  'switch-off': switchPanel(false),
  'door-closed': door(),
  'gate-open': gate(true),
  'gate-closed': gate(false)
})) {
  const filename = new URL(`../worlds/reference/assets/images/v2-workshop-${name}.png`, import.meta.url);
  writeFileSync(filename, sprite.png());
}
