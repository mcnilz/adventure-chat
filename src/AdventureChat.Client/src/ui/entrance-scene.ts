import type { RoomDefinition } from '../types.js';

export function entranceScene(
  character: HTMLElement, setPerspective: (perspective: RoomDefinition['perspective']) => void
): {
  element: HTMLElement; showWorld: (worldId: string) => Promise<void>; dispose: () => void;
} {
  const element = document.createElement('figure');
  element.className = 'entrance-scene';
  const caption = document.createElement('figcaption');
  caption.className = 'entrance-scene-caption';
  caption.textContent = 'Startraum';
  const status = document.createElement('p');
  status.className = 'entrance-scene-status';
  element.append(caption, status, character);
  let pending: AbortController | undefined;
  let backdrop: HTMLImageElement | undefined;

  return {
    element,
    showWorld: async worldId => {
      pending?.abort();
      const request = new AbortController();
      pending = request;
      backdrop?.remove();
      backdrop = undefined;
      caption.textContent = 'Startraum';
      status.textContent = 'Szene wird geladen …';
      setPerspective(undefined);

      try {
        const api = `/api/worlds/${encodeURIComponent(worldId)}`;
        const start = await fetch(`${api}/start`, { signal: request.signal });
        if (!start.ok) throw new Error('Startraum fehlt');
        const { roomId } = await start.json() as { roomId: string };
        const response = await fetch(`${api}/rooms/${encodeURIComponent(roomId)}`, { signal: request.signal });
        if (!response.ok) throw new Error('Startraum fehlt');
        const room = await response.json() as Pick<RoomDefinition, 'name' | 'backgroundUrl' | 'perspective'>;
        if (request.signal.aborted) return;
        caption.textContent = room.name;
        setPerspective(room.perspective);
        const image = new Image();
        image.className = 'entrance-scene-image';
        image.alt = '';
        image.src = room.backgroundUrl;
        await image.decode();
        if (request.signal.aborted) return;
        backdrop = image;
        element.append(image);
        status.textContent = '';
      } catch {
        if (!request.signal.aborted) status.textContent = 'Szene vorübergehend nicht verfügbar.';
      }
    },
    dispose: () => pending?.abort()
  };
}
