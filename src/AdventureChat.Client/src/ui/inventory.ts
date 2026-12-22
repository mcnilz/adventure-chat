import type { AdventureGame } from '../game.js';
import type { InventoryItem } from '../types.js';

const COLUMNS = 4;
const ROWS = 2;
const VISIBLE_ITEMS = COLUMNS * ROWS;

export class InventoryPanel {
  private readonly items = document.getElementById('inventory-items')!;
  private readonly arrows = document.getElementById('inventory-scroll')!;
  private readonly previous = document.querySelector<HTMLButtonElement>('#inventory-previous')!;
  private readonly next = document.querySelector<HTMLButtonElement>('#inventory-next')!;
  private start = 0;

  public constructor(private readonly game: AdventureGame) {
    this.previous.onclick = () => this.scroll(-1);
    this.next.onclick = () => this.scroll(1);
  }

  private scroll(direction: number): void {
    const start = this.start + direction * COLUMNS;
    const visible = this.game.state.inventory.slice(start, start + VISIBLE_ITEMS);
    const selected = this.game.selectedInventoryItem;
    if (selected && !visible.some(item => item.id === selected)) this.game.chooseVerb('walk');
    this.start = start;
    this.update();
  }

  public update(): void {
    const inventory = this.game.state.inventory;
    const lastStart = Math.max(0, Math.ceil(inventory.length / COLUMNS) - ROWS) * COLUMNS;
    const focused = document.activeElement instanceof HTMLButtonElement && this.items.contains(document.activeElement)
      ? document.activeElement.dataset.itemId : undefined;
    const selected = inventory.findIndex(item => item.id === this.game.selectedInventoryItem);
    this.start = Math.min(this.start, lastStart);
    if (selected >= 0) {
      const rowStart = Math.floor(selected / COLUMNS) * COLUMNS;
      this.start = Math.min(rowStart, Math.max(this.start, rowStart - VISIBLE_ITEMS + COLUMNS));
    }
    this.arrows.hidden = lastStart === 0;
    this.previous.disabled = this.start === 0;
    this.next.disabled = this.start === lastStart;
    this.items.replaceChildren();
    for (let slot = 0; slot < VISIBLE_ITEMS; slot++) {
      const item = inventory[this.start + slot];
      if (!item) {
        const empty = document.createElement('span');
        empty.setAttribute('aria-hidden', 'true');
        this.items.append(empty);
        continue;
      }
      const button = this.itemButton(item);
      this.items.append(button);
      if (focused === item.id) button.focus({ preventScroll: true });
    }
  }

  private itemButton(item: InventoryItem): HTMLButtonElement {
    const button = document.createElement('button');
    button.type = 'button';
    button.dataset.itemId = item.id;
    button.title = item.name + ' · ' + item.description;
    button.setAttribute('aria-pressed', String(item.id === this.game.selectedInventoryItem));
    const image = document.createElement('img');
    image.src = item.image;
    image.alt = item.name;
    button.append(image);
    button.onclick = () => this.game.chooseItem(item.id);
    button.oncontextmenu = event => {
      event.preventDefault();
      this.game.chooseItem(item.id, true);
    };
    return button;
  }
}
