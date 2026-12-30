import type { RoomDetail } from '../../types.js';
import type { EditorState } from '../core/editor-state.js';
import { InteractionFields, updateInteractionForm } from './interaction-fields.js';
import { editDocument, documentProblem } from './editor-document.js';
import type { EditorFormat } from './editor-format.js';

export class EditorDetails {
  private readonly root = document.querySelector<HTMLElement>('#room-details')!;
  private readonly form = this.root.querySelector<HTMLElement>('.interaction-panel')!;
  private readonly error = this.root.querySelector<HTMLElement>('[role="alert"]')!;
  private index = 0;
  private enabled = false;
  private supportsDocuments = false;

  public constructor(private readonly state: EditorState, private readonly changed: () => void) {}

  public update(format: EditorFormat, reset = false): void {
    if (reset) this.index = 0;
    this.enabled = format.supportsDiscoveries();
    this.supportsDocuments = format.supportsDocuments();
    this.root.hidden = !this.enabled;
    this.error.hidden = true;
    if (this.enabled) this.render();
  }

  public validate(): boolean {
    const room = this.state.getRoom();
    const details = room.details ?? [];
    if (!this.supportsDocuments && details.some(detail => detail.document)) {
      this.root.hidden = false;
      if (!this.enabled) this.form.replaceChildren();
      return this.report('Wähle Weltformat 1.21.0, um die Dokumente zu bearbeiten oder zu entfernen.');
    }
    if (!this.enabled && details.some(detail => detail.discovery)) {
      this.root.hidden = false;
      this.form.replaceChildren();
      return this.report('Wähle Weltformat 1.19.0, um die Erkenntnisse zu bearbeiten oder zu entfernen.');
    }
    if (!this.enabled) return true;
    if (this.form.querySelector<HTMLInputElement>('input:invalid')?.reportValidity() === false) return false;
    for (const [index, detail] of details.entries()) {
      const problem = detailProblem(detail, room.size, details) ?? documentProblem(detail.document);
      if (problem) {
        this.index = index;
        this.render();
        return this.report(problem);
      }
    }
    this.error.hidden = true;
    return true;
  }

  private report(message: string): false {
    this.error.hidden = false;
    this.error.textContent = message;
    this.error.scrollIntoView({ block: 'nearest' });
    return false;
  }

  private save(details: RoomDetail[]): void {
    this.state.setDetails(details);
    this.changed();
    this.render();
  }

  private render(): void {
    this.error.hidden = true;
    const next = document.createElement('div');
    const fields = new InteractionFields(next);
    const { details, size } = this.state.getRoom();
    const list = details ?? [];
    this.index = Math.min(this.index, Math.max(0, list.length - 1));
    if (list.length) {
      fields.select('Bilddetail auswählen', String(this.index), list.map((item, i) => [String(i), item.name] as const),
        value => { this.index = Number(value); this.render(); });
    }
    if (list.length < 64) fields.button('Bilddetail anlegen', () => {
      this.index = list.length;
      this.save([...list, { name: 'Neues Bilddetail', description: '', x: 0, y: 0,
        width: Math.min(32, size.width), height: Math.min(32, size.height) }]);
    });
    const detail = list[this.index];
    if (detail) {
      const change = (patch: Partial<RoomDetail>) =>
        this.save(list.map(item => item === detail ? { ...item, ...patch } : item));
      const area = fields.group('Bereich im Hintergrund');
      area.text('Bilddetailname', detail.name, name => change({ name }));
      for (const [key, label] of [['x', 'X'], ['y', 'Y'], ['width', 'Breite'], ['height', 'Höhe']] as const)
        area.number('Bilddetail ' + label, detail[key], value => change({ [key]: value }));
      area.text('Beschreibung', detail.description, description => change({ description }));
      if (this.supportsDocuments) editDocument(area, detail.document, document => change({ document }));
      const discovery = detail.discovery;
      area.check('Erkenntnis festhalten', !!discovery, enabled =>
        change({ discovery: enabled ? { id: '', knownDescription: '' } : null }));
      if (discovery) {
        area.text('Erkenntnis-ID', discovery.id, id => change({ discovery: { ...discovery, id } }));
        area.text('Folgetext', discovery.knownDescription, knownDescription =>
          change({ discovery: { ...discovery, knownDescription } }));
      }
      fields.button('Bilddetail löschen', () => this.save(list.filter(item => item !== detail)));
    }
    updateInteractionForm(this.form, next);
  }
}

function detailProblem(detail: RoomDetail, size: { width: number; height: number }, list: readonly RoomDetail[]): string | null {
  const { x, y, width, height, name, description, discovery } = detail;
  if (![x, y, width, height].every(Number.isInteger) || x < 0 || y < 0 || width < 1 || height < 1 ||
    x + width > size.width || y + height > size.height)
    return 'Das Bilddetail muss mit ganzen Pixeln vollständig im Raum liegen und mindestens 1 × 1 Pixel groß sein.';
  if (!name.trim() || [...name].length > 100) return 'Der Bilddetailname braucht 1 bis 100 Zeichen.';
  if (!description.trim() || [...description].length > 200) return 'Die Beschreibung braucht 1 bis 200 Zeichen.';
  if (!discovery) return null;
  const { id, knownDescription } = discovery;
  if (!/^[a-zA-Z0-9_-]{1,64}$/.test(id)) return 'Die Erkenntnis-ID braucht 1 bis 64 Zeichen aus A–Z, a–z, 0–9, _ oder -.';
  if (list.some(item => item !== detail && item.discovery?.id === id)) return 'Die Erkenntnis-ID muss im Raum eindeutig sein.';
  if (!knownDescription.trim() || [...knownDescription].length > 200 || knownDescription.trim() === description.trim())
    return 'Der Folgetext braucht 1 bis 200 Zeichen und muss sich von der Beschreibung unterscheiden.';
  return null;
}
