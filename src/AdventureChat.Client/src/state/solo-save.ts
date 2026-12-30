import type { SoloSaveResultDto } from '../types.js';

function slotKey(worldId: string): string {
  return 'solo-save:' + worldId;
}

interface SoloSlot {
  readonly savedGame: string;
  readonly characterId: string | null;
  readonly savedAt: number;
}

export function readSlot(worldId: string): SoloSlot | undefined {
  let raw: string | null;
  try { raw = localStorage.getItem(slotKey(worldId)); }
  catch { return undefined; }
  if (raw === null) return undefined;
  try {
    const data: unknown = JSON.parse(raw);
    if (data && typeof data === 'object' &&
        'savedGame' in data && typeof data.savedGame === 'string' && /^[A-Za-z0-9_-]{1,24576}$/.test(data.savedGame) &&
        'characterId' in data && (data.characterId === null || typeof data.characterId === 'string') &&
        'savedAt' in data && typeof data.savedAt === 'number' && Number.isFinite(new Date(data.savedAt).getTime()))
      return { savedGame: data.savedGame, characterId: data.characterId, savedAt: data.savedAt };
  } catch { /* Keep a broken slot selectable so it can be explained or replaced. */ }
  return { savedGame: '', characterId: null, savedAt: 0 };
}

export async function saveSlot(worldId: string, characterId: string | null, request: () => Promise<SoloSaveResultDto>): Promise<string> {
  const key = slotKey(worldId);
  try {
    const previous = localStorage.getItem(key);
    if (previous !== null && !window.confirm('Den vorhandenen Spielstand dieser Welt überschreiben?'))
      return 'Der bisherige Spielstand bleibt erhalten.';
    const result = await request();
    if (!result.savedGame) return result.error ?? 'Speichern fehlgeschlagen.';
    if (localStorage.getItem(key) !== previous) return 'Ein anderer Tab hat gespeichert. Bitte erneut versuchen.';
    const slot: SoloSlot = { savedGame: result.savedGame, characterId, savedAt: Date.now() };
    // One atomic replacement. A quota error must leave the previous slot intact.
    localStorage.setItem(key, JSON.stringify(slot));
    return 'Spiel gespeichert – in diesem Browser.';
  } catch {
    return 'Speichern fehlgeschlagen. Bitte den Browserspeicher prüfen.';
  }
}
