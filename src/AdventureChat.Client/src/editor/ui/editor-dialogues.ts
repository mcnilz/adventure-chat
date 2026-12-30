import type { DialogueLine } from '../../types.js';
import type { EditorState } from '../core/editor-state.js';
import type { AuthoredDialogueOption, AuthoredNpc } from '../core/editor-types.js';
import type { EditorFormat } from './editor-format.js';
import { unusedId } from './editor-state-fields.js';
import { InteractionFields, updateInteractionForm } from './interaction-fields.js';

export class EditorDialogues {
  private readonly root = document.querySelector<HTMLElement>('#room-dialogues')!;
  private readonly form = this.root.querySelector<HTMLElement>('.interaction-panel')!;
  private readonly error = this.root.querySelector<HTMLElement>('[role="alert"]')!;
  private enabled = false;
  private npcIndex = 0;
  private optionIndex = 0;

  public constructor(private readonly state: EditorState, private readonly changed: () => void) {}

  public update(format: EditorFormat, reset = false): void {
    if (reset) this.npcIndex = this.optionIndex = 0;
    this.enabled = format.supportsTopics();
    this.root.hidden = !this.enabled || !this.state.getRoom().npcs?.length;
    this.error.hidden = true;
    if (!this.root.hidden) this.render();
    else this.form.replaceChildren();
  }

  public validate(): boolean {
    for (const [index, npc] of (this.state.getRoom().npcs ?? []).entries()) {
      if (!this.enabled) {
        if (npc.options.some(o => o.topic || o.next || o.lines))
          return this.report('Wähle Weltformat 1.23.0, um die Gesprächsverzweigungen zu bearbeiten oder zu entfernen.');
        continue;
      }
      const options = npc.options;
      const topics = options.map(option => option.topic ?? 'start');
      for (const [i, option] of options.entries()) {
        const problem = optionProblem(option, topics);
        if (problem) {
          this.npcIndex = index;
          this.optionIndex = i;
          this.render();
          return this.report(problem);
        }
      }
    }
    this.error.hidden = true;
    return true;
  }

  private report(message: string): false {
    this.root.hidden = this.error.hidden = false;
    this.error.textContent = message;
    this.error.scrollIntoView({ block: 'nearest' });
    return false;
  }

  private render(): void {
    const npcs = this.state.getRoom().npcs ?? [];
    const npc = npcs[this.npcIndex];
    if (!npc) return;
    this.error.hidden = true;
    const next = document.createElement('div');
    const fields = new InteractionFields(next);
    fields.select('Gespräch mit', String(this.npcIndex), npcs.map((item, i) => [String(i), item.name] as const),
      value => { this.npcIndex = Number(value); this.optionIndex = 0; this.render(); });
    this.editOptions(fields, npc);
    updateInteractionForm(this.form, next);
  }

  private editOptions(fields: InteractionFields, npc: AuthoredNpc): void {
    const options = npc.options;
    const save = (next: readonly AuthoredDialogueOption[]) => {
      this.state.setDialogue(npc.id, next);
      this.changed();
      this.render();
    };
    const topics = new Set(['start', ...options.map(option => option.topic ?? 'start')]);
    this.root.querySelector('#dialogue-topics')!.replaceChildren(...Array.from(topics, id => new Option(id, id)));
    this.root.querySelector('#dialogue-destinations')!.replaceChildren(
      ...Array.from(topics, id => new Option(id, id)), new Option('Gespräch beenden', 'end'));
    fields.select('Frage auswählen', String(this.optionIndex), options.map((item, i) =>
      [String(i), `[${item.topic ?? 'start'}] ${item.text || item.id}${item.next ? ' → ' + item.next : ''}`] as const),
      value => { this.optionIndex = Number(value); this.render(); });
    const option = options[this.optionIndex]!;
    if (options.length < 64) fields.button('Frage hinzufügen', () => {
      const id = unusedId('frage', options.map(o => o.id.toLowerCase()));
      this.optionIndex = options.length;
      save([...options, { id, text: '', reply: '', topic: option.topic ?? null }]);
    });
    const change = (patch: Partial<AuthoredDialogueOption>) =>
      save(options.map(item => item === option ? { ...item, ...patch } : item));
    const group = fields.group('Gesprächsbeitrag');
    group.text('Frage-ID', option.id, id => change({ id }));
    const topic = group.text('Thema', option.topic ?? '', value => change({ topic: value || null }));
    topic.placeholder = 'start';
    topic.setAttribute('list', 'dialogue-topics');
    group.text('Fragetext', option.text, text => change({ text }));
    group.multiline('Standardantwort', option.reply, reply => change({ reply }));
    const target = group.text('Zielthema', option.next ?? '', next => change({ next: next || null }));
    target.placeholder = 'Im Thema bleiben';
    target.setAttribute('list', 'dialogue-destinations');
    editLines(group, npc.name, option.lines ?? [], lines => change({ lines: lines.length ? lines : null }));
    if (options.length > 2) fields.button('Frage löschen', () => {
      this.optionIndex = Math.min(this.optionIndex, options.length - 2);
      save(options.filter(item => item !== option));
    });
  }
}

function editLines(fields: InteractionFields, name: string, lines: readonly DialogueLine[],
  update: (lines: readonly DialogueLine[]) => void): void {
  lines.forEach((line, i) => {
    const number = i + 1;
    const group = fields.group(`Zusatzzeile ${number}`);
    const replace = (next: DialogueLine) => update(lines.map((item, j) => i === j ? next : item));
    group.select(`Sprecher ${number}`, line.speaker, [['player', 'Spieler'], ['npc', name]],
      value => replace({ ...line, speaker: value === 'npc' ? 'npc' : 'player' }));
    group.multiline(`Zeilentext ${number}`, line.text, text => replace({ ...line, text }));
    if (i > 0) group.button(`Zeile ${number} nach oben`, () => {
      const next = [...lines];
      next.splice(i - 1, 2, line, lines[i - 1]!);
      update(next);
    });
    group.button(`Zeile ${number} löschen`, () => update(lines.filter((_, j) => i !== j)));
  });
  if (lines.length < 8) fields.button('Zeile hinzufügen', () =>
    update([...lines, { speaker: lines.at(-1)?.speaker === 'player' ? 'npc' : 'player', text: '' }]));
}

function optionProblem(option: AuthoredDialogueOption, topics: string[]): string | null {
  const topic = option.topic ?? 'start';
  if (!/^[a-zA-Z0-9_-]{1,64}$/.test(topic) || topic === 'end')
    return 'Das Thema braucht 1 bis 64 Zeichen aus A–Z, a–z, 0–9, _ oder -. Der Name „end“ ist als Ziel reserviert.';
  if (!topics.includes('start')) return 'Mindestens eine Frage muss zum Einstiegsthema „start“ gehören.';
  if (topics.filter(t => t === topic).length > 8) return 'Ein Thema darf höchstens acht Fragen enthalten.';
  if (!option.text.trim() || option.text.length > 120) return 'Eine Frage braucht 1 bis 120 Zeichen.';
  if (!option.reply.trim() || option.reply.length > 400) return 'Eine Antwort braucht 1 bis 400 Zeichen.';
  if (option.next && option.next !== 'end' && !topics.includes(option.next))
    return `Das Zielthema „${option.next}“ fehlt. Lege dafür eine Frage an.`;
  if (option.lines?.some(line => !line.text.trim() || line.text.length > 400))
    return 'Jede Zusatzzeile braucht 1 bis 400 Zeichen.';
  return null;
}
