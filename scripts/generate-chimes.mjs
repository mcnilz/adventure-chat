// Original two-room study for the chimes package. Run with node scripts/generate-chimes.mjs.
import { writeFileSync } from 'node:fs';

const rate = 22050;
const wave = turns => Math.sin(2 * Math.PI * turns);
function write(name, duration, sample) {
  const size = Math.round(duration * rate) * 2;
  const wav = Buffer.alloc(44 + size);
  wav.write('RIFF');
  wav.writeUInt32LE(36 + size, 4);
  wav.write('WAVEfmt ', 8);
  wav.writeUInt32LE(16, 16);
  wav.writeUInt16LE(1, 20);
  wav.writeUInt16LE(1, 22);
  wav.writeUInt32LE(rate, 24);
  wav.writeUInt32LE(rate * 2, 28);
  wav.writeUInt16LE(2, 32);
  wav.writeUInt16LE(16, 34);
  wav.write('data', 36);
  wav.writeUInt32LE(size, 40);
  for (let i = 0; i < size / 2; i++) {
    const value = sample(i / rate);
    if (Math.abs(value) > 1) throw Error('Clipping: ' + name);
    wav.writeInt16LE(Math.round(value * 32767), 44 + 2 * i);
  }
  writeFileSync(new URL('../worlds/chimes/assets/audio/' + name + '.wav', import.meta.url), wav);
}

// Staggered harbour lights. In the workshop the high part answers a pulse later.
const beat = 0.6;
const cycle = 20 * beat;
const bass = [45, 41, 48, 43];
const lights = [76, 71, 72, 67, 69, 74, 71, 64];
for (const inside of [false, true]) {
  const notes = [];
  function note(start, pitch, level, decay) {
    notes.push({ start: start * beat, hz: 440 * 2 ** ((pitch - 69) / 12), level, decay });
  }
  bass.forEach((root, bar) => {
    note(5 * bar, root, .145, 1.45);
    note(5 * bar + 2, root + 7, .07, 2.8);
    note(5 * bar + .5, lights[2 * bar], .095, 2.4);
    note(5 * bar + 3, lights[2 * bar + 1], .105, 2.1);
    if (inside) {
      note(5 * bar + 1.5, lights[2 * bar] - 12, .09, 4);
      note(5 * bar + 4, root + 19, .085, 4);
    }
  });
  write(inside ? 'gears' : 'lights', cycle, time => {
    let mix = 0;
    for (const { start, hz, level, decay } of notes) {
      const t = (time + cycle - start) % cycle;
      const phase = hz * t;
      const tone = wave(phase) + (inside ? .45 : .16) * wave(2 * phase) + .1 * wave(3 * phase);
      mix += level * tone * Math.min(1, t * 80) * Math.exp(-t * decay);
    }
    return mix;
  });
}

// Periodic filtered surf with two overlapping swells.
let seed = 924;
const surf = Array.from({ length: 240 }, (_, n) => {
  seed = 48271 * seed % 2147483647;
  return { phase: seed / 2147483647, hz: 95 + n * 2.125 + (n % 5) / 8 };
});
write('tide', 8, time => {
  const wash = surf.reduce((sum, { phase, hz }) => sum + wave(hz * time + phase), 0);
  return wash * (.002 + .0009 * wave(time / 4) + .0006 * wave(time * 3 / 8));
});
write('bell', 1.6, t => Math.min(1, t * 600) * Math.exp(-4.3 * t) *
  (.32 * wave(923 * t) + .18 * wave(1379 * t) + .12 * wave(2503 * t) * Math.exp(-12 * t)));
