import { writeFileSync } from 'node:fs';
import { pixelArtRaster } from './pixel-art-raster.mjs';

const width = 80;
const height = 108;
const ink = '#1c1720';
const oak = ['#27181e', '#3e241e', '#603521', '#804823', '#a7652c', '#ce8c45'];
const brass = ['#302029', '#623921', '#92582a', '#b97e3e', '#e4ad55', '#ffdb8d'];
const enamel = ['#142529', '#223b37', '#34534a', '#507261', '#8ba18a', '#c4ce9f'];
const ruby = ['#341b22', '#61262a', '#9c3d31', '#d06549', '#f69463', '#ffd495'];
const glass = ['#172932', '#254249', '#365b5e', '#557b76', '#7d9c8b', '#a4bfab'];

function rivet(sprite, x, y) {
  sprite.ellipse(x, y, 2, 2, (nx, ny) => brass[nx + ny < -.65 ? 5 : nx + ny > .5 ? 1 : 3]);
}

function wood(sprite, x, y, w, h, tone) {
  sprite.fill(x, y, w, h, (dx, dy) => {
    const grain = Math.floor(dx + Math.sin(dy / 7 + x));
    const value = (Math.imul(grain + 3, 73) ^ Math.imul(Math.floor(dy / 12) + y, 41)) & 15;
    return oak[tone + (value > 12 ? 1 : value < 3 ? -1 : 0)];
  });
}

function cabinet(sprite) {
  const { ellipse, bevel, rect, line } = sprite;
  ellipse(41, 101, 37, 6, () => '#18121ba8');
  ellipse(41, 101, 30, 4, () => '#18121bd9');
  for (const x of [9, 55]) {
    bevel(x, 83, 16, 20, oak);
    wood(sprite, x + 2, 89, 11, 12, 3);
    bevel(x - 1, 96, 18, 8, brass);
    rivet(sprite, x + 7, 100);
  }
  bevel(9, 27, 62, 67, oak);
  for (let x = 11; x < 68; x += 8) wood(sprite, x, 29, 6, 62, x < 42 ? 3 : 2);
  for (const x of [9, 64]) {
    bevel(x, 32, 7, 57, brass);
    for (const y of [37, 52, 73, 84]) rivet(sprite, x + 3, y);
  }
  rect(13, 39, 51, 2, oak[0]);
  bevel(6, 87, 67, 9, oak);
  rect(9, 89, 61, 1, oak[5]);
  rect(9, 93, 61, 1, oak[1]);
  for (const x of [14, 33, 54, 65]) rivet(sprite, x, 92);
  line(17, 81, 26, 81, oak[4]);
  line(24, 84, 36, 84, oak[4]);
}

