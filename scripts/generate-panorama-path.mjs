import { writeFileSync } from 'node:fs';
import { pixelArtRaster } from './pixel-art-raster.mjs';

const top = 299;
const height = 61;
const output = new URL('../worlds/reference/assets/images/', import.meta.url);
const coldStone = [
  [42, 38, 45], [61, 54, 62], [83, 73, 82], [105, 93, 104],
  [127, 112, 121], [145, 127, 133], [162, 143, 143]
];
const warmStone = [
  [49, 36, 36], [75, 53, 49], [99, 68, 57], [128, 88, 68],
  [154, 111, 84], [184, 133, 98], [219, 159, 111]
];
const sections = [
  {
    name: 'west', start: 0, width: 400, fade: [328, 400],
    path: [[0, 348], [100, 346], [210, 340], [300, 328], [360, 322], [400, 321]],
    lighting: [[0, .13], [126, .37], [233, .73], [290, .85], [356, .17], [400, .09]]
  },
  {
    name: 'east', start: 942, width: 338, fade: [1006, 942],
    path: [[942, 319], [980, 319], [1070, 328], [1160, 340], [1280, 348]],
    lighting: [[942, .27], [1008, .52], [1075, .47], [1140, .26], [1210, .13], [1280, .11]]
  }
];

function noise(x, y, seed) {
  let value = Math.imul(x + 811, 73856093) ^ Math.imul(y + 17, 19349663) ^ Math.imul(seed, 83492791);
  value = Math.imul(value ^ (value >>> 16), 0x7feb352d);
  return ((value ^ (value >>> 15)) >>> 0) / 4294967296;
}

function between(points, x) {
  const end = points.findIndex(([pointX]) => pointX >= x);
  if (end < 1) return end === 0 ? points[0][1] : points.at(-1)[1];
  const [x0, y0] = points[end - 1];
  const [x1, y1] = points[end];
  return y0 + (y1 - y0) * (x - x0) / (x1 - x0);
}

function rockColor(tone, warmth, variation = 0) {
  const index = Math.max(0, Math.min(coldStone.length - 1, tone));
  const rgb = coldStone[index].map((cold, channel) =>
    Math.round(cold + (warmStone[index][channel] - cold) * warmth + variation));
  return '#' + rgb.map(value => value.toString(16).padStart(2, '0')).join('');
}

function placeStones(start, end) {
  const stones = [];
  const rows = [
    { offset: -9, depth: 4, minimum: 6, span: 26 },
    { offset: -3, depth: 6, minimum: 15, span: 26 },
    { offset: 4, depth: 6, minimum: 13, span: 29 },
    { offset: 10, depth: 4, minimum: 9, span: 19 }
  ];
  for (const [row, band] of rows.entries()) {
    for (let x = start - 17 - row * 11; x < end + 15;) {
      const length = band.minimum + Math.round(noise(x, row, 11) * band.span);
      stones.push({
        x: x + length / 2,
        y: band.offset + (noise(x, row, 18) - .5) * 4,
        halfWidth: length * (.45 + noise(x, row, 21) * .05),
        halfHeight: band.depth * (.73 + noise(x, row, 29) * .44),
        slant: (noise(x, row, 31) - .5) * .34,
        light: 3 + Math.floor(noise(x, row, 41) * 3),
        hue: (noise(x, row, 52) - .5) * .44
      });
      x += length + 2;
    }
  }
  return stones;
}

function stoneInk(stone, x, y, cross, warmth) {
  const dx = (x - stone.x) / stone.halfWidth;
  const dy = (cross - stone.y) / stone.halfHeight - stone.slant * dx;
  const outline = Math.max(Math.abs(dx), Math.abs(dy)) + Math.abs(dx * dy) * .26
    + (noise(x >> 1, y >> 1, 142) - .5) * .27;
  if (outline > 1) return undefined;
  const grain = noise(x, y, 143);
  const lightEdge = outline > .80 && dy < .25 && dx < .70;
  const darkEdge = outline > .86 && (dy > .29 || dx > .71);
  const fracture = noise(x >> 2, (y + Math.floor(x / 4)) >> 1, 146);
  const tone = stone.light + Number(lightEdge || fracture > .92) - Number(darkEdge || fracture < .08)
    + Number(grain > .96) - Number(grain < .07);
  return rockColor(tone, Math.max(0, Math.min(1, warmth + stone.hue)), (grain - .5) * 22);
}

function drawSection(section) {
  const { start, width, fade, path, lighting } = section;
  const art = pixelArtRaster(width, height);
  const stones = placeStones(start, start + width);
  art.fill(0, 0, width, height, (localX, localY) => {
    const x = localX + start;
    const y = localY + top;
    const cross = y - between(path, x);
    const grit = noise(x, y, 131);
    const edge = 13 + (noise(x >> 3, 0, 133) - .5) * 7 + (noise(x >> 1, y >> 1, 135) - .5) * 3;
    const fadeAlong = (x - fade[1]) / (fade[0] - fade[1]);
    const coverage = Math.min(1, fadeAlong, (edge - Math.abs(cross)) / 6);
    if (coverage <= grit * .30) return undefined;

    const warmth = between(lighting, x);
    const scattered = noise(x >> 1, y, 137);
    let color = rockColor(grit > .94 ? 5 : grit > .48 ? 2 : 1, warmth, (scattered - .5) * 24);
    for (const stone of stones) {
      if (Math.abs(stone.x - x) > stone.halfWidth + 2) continue;
      color = stoneInk(stone, x, y, cross, warmth) ?? color;
    }
    const moss = noise(x >> 2, y >> 1, 141);
    if (moss > .90 && scattered > .45 && (grit > .76 || Math.abs(cross) > edge - 5)) {
      color = scattered > .90 ? '#81743d' : '#444631';
    }
    const alpha = Math.round(248 * coverage).toString(16).padStart(2, '0');
    return color + alpha;
  });
  return art;
}

for (const section of sections) {
  writeFileSync(new URL(`panorama-path-${section.name}.png`, output), drawSection(section).png());
}
