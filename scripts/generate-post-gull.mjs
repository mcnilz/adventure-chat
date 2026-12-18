import { writeFileSync } from 'node:fs';
import { createPng } from './png.js';

const width = 104;
const height = 108;
const night = 0x221f29;
const output = new URL('../worlds/reference/assets/images/', import.meta.url);

function pixelArt() {
  const pixels = new Uint8Array(width * height * 4);
  const rect = (x, y, w, h, color, alpha = 255) => {
    for (let row = y; row < y + h; row++) {
      for (let col = x; col < x + w; col++) {
        if (col < 0 || col >= width || row < 0 || row >= height) continue;
        pixels.set([color >>> 16, (color >>> 8) & 255, color & 255, alpha], (row * width + col) * 4);
      }
    }
  };
  const shape = (color, points) => {
    const top = Math.min(...points.map(([, y]) => y));
    const bottom = Math.max(...points.map(([, y]) => y));
    for (let y = top; y < bottom; y++) {
      const edges = [];
      let [x1, y1] = points.at(-1);
      for (const [x2, y2] of points) {
        const scan = y + 0.5;
        if ((y1 > scan) !== (y2 > scan)) edges.push(x1 + (x2 - x1) * (scan - y1) / (y2 - y1));
        [x1, y1] = [x2, y2];
      }
      edges.sort((a, b) => a - b);
      for (let i = 0; i < edges.length; i += 2) {
        const left = Math.ceil(edges[i] - 0.5);
        rect(left, y, Math.ceil(edges[i + 1] - 0.5) - left, 1, color);
      }
    }
  };
  const ellipse = (x, y, rx, ry, color, alpha) => {
    for (let dy = -ry; dy <= ry; dy++) {
      const half = Math.floor(rx * Math.sqrt(1 - (dy / ry) ** 2));
      rect(x - half, y + dy, 2 * half + 1, 1, color, alpha);
    }
  };
  const png = () => createPng(width, height, (x, y) => {
    const offset = (y * width + x) * 4;
    return pixels.subarray(offset, offset + 4);
  });
  return { rect, shape, ellipse, png };
}

function mailbox({ rect, shape, ellipse }, { pose }) {
  ellipse(67, 103, 37, 4, night, 75);
  ellipse(66, 103, 29, 3, night, 130);
  shape(night, [[42, 91], [59, 91], [58, 103], [54, 105], [45, 105], [42, 102]]);
  shape(night, [[78, 89], [92, 85], [90, 100], [86, 103], [79, 103]]);
  rect(44, 94, 10, 9, 0x644832);
  rect(45, 95, 4, 6, 0x9b6946);
  rect(80, 95, 6, 6, 0x503d34);

  shape(night, [[34, 62], [44, 53], [91, 53], [100, 58], [100, 87], [88, 98], [37, 98], [34, 94]]);
  shape(0x543b32, [[86, 64], [98, 58], [98, 86], [87, 96]]);
  shape(0x795335, [[88, 66], [97, 60], [97, 70], [88, 77]]);
  shape(0x92633e, [[88, 79], [97, 72], [97, 78], [88, 86]]);
  shape(0x393e3f, [[89, 87], [97, 80], [97, 86], [89, 93]]);
  shape(0x8e6e45, [[94, 63], [97, 61], [97, 85], [94, 88]]);
  rect(95, 66, 1, 2, 0xb59863);
  rect(95, 83, 1, 2, 0xa58455);

  rect(36, 64, 50, 32, 0x42322c);
  rect(38, 67, 47, 8, 0x3e6e69);
  rect(38, 76, 47, 9, 0x3a5b56);
  rect(38, 86, 47, 8, 0x325052);
  rect(38, 67, 47, 1, 0x64998b);
  rect(38, 76, 47, 1, 0x557c70);
  rect(38, 86, 47, 1, 0x4d786a);
  // Flecks of paint and exposed wood follow the grain of the planks.
  for (const [x, y, span] of [[43, 69, 7], [74, 69, 6], [69, 72, 10], [41, 79, 11], [72, 81, 8], [46, 88, 6], [55, 92, 9]]) {
    rect(x, y, span, 1, 0x729285);
    rect(x + 2, y + 1, span - 3, 1, 0x3c4740);
  }
  rect(38, 94, 48, 1, 0x9c6e46);
  rect(37, 68, 3, 24, 0xab7848);
  rect(82, 68, 3, 26, 0x8e6b45);
  for (const [x, y] of [[38, 71], [38, 90], [83, 71], [83, 90]]) {
    rect(x, y, 2, 2, 0x513a33);
    rect(x, y, 1, 1, 0xe9b86c);
  }

  // A nautical compass rose enamelled into the copper door plate.
  shape(0x272a29, [[45, 80], [49, 74], [57, 74], [62, 80], [57, 86], [49, 86]]);
  shape(0xcc9b5b, [[47, 80], [50, 75], [57, 75], [61, 80], [57, 85], [50, 85]]);
  shape(0x31534f, [[49, 80], [52, 76], [56, 76], [59, 80], [56, 84], [52, 84]]);
  rect(53, 77, 1, 7, 0xf2d084);
  rect(51, 79, 5, 1, 0xf2d084);

  // The replenishment button glows while the gull thinks about another bite.
  ellipse(73, 80, 5, 5, 0x263936);
  ellipse(73, 80, 4, 4, pose === 'gulp' ? 0xf4b977 : 0x9b7856);
  ellipse(73, 80, 3, 3, pose === 'gulp' ? 0xef5442 : 0x9f433e);
  rect(72, 78, 2, 1, pose === 'gulp' ? 0xffedb5 : 0xd7805e);

  shape(0x513a2d, [[34, 62], [44, 54], [91, 54], [99, 58], [87, 66], [34, 66]]);
  shape(0xb28152, [[36, 62], [44, 55], [91, 55], [97, 58], [86, 63]]);
  shape(0x916442, [[42, 60], [47, 56], [87, 56], [93, 58], [85, 61]]);
  rect(37, 63, 48, 1, 0xe3ad6b);
  rect(44, 58, 11, 1, 0xd5985c);
  rect(75, 59, 9, 1, 0x73503a);
}

