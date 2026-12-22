import { writeFileSync } from 'node:fs';
import { pixelArtRaster } from './pixel-art-raster.mjs';

const width = 104;
const height = 116;
const ink = '#171923';
const oak = ['#271a26', '#40262c', '#613831', '#864e34', '#af7043', '#db9755'];
const brass = ['#33252d', '#62371e', '#905525', '#bc7833', '#e3aa50', '#f9d984', '#fff0b0'];
const leather = ['#391b26', '#60232e', '#8e342f', '#b84839', '#dc6a50', '#f79466'];
const seal = ['#34242b', '#645047', '#9d6850', '#c69364', '#ebbc83', '#f9d498'];
const axisX = .829;
const axisY = .559;

function grain(x, y) {
  return (Math.imul(x + 5, 147) ^ Math.imul(y + 3, 73)) & 15;
}

function rivet(sprite, x, y) {
  sprite.ellipse(x, y, 2, 2, (nx, ny) => brass[nx + ny < 0 ? 5 : nx + ny < .6 ? 3 : 1]);
}

function base(sprite) {
  const { ellipse, bevel, rect, fill } = sprite;
  ellipse(54, 108, 48, 6, () => '#171524c2');
  bevel(12, 96, 83, 13, oak);
  fill(14, 99, 78, 7, (x, y) => {
    const tone = y > 4 ? 1 : x < 42 ? 3 : 2;
    return oak[tone + Number(grain(Math.floor(x / 8), y) > 10)];
  });
  bevel(11, 94, 85, 6, brass);
  for (const x of [18, 30, 78, 89]) rivet(sprite, x, 101);
  bevel(40, 100, 25, 7, brass);
  rect(46, 103, 13, 1, brass[5]);
  bevel(67, 63, 16, 33, oak);
  bevel(71, 66, 10, 26, brass);
  rivet(sprite, 75, 78);
}

function bellows(sprite, pumped) {
  const { rect, fill, bevel, line, ellipse } = sprite;
  const top = pumped ? 67 : 82;
  const height = 94 - top;
  const folds = pumped ? 5 : 3;
  fill(27, top, 48, height, (x, y) => {
    const fold = y * folds / height % 1;
    const indent = Math.round(fold * 3);
    if (x < indent || x >= 48 - indent) return undefined;
    if (fold > .76 || x === indent) return leather[0];
    if (fold < .22) return leather[x < 33 ? 4 : 3];
    if (x < 7 || x > 36) return leather[2];
    return leather[grain(x >> 2, y) === 0 ? 4 : 3];
  });
  bevel(25, top - 4, 52, 5, oak);
  bevel(25, 91, 52, 6, oak);
  rect(31, top - 3, 36, 1, brass[4]);
  for (const x of [30, 70]) rivet(sprite, x, top - 2);
  bevel(26, top + 2, 10, 8, brass);
  ellipse(30, top + 5, 2, 3, (nx, ny) => nx + ny < 0 ? brass[5] : brass[1]);
  // The brass operating lever is visible at both ends of its travel.
  const endY = pumped ? 52 : 69;
  line(86, 93, 93, endY, ink, 5);
  line(87, 92, 94, endY + 1, brass[2], 3);
  line(87, 92, 94, endY + 1, brass[5]);
  bevel(89, endY - 5, 12, 7, oak);
  rect(92, endY - 3, 7, 1, oak[5]);
  rect(92, endY - 1, 6, 1, oak[4]);
  rivet(sprite, 88, 91);
}

function axial(sprite, cx, cy, shade) {
  sprite.fill(0, 0, width, 92, (x, y) => {
    const px = x - cx;
    const py = y - cy;
    return shade(px * axisX + py * axisY, py * axisX - px * axisY, x, y);
  });
}

function ellipseDistance(along, across, rx, ry) {
  return (along / rx) ** 2 + (across / ry) ** 2;
}

