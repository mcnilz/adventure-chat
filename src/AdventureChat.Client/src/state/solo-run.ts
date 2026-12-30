import type { JoinRoomResultDto } from '../types.js';

function storageKey(worldId: string): string {
  return 'solo-run:' + worldId;
}

export interface RunCredentials { runId: string; resumeToken: string; }
export function savedRun(worldId: string): RunCredentials | undefined {
  try {
    const saved: unknown = JSON.parse(sessionStorage.getItem(storageKey(worldId)) ?? 'null');
    if (typeof saved === 'object' && saved !== null && 'runId' in saved && 'resumeToken' in saved &&
        typeof saved.runId === 'string' && typeof saved.resumeToken === 'string') return { runId: saved.runId, resumeToken: saved.resumeToken };
  } catch { /* Invalid local state cannot be resumed. */ }
  return undefined;
}

export function rememberRun(worldId: string, result: JoinRoomResultDto): RunCredentials {
  const { runId, resumeToken } = result;
  if (!runId || !resumeToken) throw new Error('Daten zur Wiederaufnahme des Solospiels fehlen.');
  const credentials = { runId, resumeToken };
  sessionStorage.setItem(storageKey(worldId), JSON.stringify(credentials));
  return credentials;
}

export function forgetRun(worldId: string): void {
  sessionStorage.removeItem(storageKey(worldId));
}
