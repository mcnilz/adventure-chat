import { writeFileSync } from 'node:fs';
import { pixelArtRaster } from './pixel-art-raster.mjs';

const output = new URL('../worlds/reference/assets/images/', import.meta.url);
const oak = ['#30232a', '#503542', '#885742', '#ae7750', '#dbad73'];
const metal = ['#4c3239', '#83604e', '#ad824f', '#dfb86e', '#f7d795'];

function anchor({ rect, line }, x, y, scale, color) {
  const bar = (left, top, width, height) =>
    rect(x + left * scale, y + top * scale, width * scale, height * scale, color);
  const arm = (x1, y1, x2, y2) =>
    line(x + x1 * scale, y + y1 * scale, x + x2 * scale, y + y2 * scale, color, scale);
  bar(3, 0, 3, 1);
  bar(2, 1, 1, 2);
  bar(6, 1, 1, 2);
  bar(3, 3, 3, 1);
  bar(4, 4, 1, 6);
  bar(2, 5, 5, 1);
  bar(0, 6, 2, 1);
  bar(7, 6, 2, 1);
  arm(0, 7, 3, 10);
  arm(8, 7, 5, 10);
  bar(3, 10, 3, 1);
}

function quaySign() {
  const art = pixelArtRaster(34, 29);
  const { bevel, ellipse, line, rect } = art;
  line(15, 2, 17, 0, metal[1]);
  line(17, 0, 20, 3, metal[2]);
  bevel(1, 4, 33, 25, oak);
  bevel(0, 3, 33, 24, oak);
  for (const [x, y, length] of [[4, 7, 10], [19, 7, 9], [3, 13, 9], [22, 16, 8], [5, 22, 7], [18, 22, 10]]) {
    rect(x, y, length, 1, oak[3]);
  }
  rect(3, 24, 27, 1, oak[1]);
  ellipse(16, 15, 12, 10, (nx, ny) =>
    nx * nx + ny * ny > .73 ? metal[2] : '#384d58');
  anchor(art, 8, 4, 2, metal[4]);
  for (const x of [3, 29]) {
    rect(x, 13, 2, 2, metal[0]);
    rect(x, 13, 1, 1, metal[3]);
  }
  return art;
}

writeFileSync(new URL('quay-sign.png', output), quaySign().png());
