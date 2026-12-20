import { mkdir, readFile, readdir, writeFile } from 'node:fs/promises';
import { basename, dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { bundleSong, loadSong } from 'chipcadence';

const source = fileURLToPath(new URL('../audio/reference/', import.meta.url));
const target = fileURLToPath(new URL('../../AdventureChat.Server/wwwroot/js/audio-assets/reference/', import.meta.url));
await mkdir(target, { recursive: true });

async function bundle(file) {
  const song = await loadSong(await readFile(file, 'utf8'),
    path => readFile(join(dirname(file), path), 'utf8'), file);
  if (!song.ok) throw new Error(JSON.stringify(song.diagnostics));
  const result = bundleSong(song.value);
  const check = await loadSong(result, undefined, file);
  if (!check.ok) throw new Error(JSON.stringify(check.diagnostics));
  await writeFile(join(target, basename(file, '.yaml') + '.txt'), result);
}

await bundle(join(source, 'rooms.yaml'));
for (const name of await readdir(join(source, 'sfx'))) {
  if (name.endsWith('.yaml')) await bundle(join(source, 'sfx', name));
}
