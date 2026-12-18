import { createPng } from './png.js';

export function pixelArtRaster(width, height) {
  const pixels = Array(width * height).fill('#00000000');
  const dot = (x, y, color) => {
    if (x >= 0 && x < width && y >= 0 && y < height) pixels[y * width + x] = color;
  };
  const fill = (x, y, w, h, colorAt) => {
    for (let dy = 0; dy < h; dy++) {
      for (let dx = 0; dx < w; dx++) {
        const color = colorAt(dx, dy);
        if (color) dot(x + dx, y + dy, color);
      }
    }
  };
  const rect = (x, y, w, h, color) => fill(x, y, w, h, () => color);
  const ellipse = (x, y, rx, ry, colorAt) => fill(x - rx, y - ry, 2 * rx + 1, 2 * ry + 1, (dx, dy) => {
    const nx = (dx - rx) / rx;
    const ny = (dy - ry) / ry;
    return nx * nx + ny * ny <= 1 ? colorAt(nx, ny) : undefined;
  });
  const line = (x0, y0, x1, y1, color, weight = 1) => {
    const steps = Math.max(Math.abs(x1 - x0), Math.abs(y1 - y0), 1);
    for (let i = 0; i <= steps; i++) {
      rect(Math.round(x0 + (x1 - x0) * i / steps), Math.round(y0 + (y1 - y0) * i / steps), weight, weight, color);
    }
  };
  const bevel = (x, y, w, h, colors) => {
    rect(x, y, w, h, colors[0]);
    rect(x + 1, y + 1, w - 2, h - 2, colors[2]);
    rect(x + 1, y + 1, w - 2, 1, colors[4]);
    rect(x + 1, y + 2, 1, h - 4, colors[3]);
    rect(x + w - 2, y + 2, 1, h - 3, colors[1]);
  };
  const png = () => createPng(width, height, (x, y) => {
    const hex = pixels[y * width + x].slice(1);
    const color = hex.match(/../g).map(channel => Number.parseInt(channel, 16));
    return color.length === 4 ? color : [...color, 255];
  });
  return { dot, fill, rect, ellipse, line, bevel, png };
}