function tube(sprite, state) {
  const { line, rect, ellipse, bevel, fill } = sprite;
  // The collar and glass cylinder are connected to the bent copper supply.
  const bends = [[18, 34, 18, 15], [20, 13, 52, 13], [54, 15, 54, 29]];
  const tubeColors = [brass[0], brass[1], brass[2], brass[4], brass[3]];
  for (let inset = 0; inset < tubeColors.length; inset++) {
    for (const [x0, y0, x1, y1] of bends) line(x0 + inset, y0 + inset, x1 + inset, y1 + inset, tubeColors[inset], 10 - 2 * inset);
  }
  for (const [x, y, w, h] of [[16, 27, 14, 6], [34, 11, 6, 14], [52, 24, 14, 7]]) bevel(x, y, w, h, brass);
  rect(49, 28, 21, 33, ink);
  fill(51, 31, 17, 27, (x, y) => glass[[0, 2, 4, 3, 2, 2, 1, 1, 2, 2, 2, 1, 1, 0, 2, 1, 0][x] + Number(y < 6)]);
  const pistonY = state.sent ? 34 : state.rejected ? 48 : 41;
  rect(57, 32, 3, pistonY - 30, brass[2]);
  rect(57, 32, 1, pistonY - 30, brass[4]);
  bevel(53, pistonY, 12, 6, brass);
  if (!state.sent) {
    const capsuleY = state.rejected ? 38 : 32;
    const shell = state.rejected ? ruby : glass;
    bevel(56, capsuleY, 8, 11, shell);
    rect(58, capsuleY + 3, 4, 5, state.rejected ? ruby[3] : '#baab81');
    rect(59, capsuleY + 4, 2, 1, state.rejected ? ruby[0] : '#6e5c46');
    rect(59, capsuleY + 6, 2, 1, state.rejected ? ruby[0] : '#6e5c46');
  }
  rect(54, 34, 1, 13, glass[4]);
  rect(65, 36, 1, 16, glass[3]);
  bevel(48, 27, 23, 6, brass);
  bevel(48, 56, 23, 6, brass);
  for (const x of [51, 67]) rivet(sprite, x, 59);
  const lamp = state.rejected ? ruby : state.sent ? ['#274137', '#3f674e', '#699658', '#b3d683', '#e0ed9c', '#fff3b1'] : brass;
  ellipse(59, 71, 7, 7, (x, y) => brass[x + y < -.5 ? 4 : x + y > .5 ? 1 : 3]);
  ellipse(59, 71, 5, 5, (x, y) => lamp[x + y < -.75 ? 5 : x + y < .1 ? 3 : x + y < .7 ? 2 : 0]);
  if (state.sent) {
    line(56, 71, 58, 73, lamp[5]);
    line(58, 73, 62, 68, lamp[5]);
  } else if (state.rejected) {
    line(57, 69, 61, 73, lamp[5]);
    line(57, 73, 61, 69, lamp[5]);
  } else {
    rect(58, 69, 2, 4, brass[0]);
  }
}

const lettering = {
  P: ['110', '101', '110', '100', '100'],
  O: ['010', '101', '101', '101', '010'],
  S: ['011', '100', '010', '001', '110'],
  T: ['111', '010', '010', '010', '010']
};

function sign(sprite) {
  const { bevel, ellipse, line, rect, dot } = sprite;
  bevel(7, 19, 40, 17, oak);
  bevel(9, 20, 36, 14, brass);
  rect(11, 23, 32, 9, enamel[0]);
  for (const [i, glyph] of [...'POST'].entries()) {
    for (const [row, bits] of lettering[glyph].entries()) {
      for (let column = 0; column < bits.length; column++) {
        if (bits[column] === '1') dot(20 + i * 4 + column, 25 + row, brass[5]);
      }
    }
  }
  rivet(sprite, 13, 27);
  rivet(sprite, 41, 27);
  // Herring-shaped finial on the plate.
  ellipse(29, 18, 10, 4, (x, y) => brass[x + y < -.5 ? 5 : x + y < .6 ? 3 : 1]);
  line(22, 18, 16, 14, brass[4]);
  line(22, 18, 16, 20, brass[2]);
  line(19, 17, 19, 19, brass[3]);
  line(24, 18, 30, 18, brass[5]);
  dot(34, 17, ink);
}

function dial(sprite, index) {
  const { ellipse, line, rect } = sprite;
  ellipse(28, 48, 11, 10, (x, y) => brass[x + y < -.55 ? 4 : x + y > .65 ? 1 : 3]);
  ellipse(28, 48, 8, 8, (x, y) => brass[x + y < -.7 ? 5 : x + y > .45 ? 2 : 4]);
  for (const [x, y] of [[21, 48], [24, 43], [31, 43], [35, 48], [30, 53], [24, 53]]) {
    rect(x - 1, y - 1, 3, 3, brass[1]);
    rect(x - 1, y - 1, 2, 2, brass[0]);
  }
  const [x, y] = [[29, 38], [21, 41], [30, 39], [36, 43]][index];
  line(27, 47, x, y, brass[0], 2);
  line(27, 47, x, y, brass[5]);
  rivet(sprite, 28, 48);
}