function feeder({ rect, shape, ellipse }, { tray, cover, fish }) {
  // The sleeve stays on the mailbox while the carrier moves to the left.
  shape(night, [[30, 55], [40, 55], [47, 60], [47, 72], [33, 75], [29, 70]]);
  shape(0x95643c, [[31, 57], [39, 57], [45, 61], [45, 70], [34, 73], [31, 69]]);
  rect(32, 59, 2, 10, 0xd1a367);
  if (tray === null) {
    rect(31, 63, 4, 4, 0x47372e);
    rect(31, 63, 3, 1, 0xf3cb7b);
    return;
  }

  const put = (x, y, w, h, color) => rect(tray + x, y, w, h, color);
  const draw = (color, points) => shape(color, points.map(([x, y]) => [x + tray, y]));
  rect(tray + 16, 62, 45 - tray - 16, 7, 0x432d24);
  rect(tray + 16, 63, 45 - tray - 16, 2, 0xbb8250);
  draw(night, [[0, 62], [5, 58], [25, 58], [30, 61], [30, 68], [25, 72], [2, 72], [0, 69]]);
  draw(0x926441, [[1, 62], [6, 59], [25, 59], [29, 62], [24, 67], [1, 67]]);
  draw(0x56372a, [[1, 66], [25, 66], [29, 62], [29, 67], [24, 71], [2, 71]]);
  put(2, 66, 21, 1, 0xddac68);
  put(5, 68, 12, 1, 0x996340);
  if (cover) ellipse(tray + 14, 55, 14, 7, 0x68a1a1, 100);
  if (fish) {
    draw(0x213942, [[3, 60], [6, 56], [14, 54], [20, 56], [23, 54], [26, 54], [24, 60], [26, 63], [22, 63], [19, 61], [12, 64], [5, 63]]);
    draw(0x778d8d, [[4, 60], [7, 57], [14, 55], [20, 57], [24, 55], [23, 59], [24, 62], [19, 60], [11, 63], [6, 62]]);
    draw(0xc5c9a9, [[6, 60], [11, 60], [18, 57], [19, 59], [13, 61], [9, 62]]);
    put(6, 59, 2, 2, 0xe3e0b5);
    put(6, 59, 1, 1, 0x27323a);
  }
  if (cover) {
    // Glints leave the silver fish readable through the glass cloche.
    draw(0x313d44, [[1, 58], [3, 51], [9, 47], [19, 47], [25, 50], [29, 56], [29, 64], [26, 64], [26, 56], [23, 52], [18, 49], [10, 49], [5, 52], [3, 59], [3, 63], [1, 63]]);
    draw(0xb4c7a6, [[2, 58], [4, 51], [9, 48], [18, 48], [23, 51], [18, 49], [10, 49], [6, 52], [4, 58]]);
    put(11, 44, 7, 4, 0x805231);
    put(12, 44, 5, 1, 0xf4c475);
    put(9, 50, 5, 1, 0xcbe0bf);
    put(5, 53, 1, 3, 0xdbe7c5);
    put(2, 64, 26, 1, 0xcabb8b);
  } else {
    // The hinges hold the opened cover upright behind the tray.
    draw(0x313d44, [[1, 51], [2, 46], [6, 43], [12, 43], [18, 48], [23, 57], [20, 59], [16, 57], [12, 51], [8, 49], [4, 51]]);
    draw(0x86a9a1, [[2, 50], [3, 46], [6, 44], [12, 44], [17, 48], [21, 56], [19, 57], [13, 50], [8, 47], [5, 48]]);
    put(7, 44, 5, 1, 0xc5cfa5);
    put(7, 41, 5, 3, 0xb38954);
  }
}

