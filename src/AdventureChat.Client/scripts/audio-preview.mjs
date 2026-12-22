import { execFileSync } from 'node:child_process';
import { mkdir, readFile, readdir, writeFile } from 'node:fs/promises';
import { basename, join, resolve } from 'node:path';
import { createAudioMixer, encodeWav16, inspectSong, loadSong } from 'chipcadence';

// The CLI renders the base arrangement. Select scenes through the public mixer for room previews.
const output = resolve(process.argv[2] ?? '../../.scratch/adventure-chat/evidence/39/audio');
await mkdir(output, { recursive: true });
function cli(...args) {
  return execFileSync(process.execPath, ['node_modules/chipcadence/cli/chipcadence.mjs', ...args], { encoding: 'utf8' });
}
const source = 'audio/reference';
const effects = (await readdir(source + '/sfx')).filter(name => name.endsWith('.yaml'));
for (const name of ['rooms.yaml', ...effects.map(file => 'sfx/' + file)]) {
  const song = join(source, name);
  const target = join(output, basename(name, '.yaml'));
  cli('validate', song);
  const info = cli('inspect', song, '--audio', '--json');
  const { audio } = JSON.parse(info);
  if (audio.nonFiniteSamples || audio.clippedSamples || audio.stolenVoices) throw new Error(info);
  await writeFile(target + '.json', info);
  cli('bundle', song, '-o', target + '.yaml');
  cli('validate', target + '.yaml');
  cli('render', target + '.yaml', '-o', target + '.wav');
  console.log(name, 'peak', audio.peak.toFixed(3));
}

const score = await loadSong(await readFile(join(output, 'rooms.yaml'), 'utf8'));
if (!score.ok) throw new Error(JSON.stringify(score.diagnostics));
const sampleRate = 48000;

// Audition the quiet details in isolation, at their relative in-game levels.
const walk = new Float32Array(12 * sampleRate);
const walkRight = new Float32Array(walk.length);
const footsteps = createAudioMixer({ sampleRate });
let walkCursor = 0;
function renderUntil(end) {
  footsteps.render(walk.subarray(walkCursor, end), walkRight.subarray(walkCursor, end));
  walkCursor = end;
}
async function clip(seconds, name) {
  const song = await loadSong(await readFile(join(output, name + '.yaml'), 'utf8'));
  if (!song.ok) throw new Error(JSON.stringify(song.diagnostics));
  renderUntil(Math.round(seconds * sampleRate));
  footsteps.playSfx(song.value, { tailSeconds: 0.1 });
}
for (const [index, surface] of ['wood', 'stone', 'grass', 'earth'].entries()) {
  for (let i = 0; i < 4; i++) {
    await clip(0.25 + 0.48 * (index * 4 + i), `step-${surface}-${i % 2 ? 'b' : 'a'}`);
  }
}
for (let i = 0; i < 4; i++) await clip(8.25 + i, i % 2 ? 'clock-tock' : 'clock-tick');
renderUntil(walk.length);
await save('footsteps', footsteps, walk, walkRight);

async function save(name, mixer, left, right) {
  let peak = 0;
  for (let i = 0; i < left.length; i++) peak = Math.max(peak, Math.abs(left[i]), Math.abs(right[i]));
  if (!(peak > 0 && peak < 1) || mixer.state.stolenVoices) throw new Error(`${name}: peak ${peak}`);
  await writeFile(join(output, name + '.wav'), encodeWav16(sampleRate, left, right));
  console.log(name, 'peak', peak.toFixed(3));
  mixer.dispose();
}

const { musicalFrames, scenes } = inspectSong(score.value, sampleRate);
for (const scene of scenes) {
  const mixer = createAudioMixer({ sampleRate });
  mixer.load(score.value);
  mixer.setScene(scene);
  mixer.play();
  const left = new Float32Array(musicalFrames + 2 * sampleRate);
  const right = new Float32Array(left.length);
  mixer.render(left, right);
  await save(scene, mixer, left, right);
}

// A continuous walk for auditioning bridges and cues without solving the puzzles.
const tour = createAudioMixer({ sampleRate });
tour.load(score.value);
tour.setLoop(true);
tour.setScene('lounge');
tour.setSfxGain(0.7);
tour.play();
const steps = [
  [3, 'bell'], [6, 'wood', 'treasure'], [10, 'garden'],
  [21, 'tour-map'], [30, 'tour-depth'], [37, 'tour-combined'], [42, 'coastal-steps'], [47, 'harbour'],
  [49, 'success', 'discovery'], [57, 'signal', 'regatta'], [61, 'gate-open'], [62, 'workshop'],
  [70, 'door-open'], [71, 'garden'], [76, 'lounge'], [84]
];
const left = new Float32Array(steps.at(-1)[0] * sampleRate);
const right = new Float32Array(left.length);
let cursor = 0;
for (const [second, event, cue] of steps) {
  const end = second * sampleRate;
  tour.render(left.subarray(cursor, end), right.subarray(cursor, end));
  cursor = end;
  if (!event) break;
  if (scenes.includes(event)) tour.setScene(event);
  else {
    const sound = await loadSong(await readFile(join(output, event + '.yaml'), 'utf8'));
    if (!sound.ok) throw new Error(JSON.stringify(sound.diagnostics));
    tour.playSfx(sound.value);
  }
  if (cue) tour.playCue(cue, 'beat', 'insert');
}
const tail = 2 * sampleRate;
for (let i = 0; i < tail; i++) {
  left[left.length - 1 - i] *= i / tail;
  right[right.length - 1 - i] *= i / tail;
}
await save('tour', tour, left, right);
