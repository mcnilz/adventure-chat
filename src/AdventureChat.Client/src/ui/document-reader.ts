import type { InventoryItem, ReadingDocument } from '../types.js';

function control(label: string, action: () => void): HTMLButtonElement {
  const button = document.createElement('button');
  button.type = 'button';
  button.textContent = label;
  button.onclick = action;
  return button;
}

export class DocumentReader {
  private readonly dialog = document.createElement('dialog');
  private itemId: string | undefined;

  public constructor(private readonly resolveImage: (path: string) => string = path => path) {
    this.dialog.className = 'document-reader';
    this.dialog.onkeydown = event => event.stopPropagation();
    this.dialog.oncancel = event => {
      event.preventDefault();
      this.close();
    };
  }

  public get isOpen(): boolean { return this.dialog.open; }

  public inventory(items: readonly InventoryItem[]): void {
    if (this.itemId && !items.some(item => item.id === this.itemId)) this.close();
  }

  public close(): void {
    this.dialog.close();
    this.dialog.remove();
    this.dialog.replaceChildren();
    this.itemId = undefined;
  }

  public open(title: string, content: ReadingDocument, itemId?: string): void {
    if (!content.pages.length) return;
    if (this.isOpen) this.close();
    this.itemId = itemId;
    let index = 0;
    let zoom = 100;
    const header = document.createElement('header');
    const heading = document.createElement('h2');
    heading.textContent = title;
    header.append(heading, control('Schließen', () => this.close()));

    const sheet = document.createElement('article');
    sheet.tabIndex = 0;
    const footer = document.createElement('footer');
    const pageNumber = document.createElement('output');
    const scale = document.createElement('output');
    const back = control('Zurück', () => show(index - 1));
    const forward = control('Weiter', () => show(index + 1));
    const smaller = control('−', () => resize(zoom - 25));
    const larger = control('+', () => resize(zoom + 25));
    smaller.setAttribute('aria-label', 'Verkleinern');
    larger.setAttribute('aria-label', 'Vergrößern');
    footer.append(back, pageNumber, forward, smaller, scale, larger);

    const resize = (percent: number): void => {
      zoom = percent;
      sheet.style.setProperty('--reading-zoom', zoom + '%');
      scale.value = zoom + ' %';
      smaller.disabled = zoom <= 100;
      larger.disabled = zoom >= 200;
    };
    const show = (next: number): void => {
      const page = content.pages[next];
      if (!page) return;
      index = next;
      sheet.replaceChildren();
      if (page.image) {
        const image = document.createElement('img');
        image.src = this.resolveImage(page.image);
        image.alt = title + ' · Seite ' + (index + 1);
        sheet.append(image);
      }
      if (page.text) {
        const text = document.createElement('p');
        text.textContent = page.text;
        sheet.append(text);
      }
      sheet.scrollTo(0, 0);
      back.disabled = index === 0;
      forward.disabled = index === content.pages.length - 1;
      pageNumber.value = (index + 1) + ' / ' + content.pages.length;
    };
    this.dialog.setAttribute('aria-label', title);
    this.dialog.replaceChildren(header, sheet, footer);
    resize(zoom);
    show(0);
    document.body.append(this.dialog);
    this.dialog.showModal();
  }
}
