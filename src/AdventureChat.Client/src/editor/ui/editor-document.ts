import type { DocumentPage, ReadingDocument } from '../../types.js';
import type { InteractionFields } from './interaction-fields.js';

export function editDocument(fields: InteractionFields, content: ReadingDocument | null | undefined,
  update: (next: ReadingDocument | null) => void): void {
  fields.check('Dokument zum Lesen', !!content, enabled => update(enabled ? { pages: [{}] } : null));
  if (!content) return;
  const { pages } = content;
  pages.forEach((page, index) => {
    const number = index + 1;
    const group = fields.group(`Seite ${number} von ${pages.length}`);
    const edit = (value: DocumentPage) => update({ pages: pages.map((p, i) => index === i ? value : p) });
    group.multiline(`Seitentext ${number}`, page.text ?? '', text => edit({ ...page, text: text.trim() ? text : null }));
    group.text(`Seiten-PNG ${number}`, page.image ?? '', image => edit({ ...page, image: image || null }));
    if (index > 0) group.button(`Seite ${number} nach oben`, () => {
      const next = [...pages];
      next.splice(index - 1, 2, page, pages[index - 1]!);
      update({ pages: next });
    });
    if (pages.length > 1) group.button(`Seite ${number} löschen`,
      () => update({ pages: pages.filter((_, i) => index !== i) }));
  });
  if (pages.length < 16) fields.button('Seite hinzufügen', () => update({ pages: [...pages, {}] }));
}

export function documentProblem(content: ReadingDocument | null | undefined): string | null {
  if (!content) return null;
  for (const [index, page] of content.pages.entries()) {
    if (!page.text?.trim() && !page.image?.trim()) return `Seite ${index + 1} braucht einen Text oder ein PNG.`;
    if (page.text && page.text.length > 4000) return `Seite ${index + 1} darf höchstens 4000 Zeichen enthalten.`;
    if (page.image && (!page.image.startsWith('assets/images/') || !page.image.toLowerCase().endsWith('.png')))
      return `Seite ${index + 1} braucht einen PNG-Pfad unter assets/images/.`;
  }
  return null;
}