function trumpet(sprite, corked) {
  const cx = 30;
  const cy = 32;
  axial(sprite, cx, cy, (along, across, x, y) => {
    if (along < 0 || along > 62) return undefined;
    const u = along / 62;
    const radius = 5 + 15 * (1 - u) ** 3;
    const cross = across / radius;
    if (Math.abs(cross) > 1) return undefined;
    if (Math.abs(cross) > .91 || along > 61) return brass[0];
    if (along > 53 && along < 57) return brass[cross < -.3 ? 5 : 2];
    const tone = cross < -.69 ? 3 : cross < -.32 ? 5 : cross < .12 ? 4 : cross < .47 ? 3 : cross < .79 ? 2 : 1;
    return brass[Math.min(6, tone + Number(grain(x >> 2, y >> 1) === 0))];
  });
  axial(sprite, cx, cy, (along, across) => {
    const distance = ellipseDistance(along, across, 9.5, 21);
    if (distance > 1) return undefined;
    if (distance > .78) return brass[across < -3 ? 4 : 0];
    if (distance > .57) return brass[across < 5 ? 5 : 3];
    if (distance > .37) return brass[along < -.7 || across > 2 ? 2 : 3];
    return across > 5 ? '#493040' : '#212029';
  });
  if (corked) {
    axial(sprite, cx - 8, cy - 6, (along, across, x, y) => {
      if (along < -4 || along > 11 || Math.abs(across) > 11 - along * .27) return undefined;
      if (along > 9 || Math.abs(across) > 9.6 - along * .27) return seal[1];
      if (across < -6) return seal[4];
      return seal[2 + Number(across < 1) + Number(grain(x, y) > 12)];
    });
    axial(sprite, cx - 12, cy - 9, (along, across, x, y) => {
      const distance = ellipseDistance(along, across, 4.7, 11);
      if (distance > 1) return undefined;
      if (distance > .77) return across < -2 ? seal[4] : seal[1];
      return seal[grain(x, y) < 3 ? 2 : across < 2 ? 4 : 3];
    });
    sprite.line(14, 23, 18, 20, brass[0], 2);
    sprite.line(14, 22, 18, 19, brass[5]);
  }
}

function looseCork(sprite) {
  const { ellipse, line } = sprite;
  ellipse(19, 91, 9, 3, () => '#201821ae');
  line(17, 87, 22, 88, seal[1], 5);
  line(17, 87, 22, 88, seal[4], 2);
  ellipse(16, 89, 3, 4, (x, y) => seal[x + y < -.8 ? 4 : x + y < .1 ? 3 : 2]);
}

function steam(sprite) {
  const { line, dot, ellipse } = sprite;
  line(30, 88, 24, 82, '#a4beb4b6');
  line(24, 82, 25, 75, '#b8d7cbc7');
  for (const [x, y, size] of [[22, 75, 3], [24, 69, 4], [20, 66, 3], [21, 60, 2]]) {
    ellipse(x, y, size, size - 1, (nx, ny) => nx + ny < -.1 ? '#d2e3c9b5' : '#88bbbac0');
  }
  dot(16, 61, '#d7e8d0b5');
}

function sound(sprite) {
  const { line, dot } = sprite;
  for (const [x, y] of [[6, 17], [12, 21], [18, 24]]) {
    line(x + 5, y - 10, x, y - 6, brass[3]);
    line(x, y - 6, x - 1, y - 3, brass[5], 2);
    line(x - 1, y - 3, x, y, brass[6]);
  }
  line(2, 7, 6, 7, brass[5]);
  line(4, 5, 4, 9, brass[5]);
  dot(4, 7, brass[6]);
}

function leakingSeam({ line, dot }) {
  line(78, 56, 71, 66, ink, 2);
  line(79, 57, 75, 62, '#5e4545');
  line(77, 57, 82, 50, '#d6f1e7', 2);
  line(82, 50, 81, 46, '#b9dbd9', 2);
  line(81, 46, 86, 40, '#dbefe3', 2);
  line(80, 57, 87, 52, '#a7cccc');
  line(87, 52, 92, 51, '#d6f1e7');
  line(76, 52, 75, 46, '#abd2d1');
  dot(88, 39, '#eefcf0');
  dot(95, 49, '#cceae5');
}

function waxPatch({ ellipse, line, dot }) {
  ellipse(76, 61, 8, 7, (nx, ny) => {
    const distance = nx * nx + ny * ny;
    if (distance > .83) return '#572d29';
    if (ny > .43) return '#bb7130';
    if (ny < -.39) return '#fff3a7';
    return nx + ny < .22 ? '#ffdb69' : '#f2b741';
  });
  line(72, 59, 76, 57, '#fff3a7');
  line(78, 64, 81, 63, '#a85b29');
  dot(71, 61, '#fff0a0');
}

const states = {
  idle: { corked: true },
  uncorked: {},
  pumped: { corked: true, pumped: true },
  hiss: { corked: true, hiss: true },
  ready: { pumped: true },
  leak: { seam: 'leak' },
  patched: { seam: 'wax' },
  sounded: { seam: 'wax', sounded: true }
};

for (const [name, state] of Object.entries(states)) {
  const sprite = pixelArtRaster(width, height);
  base(sprite);
  bellows(sprite, state.pumped);
  trumpet(sprite, state.corked);
  if (!state.corked && !state.seam) looseCork(sprite);
  if (state.hiss) steam(sprite);
  if (state.seam === 'leak') leakingSeam(sprite);
  if (state.seam === 'wax') waxPatch(sprite);
  if (state.sounded) sound(sprite);

  writeFileSync(new URL(`../worlds/reference/assets/images/foghorn-${name}.png`, import.meta.url), sprite.png());
}
