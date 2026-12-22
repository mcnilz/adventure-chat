import { writeFileSync } from 'node:fs';
import { createPng } from './png.js';

const size = 80;
const outline = '#241719';
const output = new URL('../worlds/reference/assets/images/', import.meta.url);

function drawChest(state, litLamps, open) {
  const pixels = new Uint8Array(size * size * 4);

  function pixel(x, y, color, alpha = 255) {
    const rgb = Number.parseInt(color.slice(1), 16);
    pixels.set([rgb >> 16, (rgb >> 8) & 255, rgb & 255, alpha], (y * size + x) * 4);
  }

  function rect(x, y, width, height, color) {
    for (let row = y; row < y + height; row++) {
      for (let col = x; col < x + width; col++) pixel(col, row, color);
    }
  }

  function polygon(color, vertices) {
    const top = Math.min(...vertices.map(([, y]) => y));
    const bottom = Math.max(...vertices.map(([, y]) => y));
    for (let y = top; y < bottom; y++) {
      const crossings = [];
      let [startX, startY] = vertices.at(-1);
      for (const [endX, endY] of vertices) {
        const scanY = y + 0.5;
        if ((startY > scanY) !== (endY > scanY)) {
          crossings.push(startX + (endX - startX) * (scanY - startY) / (endY - startY));
        }
        [startX, startY] = [endX, endY];
      }
      crossings.sort((left, right) => left - right);
      for (let index = 0; index < crossings.length; index += 2) {
        const x = Math.ceil(crossings[index] - 0.5);
        rect(x, y, Math.ceil(crossings[index + 1] - 0.5) - x, 1, color);
      }
    }
  }

  function ellipse(x, y, radiusX, radiusY, color, alpha = 255) {
    for (let row = y - radiusY; row <= y + radiusY; row++) {
      for (let col = x - radiusX; col <= x + radiusX; col++) {
        if (((col - x) / radiusX) ** 2 + ((row - y) / radiusY) ** 2 <= 1) {
          pixel(col, row, color, alpha);
        }
      }
    }
  }

  // Jagged, broken strokes follow each plank and taper into its darker edge.
  function grain(left, top, width, height, shadow, sheen) {
    for (let row = 1; row < height; row++) {
      const length = 2 + (row * 11 + top) % 9;
      const x = left + (row * 27 + top * 13) % (width - length);
      rect(x, top + row, length, 1, row % 3 === 0 ? sheen : shadow);
      pixel(x + length + 1, top + row, shadow);
    }
  }

  function rivet(x, y) {
    rect(x, y, 2, 2, '#4d3023');
    pixel(x, y, '#ecc278');
  }

  function chestBase() {
    ellipse(42, 75, 35, 4, '#21161a', 57);
    ellipse(42, 75, 32, 3, '#21161a', 110);
    ellipse(40, 74, 29, 2, '#21161a', 186);

    polygon(outline, [[9, 50], [19, 42], [67, 43], [74, 48], [74, 67], [66, 75], [65, 77], [56, 77], [55, 75], [20, 75], [20, 77], [11, 77], [9, 74]]);
    polygon('#53302a', [[62, 53], [73, 48], [73, 67], [63, 74]]);
    polygon('#754328', [[64, 55], [72, 50], [72, 59], [64, 65]]);
    polygon('#8c5833', [[64, 56], [71, 52], [71, 54], [64, 59]]);
    polygon('#352326', [[64, 65], [73, 59], [73, 61], [64, 67]]);
    polygon('#704a30', [[69, 52], [72, 49], [72, 66], [69, 69]]);
    pixel(70, 54, '#c09759');
    pixel(70, 65, '#b7864d');

    rect(10, 52, 53, 22, '#774327');
    rect(11, 54, 51, 8, '#9b6036');
    rect(11, 54, 51, 1, '#be8049');
    rect(11, 62, 51, 1, '#4e2d25');
    rect(11, 63, 51, 7, '#835031');
    rect(11, 63, 51, 1, '#a2673a');
    grain(12, 54, 50, 8, '#87512f', '#b77644');
    grain(12, 62, 50, 9, '#73402a', '#a96b40');
    rect(11, 70, 52, 1, '#4d2d25');
    rect(11, 71, 52, 1, '#a16b3f');
    rect(11, 72, 52, 2, '#633b2a');

    // Straps wrap around both feet. Their stepped ends are part of the silhouette.
    polygon('#4e2f24', [[10, 51], [20, 51], [20, 71], [19, 76], [12, 76], [10, 73]]);
    polygon('#a46e35', [[11, 52], [18, 52], [18, 71], [17, 74], [12, 74], [11, 72]]);
    rect(11, 54, 1, 17, '#e1a95e');
    rect(13, 69, 4, 1, '#c5904e');
    rivet(14, 55);
    rivet(14, 70);
    polygon('#4c2b21', [[55, 52], [64, 52], [64, 72], [63, 76], [57, 76], [55, 74]]);
    polygon('#926133', [[56, 53], [62, 53], [62, 73], [61, 75], [57, 75], [56, 73]]);
    rect(56, 54, 1, 17, '#cc9652');
    rect(58, 68, 3, 1, '#b17c42');
    rivet(58, 55);
    rivet(58, 70);
  }

  function closedLid() {
    polygon(outline, [[9, 47], [12, 39], [19, 34], [29, 29], [60, 29], [67, 32], [72, 37], [74, 43], [74, 49], [64, 54], [9, 54]]);
    polygon('#633626', [[10, 47], [14, 40], [22, 35], [30, 30], [60, 30], [66, 33], [71, 38], [73, 44], [73, 48], [64, 52], [10, 52]]);
    polygon('#ba7947', [[13, 41], [21, 35], [30, 31], [60, 31], [67, 34], [64, 38], [55, 41]]);
    polygon('#a3643a', [[11, 45], [16, 40], [57, 40], [61, 43], [62, 47], [11, 47]]);
    rect(10, 48, 53, 3, '#8e542f');
    rect(10, 51, 54, 1, '#ca9253');
    rect(22, 36, 36, 1, '#d49659');
    rect(20, 39, 38, 1, '#744026');
    rect(12, 47, 49, 1, '#5d3325');
    grain(21, 32, 35, 7, '#aa683b', '#d09055');
    grain(17, 40, 37, 7, '#905332', '#c2854d');
    polygon('#3d2524', [[62, 41], [68, 35], [71, 38], [73, 44], [73, 48], [63, 52], [63, 45]]);
    polygon('#794a2e', [[64, 42], [68, 37], [71, 42], [72, 47], [64, 50]]);
    polygon('#966237', [[64, 42], [68, 37], [69, 39], [65, 44], [65, 49], [64, 50]]);

    polygon('#5b3627', [[11, 52], [11, 45], [16, 39], [24, 34], [31, 30], [37, 30], [30, 35], [23, 40], [19, 46], [19, 53]]);
    polygon('#b27a3c', [[12, 51], [12, 45], [17, 40], [25, 35], [32, 31], [36, 31], [29, 36], [22, 40], [18, 46], [18, 51]]);
    polygon('#e1ad61', [[12, 50], [12, 45], [17, 40], [25, 35], [31, 31], [33, 31], [26, 36], [18, 41], [13, 46], [13, 50]]);
    polygon('#5b3627', [[55, 53], [55, 46], [52, 41], [48, 38], [55, 34], [60, 31], [67, 34], [63, 39], [61, 41], [64, 47], [64, 53]]);
    polygon('#a7723a', [[56, 51], [56, 46], [53, 41], [50, 38], [60, 32], [65, 34], [61, 39], [60, 41], [63, 47], [63, 51]]);
    polygon('#cc9853', [[56, 51], [56, 46], [53, 41], [50, 38], [60, 32], [62, 33], [52, 38], [55, 41], [57, 46], [57, 51]]);
    rivet(14, 47);
    rivet(59, 47);
  }

  function openLid() {
    polygon(outline, [[15, 44], [17, 22], [20, 16], [25, 13], [64, 10], [70, 13], [73, 19], [73, 44], [68, 48], [21, 50]]);
    polygon('#8b5734', [[17, 44], [18, 23], [21, 17], [26, 14], [64, 11], [69, 14], [72, 19], [72, 43], [67, 46], [22, 48]]);
    polygon('#c58d50', [[18, 43], [19, 23], [22, 17], [26, 15], [65, 12], [68, 14], [26, 17], [22, 21], [20, 44]]);
    polygon('#3b2524', [[21, 41], [22, 24], [26, 19], [63, 16], [68, 19], [68, 41], [64, 44], [23, 45]]);
    polygon('#693c2a', [[23, 41], [24, 25], [28, 21], [64, 18], [67, 21], [67, 39], [62, 43], [24, 44]]);
    polygon('#96613a', [[24, 25], [65, 21], [65, 23], [24, 28]]);
    polygon('#4b2b24', [[23, 33], [67, 29], [67, 31], [23, 35]]);
    polygon('#a57940', [[23, 39], [28, 39], [28, 46], [23, 46]]);
    polygon('#a57940', [[60, 38], [65, 37], [65, 44], [60, 45]]);
    rivet(24, 41);
    rivet(61, 40);
  }

  function duck() {
    // The bill points left, into the warm light. A blue visor marks the white cap.
    polygon('#532e1c', [[22, 34], [28, 32], [29, 29], [29, 26], [31, 21], [36, 18], [44, 18], [49, 21], [51, 27], [49, 33], [47, 36], [47, 40], [53, 39], [59, 35], [61, 35], [62, 43], [58, 49], [52, 53], [37, 54], [29, 50], [26, 45], [27, 40], [29, 38], [23, 38], [21, 36]]);
    polygon('#e2a138', [[28, 40], [32, 36], [30, 32], [30, 26], [32, 22], [37, 20], [44, 20], [48, 23], [49, 28], [47, 33], [44, 36], [46, 41], [52, 41], [59, 37], [60, 42], [57, 48], [51, 51], [37, 52], [30, 49], [28, 45]]);
    polygon('#f9c64d', [[30, 41], [34, 36], [31, 32], [31, 26], [34, 22], [43, 21], [46, 24], [47, 28], [45, 32], [40, 36], [40, 40], [47, 44], [55, 43], [58, 40], [56, 45], [51, 48], [36, 49], [31, 46]]);
    polygon('#ffe485', [[32, 26], [35, 23], [39, 23], [41, 25], [39, 27], [35, 27], [32, 30]]);
    polygon('#b67426', [[35, 44], [38, 40], [42, 41], [46, 44], [51, 44], [49, 47], [42, 49], [38, 47]]);
    polygon('#f2b83d', [[36, 44], [38, 41], [42, 42], [46, 45], [49, 45], [45, 47], [40, 47]]);
    polygon('#e97a32', [[22, 35], [29, 33], [33, 34], [32, 36], [25, 37], [22, 36]]);
    rect(24, 34, 5, 1, '#ffb64b');
    rect(34, 28, 3, 4, '#392423');
    pixel(34, 28, '#fff3b1');

    polygon('#30262c', [[28, 23], [30, 19], [32, 18], [32, 15], [37, 12], [45, 12], [49, 15], [51, 20], [48, 24], [38, 25], [33, 26], [28, 25]]);
    polygon('#ded0b3', [[33, 16], [37, 13], [44, 13], [48, 15], [49, 19], [35, 21], [31, 20]]);
    polygon('#fff0cb', [[33, 17], [37, 14], [42, 14], [45, 15], [43, 17], [34, 19]]);
    polygon('#405360', [[29, 23], [34, 20], [46, 19], [49, 20], [47, 22], [37, 23], [33, 25], [29, 25]]);
    rect(30, 23, 5, 1, '#85908a');
    rect(39, 16, 3, 4, '#967139');
    pixel(40, 17, '#f4c85d');
  }

  function treasure() {
    polygon('#2c1a1b', [[10, 49], [18, 44], [66, 42], [73, 47], [63, 54], [11, 54]]);
    for (const [x, y] of [[17, 48], [21, 46], [23, 50], [27, 48], [32, 52], [48, 51], [53, 49], [59, 49], [61, 47], [65, 46], [57, 51], [60, 51]]) {
      ellipse(x, y, 3, 1, '#946027');
      rect(x - 1, y - 1, 3, 1, '#eeaf4a');
      pixel(x - 1, y - 1, '#ffe29a');
    }
    duck();
    rect(26, 51, 3, 1, '#d8983f');
    rect(28, 52, 6, 1, '#c68633');
    rect(41, 52, 5, 1, '#e5a545');
    rect(51, 51, 3, 1, '#ffe6a0');
    polygon('#613828', [[10, 52], [63, 52], [73, 47], [73, 49], [63, 55], [10, 55]]);
    rect(11, 53, 52, 1, '#d39a55');
  }

  function waxTin() {
    ellipse(60, 50, 11, 3, '#4d3025');
    rect(50, 39, 20, 10, '#302932');
    rect(51, 40, 18, 8, '#acb1a3');
    ellipse(60, 48, 9, 3, '#7b8282');
    rect(54, 43, 12, 5, '#d8a44e');
    rect(57, 46, 6, 1, '#74492f');
    ellipse(60, 39, 11, 5, '#332831');
    ellipse(60, 39, 10, 4, '#e9e9cc');
    ellipse(60, 39, 8, 3, '#d39538');
    ellipse(60, 38, 6, 2, '#ffd46d');
    rect(57, 37, 5, 1, '#fff0a4');
  }

  function keyhole() {
    polygon('#472a24', [[31, 49], [47, 49], [50, 52], [50, 62], [47, 66], [34, 66], [30, 62], [30, 52]]);
    polygon('#cc9347', [[32, 50], [46, 50], [49, 53], [49, 61], [46, 65], [34, 65], [31, 61], [31, 53]]);
    rect(33, 51, 14, 1, '#f2ce7e');
    rect(32, 53, 1, 8, '#edbc6c');
    rect(35, 63, 11, 1, '#9a582b');
    ellipse(40, 55, 3, 3, '#3c2326');
    polygon('#3c2326', [[39, 56], [41, 56], [43, 62], [37, 62]]);
    pixel(35, 54, '#ffe29a');
    pixel(45, 54, '#ffe29a');
  }

  function lockAndLamps() {
    polygon('#4d3026', [[33, 48], [46, 48], [48, 51], [48, 60], [45, 63], [35, 63], [32, 60], [32, 51]]);
    polygon('#c08a43', [[34, 49], [45, 49], [47, 52], [47, 59], [44, 62], [36, 62], [33, 59], [33, 52]]);
    polygon('#edbc6c', [[34, 50], [45, 50], [46, 52], [35, 52], [35, 59], [34, 58]]);
    rect(36, 60, 8, 1, '#985e2d');
    rect(37, 53, 6, 5, '#70492b');
    rect(38, 54, 4, 4, '#352420');
    rect(39, 54, 2, 2, '#5b3b25');
    pixel(40, 59, '#f5cb78');
    if (state === 'miss') {
      rect(35, 51, 10, 10, '#511d26');
      for (let i = 0; i < 7; i++) {
        rect(36 + i, 52 + i, 2, 2, '#ff6650');
        rect(42 - i, 52 + i, 2, 2, '#ff6650');
      }
    }

    // A brass bezel keeps the dark lamps legible before the puzzle is started.
    const lampCenters = [28, 40, 52];
    for (const [index, x] of lampCenters.entries()) {
      const lit = index < litLamps;
      ellipse(x, 66, 5, 4, '#502f24');
      ellipse(x, 66, 4, 3, lit ? '#9aaf72' : '#ab7a43');
      ellipse(x, 66, 3, 2, lit ? '#20968f' : '#342e2b');
      rect(x - 1, 65, 3, 2, lit ? '#7eebd4' : '#565754');
      pixel(x - 1, 65, lit ? '#dbffe6' : '#738177');
    }
  }

  if (open) openLid();
  chestBase();
  if (open) treasure();
  else closedLid();
  if (state === 'locked' || open) keyhole();
  else lockAndLamps();
  if (state === 'wax') waxTin();

  return createPng(size, size, (x, y) => {
    const offset = (y * size + x) * 4;
    return pixels.subarray(offset, offset + 4);
  });
}

const states = [
  ['locked', 0, false],
  ['miss', 0, false],
  ['one', 1, false],
  ['two', 2, false],
  ['ready', 3, false],
  ['open', 3, true],
  ['wax', 0, true],
];

for (const [name, litLamps, open] of states) {
  writeFileSync(new URL(`captains-chest-${name}.png`, output), drawChest(name, litLamps, open));
}
