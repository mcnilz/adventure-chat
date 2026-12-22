import { ACTION_VERBS } from '../../input/object-action.js';
import type { InteractionVerb, InventoryItem } from '../../types.js';

export class EditorPreviewControls {
  public readonly element = document.querySelector<HTMLElement>('#preview-controls')!;
  public readonly verb = document.querySelector<HTMLSelectElement>('#preview-verb')!;
  private readonly status = document.querySelector<HTMLElement>('#preview-result')!;
  private items: readonly InventoryItem[] = [];

  public constructor(onVerbChanged: () => void) {
    this.verb.onchange = () => {
      onVerbChanged();
      this.result(this.description());
      if (this.verb.value.startsWith('look-item:')) this.verb.value = '';
    };
  }

  public open(roomName: string, supportsInventory: boolean): void {
    const verbs = ACTION_VERBS.filter(([value]) => supportsInventory || value !== 'take');
    this.verb.replaceChildren(new Option('Automatisch', ''), new Option('Gehe zu', 'walk'),
      ...verbs.map(([value, label]) => new Option(label, value)), new Option('Spreche mit', 'talk'));
    this.element.hidden = false;
    if (supportsInventory) this.verb.add(new Option('Schau an', 'look'));
    this.inventory([]);
    this.verb.value = '';
    this.result(roomName);
  }

  public close(): void { this.element.hidden = true; }
  public inventory(items: readonly InventoryItem[]): void {
    this.items = items;
    const current = this.verb.value;
    for (const option of Array.from(this.verb.options))
      if (option.value.includes(':')) option.remove();
    for (const item of items) this.verb.add(new Option(`Benutze ${item.name} mit …`, 'item:' + item.id));
    for (const item of items) this.verb.add(new Option(`Gib ${item.name} an …`, 'give:' + item.id));
    for (const item of items) this.verb.add(new Option(`Sieh ${item.name} an`, 'look-item:' + item.id));
    this.verb.value = Array.from(this.verb.options).some(option => option.value === current) ? current : '';
  }

  private description(): string {
    return this.verb.value.startsWith('look-item:')
      ? this.items.find(item => item.id === this.verb.value.slice(10))?.description ?? '' : '';
  }

  public selectedItem(): string | undefined {
    const [kind, id] = this.verb.value.split(':');
    return kind === 'item' || kind === 'give' ? id : undefined;
  }

  public selectedVerb(): InteractionVerb | '' {
    if (this.verb.value.startsWith('give:')) return 'give';
    return this.selectedItem() ? 'use' : this.verb.value as InteractionVerb | '';
  }

  public result(message: string): void { this.status.textContent = message; }
}