function envelope({ rect, shape, ellipse }, open) {
  if (open) {
    shape(night, [[65, 56], [65, 36], [70, 32], [87, 30], [91, 33], [91, 54], [86, 59]]);
    shape(0xdfc895, [[67, 53], [67, 37], [71, 34], [86, 32], [89, 34], [89, 52], [85, 56]]);
    shape(0xffe6af, [[67, 37], [71, 34], [87, 32], [88, 34], [72, 36], [70, 38], [70, 52], [67, 53]]);
    shape(0x9f7550, [[72, 40], [85, 38], [85, 39], [72, 42]]);
    shape(0xa98257, [[72, 45], [85, 43], [85, 44], [72, 46]]);
    rect(73, 48, 8, 1, 0xae8555);
  }
  shape(night, [[62, 60], [68, 52], [92, 52], [95, 56], [91, 62], [64, 63]]);
  shape(0xdac29a, [[64, 60], [69, 53], [91, 53], [94, 56], [90, 61], [66, 62]]);
  shape(0xf4dda7, [[65, 60], [68, 54], [91, 54], [82, 59], [73, 57]]);
  ellipse(82, 57, 3, 2, 0x982e37);
  rect(81, 56, 2, 1, 0xe17e68);
}

function gull({ rect, shape }, { bird, pose }) {
  const [offsetX, offsetY] = bird;
  const draw = (color, points) => shape(color, points.map(([x, y]) => [offsetX + x, offsetY + y]));
  const put = (x, y, w, h, color) => rect(offsetX + x, offsetY + y, w, h, color);
  // Webbed feet brace the bird against the edge of the wooden perch.
  draw(0x974d35, [[16, 38], [20, 39], [19, 44], [13, 46], [8, 46], [11, 42], [15, 42]]);
  draw(0xe4a45f, [[18, 39], [18, 43], [13, 45], [10, 45], [12, 43], [16, 43]]);
  draw(0xa56242, [[27, 38], [31, 38], [29, 43], [25, 45], [21, 45], [24, 42]]);
  put(24, 43, 5, 1, 0xe4a45f);

  draw(night, [[4, 23], [8, 18], [16, 16], [25, 18], [33, 23], [40, 24], [47, 20], [49, 21], [45, 29], [40, 33], [35, 40], [29, 43], [14, 43], [6, 39], [2, 33]]);
  draw(0xbcc6bf, [[4, 26], [9, 20], [16, 18], [25, 20], [33, 25], [41, 25], [47, 22], [44, 28], [39, 32], [33, 39], [28, 41], [15, 41], [7, 37], [4, 32]]);
  draw(0xeee7d1, [[5, 26], [10, 20], [16, 18], [24, 20], [27, 25], [25, 30], [23, 37], [17, 40], [11, 39], [7, 36], [4, 31]]);
  draw(0x7f969d, [[17, 26], [20, 22], [26, 22], [33, 27], [42, 26], [39, 31], [32, 36], [24, 38], [20, 35]]);
  draw(0xa6b7b3, [[18, 26], [21, 23], [27, 23], [35, 28], [40, 27], [34, 31], [26, 32], [22, 31]]);
  draw(0x465668, [[24, 37], [29, 34], [36, 32], [44, 26], [41, 31], [35, 35], [30, 38], [27, 39]]);
  put(30, 36, 3, 1, 0xb8c6bc);
  put(37, 29, 3, 1, 0x404656);

  const neckOffset = pose === 'gulp' ? -4 : pose === 'lunge' ? 3 : 0;
  const head = (color, points) => draw(color, points.map(([x, y]) => [x, y + neckOffset]));
  const headPixel = (x, y, w, h, color) => put(x, y + neckOffset, w, h, color);
  head(night, [[1, 22], [1, 14], [-1, 11], [-1, 7], [2, 2], [6, 1], [10, 2], [14, 5], [16, 10], [15, 17], [19, 23], [12, 28], [3, 26]]);
  head(0xd7d8c6, [[2, 22], [3, 14], [0, 11], [0, 7], [3, 3], [7, 2], [11, 4], [14, 7], [14, 15], [16, 22], [13, 27], [5, 25]]);
  head(0xfff1d2, [[1, 7], [4, 3], [8, 3], [12, 5], [12, 11], [9, 14], [8, 21], [5, 24], [2, 21], [3, 13], [1, 11]]);
  headPixel(2, 6, 4, 4, 0xa97849);
  headPixel(3, 7, 2, 3, 0x232433);
  headPixel(3, 7, 1, 1, 0xfffcde);
  headPixel(7, 12, 3, 1, 0xead8bb);
  if (pose === 'gulp') {
    head(0xefdbc0, [[2, 5], [6, 5], [8, 8], [5, 11], [2, 10]]);
    headPixel(3, 8, 3, 1, 0x584447);
    headPixel(4, 9, 2, 1, 0x584447);
  }
  if (pose === 'snap' || pose === 'gulp') {
    head(0x664139, [[1, 9], [-4, 8], [-12, 11], [-8, 14], [-3, 13], [-10, 18], [-5, 19], [1, 16], [4, 12]]);
    head(0xefb64d, [[0, 9], [-4, 9], [-11, 11], [-8, 13], [-4, 12], [2, 11]]);
    head(0xe28942, [[1, 14], [-4, 15], [-9, 18], [-5, 18], [0, 16]]);
    headPixel(-6, 15, 3, 1, 0xcd624e);
    if (pose === 'snap') {
      headPixel(-17, 9, 3, 1, 0xc7a065);
      headPixel(-17, 17, 3, 1, 0xe7b872);
      headPixel(-14, 16, 1, 1, 0xe7b872);
    }
  } else {
    head(0x684635, [[1, 9], [-5, 9], [-10, 11], [-12, 14], [-8, 16], [-2, 15], [3, 12]]);
    head(0xe2a348, [[0, 10], [-5, 10], [-10, 12], [-11, 14], [-7, 15], [-1, 14], [2, 12]]);
    headPixel(-8, 12, 6, 1, 0xffcc66);
    headPixel(-8, 14, 3, 1, 0xc45c35);
  }
}

const states = {
  waiting: { tray: null, bird: [49, 17] },
  snap: { tray: null, bird: [46, 18], pose: 'snap' },
  parcel: { tray: 18, fish: true, cover: true, bird: [49, 17] },
  gulp: { tray: 18, bird: [49, 17], pose: 'gulp' },
  extended: { tray: 3, fish: true, cover: true, bird: [49, 17] },
  free: { tray: 3, fish: true, bird: [19, 20], pose: 'lunge' },
  letter: { tray: 3, fish: true, bird: [19, 20], pose: 'lunge', open: true },
};

for (const [state, design] of Object.entries(states)) {
  const art = pixelArt();
  mailbox(art, design);
  feeder(art, design);
  envelope(art, design.open);
  gull(art, design);
  writeFileSync(new URL(`post-gull-${state}.png`, output), art.png());
}