function pictogram(sprite, destination, x, y, light, shade) {
  const { rect, ellipse, line } = sprite;
  if (destination === 'mug') {
    ellipse(x + 7, y, 5, 5, (dx, dy) => dx * dx + dy * dy > .47 ? light : undefined);
    rect(x - 8, y - 8, 14, 16, shade);
    rect(x - 8, y - 6, 3, 13, light);
    rect(x + 3, y - 5, 2, 10, light);
    for (const [px, py, w] of [[-9, -9, 16], [-7, -11, 5], [-2, -10, 7], [-8, 7, 14]]) rect(x + px, y + py, w, 2, light);
  } else if (destination === 'anchor') {
    ellipse(x, y - 8, 4, 4, (dx, dy) => dx * dx + dy * dy > .3 ? light : undefined);
    rect(x - 1, y - 5, 3, 14, light);
    rect(x - 6, y - 4, 13, 2, shade);
    line(x - 9, y + 3, x - 5, y + 8, light, 2);
    line(x + 9, y + 3, x + 5, y + 8, light, 2);
    rect(x - 4, y + 8, 9, 2, light);
    line(x - 9, y + 2, x - 11, y + 5, shade);
    line(x + 9, y + 2, x + 11, y + 5, shade);
  } else {
    ellipse(x, y, 10, 10, (dx, dy) =>
      (dx - .53) ** 2 + (dy + .43) ** 2 > .84 ? (dx + dy > .15 ? shade : light) : undefined);
    line(x + 6, y - 5, x + 12, y - 5, shade);
    line(x + 9, y - 8, x + 9, y - 2, shade);
    rect(x + 9, y - 5, 1, 1, light);
  }
}

function hatch(sprite, state) {
  const { rect, bevel, line } = sprite;
  bevel(18, 59, 32, 26, brass);
  if (!state.destination) {
    wood(sprite, 20, 61, 28, 21, 3);
    rect(20, 64, 28, 2, brass[2]);
    rect(20, 78, 28, 2, brass[2]);
    bevel(28, 65, 16, 12, brass);
    bevel(32, 68, 8, 5, oak);
    for (const y of [64, 79]) {
      rivet(sprite, 22, y);
      rivet(sprite, 45, y);
    }
    return;
  }
  rect(20, 61, 28, 22, state.rejected ? ruby[0] : enamel[0]);
  pictogram(sprite, state.destination, 33, 72, state.rejected ? ruby[4] : brass[5], state.rejected ? ruby[3] : brass[3]);
  if (state.rejected) {
    // The returned capsule brings back foam from the bar or a boot from the harbour.
    bevel(51, 78, 19, 9, ruby);
    if (state.destination === 'mug') {
      rect(53, 78, 11, 2, brass[5]);
      rect(55, 80, 2, 3, brass[5]);
      rect(63, 76, 2, 3, brass[4]);
    } else {
      rect(59, 75, 4, 7, oak[1]);
      rect(55, 80, 8, 3, oak[0]);
      line(56, 80, 60, 80, oak[4]);
      rect(59, 75, 5, 2, oak[4]);
    }
  }
}

const states = {
  closed: { dial: 0 },
  mug: { dial: 1, destination: 'mug' },
  anchor: { dial: 2, destination: 'anchor' },
  moon: { dial: 3, destination: 'moon' },
  bar: { dial: 1, destination: 'mug', rejected: true },
  harbour: { dial: 2, destination: 'anchor', rejected: true },
  sent: { dial: 3, destination: 'moon', sent: true }
};

for (const [name, state] of Object.entries(states)) {
  const sprite = pixelArtRaster(width, height);
  cabinet(sprite);
  tube(sprite, state);
  sign(sprite);
  dial(sprite, state.dial);
  hatch(sprite, state);
  writeFileSync(new URL(`../worlds/reference/assets/images/pneumatic-post-${name}.png`, import.meta.url), sprite.png());
}
