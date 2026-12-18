import type { InteractionVerb } from '../types.js';

export class VerbBar {
  private readonly buttons = Array.from(document.querySelectorAll<HTMLButtonElement>('#verb-bar button[data-verb]'));

  public constructor(canvas: HTMLCanvasElement, onSelect: (verb: InteractionVerb) => void) {
    for (const button of this.buttons) button.addEventListener('click', event => {
      const verb = button.dataset.verb as InteractionVerb;
      onSelect(verb);
      // Mouse players can hold Space while aiming. Keyboard activation keeps its button focus.
      if (event.detail > 0) canvas.focus({ preventScroll: true });
    });
  }

  public setSelected(verb: InteractionVerb): void {
    for (const button of this.buttons) button.setAttribute('aria-pressed', String(button.dataset.verb === verb));
  }

}
