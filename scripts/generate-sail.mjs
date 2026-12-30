import { writeFileSync } from 'node:fs';
import { pixelArtRaster } from './pixel-art-raster.mjs';

const output = new URL('../worlds/sail/assets/images/', import.meta.url);
const timber = ['#140e24', '#432139', '#77372b', '#c06939', '#ffc278'];
const brass = ['#21122c', '#793d31', '#b36832', '#eaa346', '#ffe994'];
const linen = ['#372443', '#835368', '#b27b72', '#d8a57c', '#f7cd96', '#ffedbd'];
const crimson = ['#251638', '#5b1d44', '#922445', '#c13542', '#ef573e', '#ff9960'];

function sail(height) {
  const { dot, rect, ellipse, bevel, line, png } = pixelArtRaster(196, 224);
  const head = 174 - height;
  const rope = (x, y, u, v) => {
    line(x, y, u, v, timber[0], 2);
    line(x, y, u, v, brass[3]);
  };
  ellipse(42, 218, 42, 5, () => '#160d28b0');
  rope(16, 195, 32, 13);
  rope(36, 14, 177, 175);
  bevel(27, 8, 12, 208, timber);
  for (let y = 16; y < 203; y++) {
    dot(31, y, y % 13 < 5 ? timber[3] : timber[2]);
    dot(35, y, timber[1]);
  }
  for (const y of [11, 23, 164, 181, 198]) bevel(25, y, 16, 6, brass);
  ellipse(32, 6, 6, 6, (x, y) => brass[Math.round(2 - x - y)]);
  for (let x = 0; x < 42; x++) {
    const y = 7 + Math.round(2 * Math.sin(x / 6));
    const h = Math.ceil(13 * (1 - x / 42));
    rect(38 + x, y, 1, h, crimson[0]);
    rect(38 + x, y + 1, 1, h - 1, x % 20 < 12 ? crimson[4] : crimson[2]);
    dot(38 + x, y, brass[4]);
  }

  // The head rides up the mast. The foot stays attached to the boom.
  for (let x = 0; x < 134; x++) {
    const u = x / 134;
    const rise = Math.round(height * (1 - u) + 8 * Math.sin(Math.PI * u));
    const belly = Math.round(Math.sin(Math.PI * u) * (height / 16 - 4));
    for (let dy = 0; dy <= rise; dy++) {
      const v = dy / height;
      const seam = (dy + Math.round(u * 6)) % 23;
      const wave = Math.sin(24 * u + 2 * v) * (1 - height / 175);
      const light = 4.1 + wave - v + Math.sin(seam / 7) - (seam < 2 ? 1 : 0);
      const trim = x < 8 || dy < 10 || rise - dy < 8;
      const stripe = dy >= 13 && dy < 16 || rise - dy === 11;
      const dx = x - 43, offset = dy - 49;
      const moon = dx * dx + offset * offset <= 22 ** 2 &&
        (dx - 9) ** 2 + (offset - 6) ** 2 > 19 ** 2;
      const star = Math.abs(dx - 12) + Math.abs(offset - 7) < 6;
      const palette = trim || stripe || moon || star ? crimson : linen;
      const edge = !x || !dy || dy === rise;
      dot(40 + x, 174 - dy + belly, palette[edge ? 0 : Math.max(1, Math.min(5, Math.floor(light)))]);
    }
  }
  for (let y = head; y < 172; y += 22) bevel(34, y, 10, 4, brass);
  bevel(21, 174, 159, 7, timber);
  for (const x of [38, 42, 76, 110, 144, 168, 172]) bevel(x, 171, 4, 12, brass);
  bevel(16, 203, 35, 14, timber);
  bevel(12, 214, 43, 6, brass);
  ellipse(25, 197, 12, 12, (x, y) => {
    const r = Math.hypot(x, y);
    return brass[r > .92 || r < .69 ? 0 : y < 0 ? 4 : 2];
  });
  for (let i = 0; i < 6; i++) {
    const angle = Math.PI * i / 3;
    line(25, 197, Math.round(25 + 14 * Math.cos(angle)), Math.round(197 + 14 * Math.sin(angle)), brass[3], 2);
  }
  bevel(22, 194, 8, 8, brass);
  return png();
}

for (const [index, height] of [15, 42, 78, 118, 148].entries())
  writeFileSync(new URL(`sail-${index}.png`, output), sail(height));
