import type { InteractionVerb } from '../types.js';

const inventoryVerbs: readonly [InteractionVerb, string][] = [
  ['give', 'Gib'], ['open', 'Öffne'], ['pull', 'Ziehe'],
  ['look', 'Schau an'], ['close', 'Schließe'], ['push', 'Drücke'],
  ['take', 'Nimm'], ['talk', 'Rede'], ['use', 'Benutze']
];

const classicVerbs: readonly [InteractionVerb, string][] = [
  ['walk', 'Gehe zu'], ['open', 'Öffnen'], ['close', 'Schließen'], ['pull', 'Ziehen'],
  ['push', 'Drücken'], ['use', 'Benutzen'], ['talk', 'Spreche mit'], ['look', 'Ansehen']
];

export class VerbBar {
  private readonly bar = document.getElementById('verb-bar')!;
  private readonly buttons: HTMLButtonElement[];

  public constructor(canvas: HTMLCanvasElement, onSelect: (verb: InteractionVerb) => void, inventory: boolean) {
    this.buttons = (inventory ? inventoryVerbs : classicVerbs).map(([verb, label]) => {
      const button = document.createElement('button');
      button.type = 'button';
      button.dataset.verb = verb;
      button.textContent = label;
      button.onclick = event => {
        onSelect(verb);
        if (event.detail > 0) canvas.focus({ preventScroll: true });
      };
      return button;
    });
    this.bar.prepend(...this.buttons);
    this.setSelected('walk');
    window.addEventListener('keydown', event => {
      if (event.key !== 'Escape' || event.defaultPrevented || this.bar.hidden || this.bar.dataset.currentVerb === 'walk') return;
      const target = event.target;
      if (target instanceof HTMLElement && (target.isContentEditable || target.closest('input, textarea, select, dialog, #npc-dialogue, #npc-tour'))) return;
      onSelect('walk');
    });
  }

  public setDefault(verb: 'talk' | 'look' | null): void {
    if (this.bar.dataset.defaultVerb === (verb ?? '')) return;
    this.bar.dataset.defaultVerb = verb ?? '';
  }

  public setSelected(verb: InteractionVerb): void {
    this.bar.dataset.currentVerb = verb;
    for (const button of this.buttons) button.setAttribute('aria-pressed', String(button.dataset.verb === verb));
  }
}
