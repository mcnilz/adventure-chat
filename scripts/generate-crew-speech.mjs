import { writeFileSync } from 'node:fs';
import { createPng } from './png.js';

// Mouth centres for the four profile and four front-facing frames of each atlas.
const poses = {
  knut: [[81, 40], [83, 40], [81, 40], [81, 40], [68, 40], [67, 40], [68, 40], [67, 40]],
  tilda: [[71, 29], [71, 29], [71, 29], [69, 29], [65, 32], [65, 32], [65, 32], [65, 32]],
  joris: [[82, 34], [82, 34], [82, 34], [82, 34], [63, 32], [63, 32], [63, 32], [63, 32]],
  'tilda-top-down': [[80, 55], [80, 55], [80, 55], [77, 55], [65, 61], [65, 60], [65, 61], [65, 60]],
  'joris-top-down': [[75, 52], [86, 51], [75, 52], [86, 51], [64, 58], [64, 58], [64, 58], [64, 58]],
};

const ink = {
  '.': [0, 0, 0, 0],
  '#': [48, 21, 23, 255],
  o: [255, 215, 164, 255],
  r: [180, 77, 55, 255],
};
const profile = ['.###.', '#oo##', '.###.', '..r..'];
const front = ['.#####.', '#ooooo#', '.#####.', '..rrr..'];

for (const [name, points] of Object.entries(poses)) {
  const image = createPng(512, 384, (x, y) => {
    const row = Math.floor(y / 128);
    if (row === 1) return ink['.'];
    const shape = row === 0 ? profile : front;
    const [cx, cy] = points[(row === 0 ? 0 : 4) + Math.floor(x / 128)];
    const mark = shape[y % 128 - cy + 1]?.[x % 128 - cx + Math.floor(shape[0].length / 2)];
    return ink[mark ?? '.'];
  });
  writeFileSync(new URL(`../worlds/reference/assets/images/${name}-speech.png`, import.meta.url), image);
}
