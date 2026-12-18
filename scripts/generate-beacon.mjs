import { writeFileSync } from 'node:fs';
import { createPng } from './png.js';

// Room pixels in the 640 × 360 harbour backdrop.
const origin = { x: 451, y: 117 };
const towerOrigin = { x: 445, y: 95 };
const lantern = { x: 468, y: 135 };
const clear = [0, 0, 0, 0];
const output = new URL('../worlds/reference/assets/images/', import.meta.url);

const windowColors = {
  '.': null,
  a: [182, 91, 43, 220],
  b: [242, 166, 68, 244],
  c: [255, 213, 106, 255],
  d: [255, 245, 191, 255],
};
const windowPixels = [
  '.aba.',
  'abcba',
  'bcddb',
  'bcddb',
  'abcca',
  '.aba.',
];

// Broken horizontal marks follow the wave crests and lose intensity near the pier.
const reflection = [
  { y: 176, x: 580, runs: [[12, 72], [3, 0], [17, 103], [6, 0], [13, 61]] },
  { y: 178, x: 568, runs: [[8, 41], [7, 0], [19, 84], [4, 0], [23, 124], [7, 0], [9, 75]] },
  { y: 181, x: 575, runs: [[10, 52], [5, 0], [19, 101], [4, 0], [24, 108]] },
  { y: 183, x: 586, runs: [[10, 89], [4, 0], [20, 113], [6, 0], [11, 48]] },
  { y: 186, x: 582, runs: [[17, 59], [5, 0], [10, 106], [8, 0], [11, 67]] },
  { y: 190, x: 589, runs: [[11, 73], [6, 0], [22, 111], [6, 0], [6, 48]] },
  { y: 193, x: 590, runs: [[14, 57], [4, 0], [10, 93], [7, 0], [7, 61]] },
  { y: 197, x: 599, runs: [[9, 65], [8, 0], [15, 103]] },
  { y: 201, x: 595, runs: [[8, 48], [5, 0], [15, 81], [6, 0], [10, 49]] },
  { y: 206, x: 608, runs: [[11, 63], [5, 0], [6, 47]] },
  { y: 211, x: 603, runs: [[5, 38], [6, 0], [10, 50]] },
  { y: 217, x: 611, runs: [[11, 42]] },
];

function reflectedLight(x, y) {
  const row = reflection.find(row => row.y === y);
  if (!row || x < row.x) return clear;
  let end = row.x;
  for (const [length, opacity] of row.runs) {
    end += length;
    if (x < end) return opacity ? [255, 191, 106, opacity] : clear;
  }
  return clear;
}

function beamLight(x, y) {
  const distance = x - lantern.x;
  if (distance < 1) return clear;
  const center = lantern.y + Math.floor(distance * 0.145);
  const span = 2 + Math.floor(distance * 0.175);
  const cross = (y - center) / span;
  if (Math.abs(cross) > 1) return clear;

  const envelope = (1 - Math.abs(cross)) ** 0.75;
  const base = (205 - distance * 0.27) * envelope;
  // Two narrow bands make the spread readable without flattening the night sky.
  const shaft = Math.abs(cross - 0.27) < 0.10 ? 13 : 0;
  const glint = Math.abs(cross + 0.39) < 0.075 ? 8 : 0;
  const opacity = Math.round((base + shaft + glint) / 8) * 8;
  if (opacity === 0) return clear;
  return Math.abs(cross) < 0.44 ? [255, 216, 119, opacity] : [247, 164, 64, opacity];
}

function haloLight(x, y) {
  const distance = Math.hypot((x - lantern.x) / 13, (y - lantern.y) / 10);
  if (distance >= 1) return clear;
  const opacity = 12 * Math.round(12 * (1 - distance) ** 2);
  return [255, 178, 76, opacity];
}

function litPixel(localX, localY) {
  const x = localX + origin.x;
  const y = localY + origin.y;
  const glass = windowPixels[y - lantern.y + 2]?.[x - lantern.x + 2];
  if (glass && windowColors[glass]) return windowColors[glass];

  const beam = beamLight(x, y);
  const halo = haloLight(x, y);
  const ripple = reflectedLight(x, y);
  const light = beam[3] >= halo[3] ? beam : halo;
  return ripple[3] > light[3] ? ripple : light;
}

const darkGlass = [
  '..aaaaa..',
  '.abcbaba.',
  '.acdbaba.',
  '.acddaba.',
  '.abcdaba.',
  '.abbabaa.',
  '..aaaaa..',
];
const cobalt = {
  a: [14, 21, 56, 255],
  b: [34, 57, 123, 255],
  c: [74, 108, 182, 255],
  d: [50, 77, 156, 255],
};
const snores = [
  { x: 473, y: 122, glyph: ['###', '.#.', '###'] },
  { x: 478, y: 114, glyph: ['####', '..#.', '.#..', '####'] },
  { x: 484, y: 102, glyph: ['######', '....#.', '...#..', '..#...', '.#....', '######'] },
];

function towerPixel(localX, localY, sleeping) {
  const x = towerOrigin.x + localX;
  const y = towerOrigin.y + localY;
  const glass = darkGlass[y - 132]?.[x - 464];
  if (glass && cobalt[glass]) return cobalt[glass];
  if (sleeping) {
    for (const { x: left, y: top, glyph } of snores) {
      if (glyph[y - top]?.[x - left] === '#') return [166, 197, 230, 255];
      if (glyph[y - top - 1]?.[x - left - 1] === '#') return [26, 45, 99, 255];
    }
  }
  return clear;
}

writeFileSync(new URL('beacon-dark.png', output), createPng(46, 64, (x, y) => towerPixel(x, y, false)));
writeFileSync(new URL('beacon-snoring.png', output), createPng(46, 64, (x, y) => towerPixel(x, y, true)));
writeFileSync(new URL('beacon-lit.png', output), createPng(189, 105, litPixel));
