import { drawTopDownFigure } from '../rendering/top-down-figure.js';
import type { CharacterCatalog, RoomDefinition } from '../types.js';

export interface Participant { name: string; characterId?: string | undefined; }

export function participantFields(showPreview: boolean): {
  element: HTMLElement; preview: HTMLElement; setCatalog: (catalog: CharacterCatalog | undefined) => void;
  lockCharacter: (id: string | null) => void;
  setPerspective: (perspective: RoomDefinition['perspective']) => void;
  valid: () => boolean; value: () => Participant;
} {
  const element = document.createElement('div');
  element.className = 'entrance-participant';
  const nameLabel = document.createElement('label');
  nameLabel.htmlFor = 'player-name'; nameLabel.textContent = 'Dein Name';
  const name = document.createElement('input');
  name.id = 'player-name'; name.maxLength = 24; name.required = true;
  name.setAttribute('autocomplete', 'nickname');
  name.value = new URLSearchParams(location.search).get('name')?.slice(0, 24) || `Player-${Math.floor(1000 + Math.random() * 9000)}`;
  const label = document.createElement('label');
  label.htmlFor = 'character-select'; label.textContent = 'Deine Figur';
  const select = document.createElement('select'); select.id = 'character-select';
  const preview = document.createElement('canvas');
  preview.id = 'character-preview'; preview.width = 128; preview.height = 112;
  preview.setAttribute('aria-hidden', 'true');
  const portrait = document.createElement('div');
  portrait.className = 'entrance-portrait';
  const note = document.createElement('p');
  note.className = 'entrance-character-name';
  portrait.append(preview, note);
  let catalog: CharacterCatalog | undefined;
  let savedCharacter: string | null = null;
  let topDown = false;
  let revision = 0;
  const draw = (): void => {
    if (!showPreview) return;
    const current = ++revision;
    const ctx = preview.getContext('2d')!;
    ctx.clearRect(0, 0, preview.width, preview.height);
    portrait.hidden = !catalog;
    if (!catalog) return;
    const character = catalog.characters.find(c => c.id === select.value);
    note.textContent = character?.name ?? 'Standardfigur';
    if (topDown && !character) {
      ctx.save();
      ctx.translate(64, 104);
      ctx.scale(1.5, 1.5);
      drawTopDownFigure(ctx, { facing: 'down', state: 'idle', walkFrame: 0 });
      ctx.restore();
      return;
    }

    const image = new Image();
    const frameHeight = character?.frameHeight ?? 64;
    const frameWidth = character?.frameWidth ?? 48;
    image.onload = () => {
      if (revision !== current) return;
      ctx.imageSmoothingEnabled = false;
      const height = Math.min(96, 128 * frameHeight / frameWidth);
      const width = frameWidth * height / frameHeight;
      ctx.drawImage(image, 0, frameHeight * 2, frameWidth, frameHeight, (128 - width) / 2, 104 - height, width, height);
    };
    image.onerror = () => {
      if (revision === current) note.textContent = 'Vorschaubild vorübergehend nicht verfügbar.';
    };
    image.src = (topDown ? character?.topDownImageUrl : undefined) || character?.imageUrl || '/app-assets/character.png';
  };
  select.addEventListener('change', draw);
  name.addEventListener('input', () => name.setCustomValidity(''));
  element.append(nameLabel, name, label, select);
  return {
    element,
    preview: portrait,
    lockCharacter: id => {
      savedCharacter = id;
      select.disabled = id !== null;
      if (id !== null) {
        select.value = id;
        draw();
      }
    },
    setPerspective: perspective => {
      const nextTopDown = perspective === 'top-down';
      if (topDown === nextTopDown) return;
      topDown = nextTopDown;
      draw();
    },
    setCatalog: next => {
      const characters = next?.characters.filter(character => !character.npcOnly) ?? [];
      catalog = next && { ...next, characters };
      select.replaceChildren();
      for (const character of characters) {
        const option = document.createElement('option'); option.value = character.id; option.textContent = character.name; select.append(option);
      }
      select.value = savedCharacter ?? catalog?.defaultCharacterId ?? '';
      label.hidden = select.hidden = characters.length === 0;
      draw();
    },
    valid: () => {
      name.setCustomValidity(name.value.trim() ? '' : 'Bitte einen Namen eingeben.');
      return name.reportValidity();
    },
    value: () => ({ name: name.value.trim(), characterId: select.value || undefined }),
  };
}
