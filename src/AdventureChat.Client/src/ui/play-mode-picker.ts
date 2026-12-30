import { savedRun } from '../state/solo-run.js';
import { readSlot } from '../state/solo-save.js';
import type { PlayEntry } from '../types.js';
import type { WorldSummary } from './world-picker.js';

function labelFor(control: HTMLElement, id: string, text: string): HTMLLabelElement {
  const label = document.createElement('label');
  label.htmlFor = control.id = id;
  label.textContent = text;
  return label;
}

export class PlayModePicker {
  private readonly mode = document.createElement('select');
  private readonly modeLabel = labelFor(this.mode, 'play-mode', 'Spielmodus');
  private readonly solo = document.createElement('select');
  private readonly soloLabel = labelFor(this.solo, 'solo-entry', 'Solospiel');
  private readonly group = document.createElement('select');
  private readonly groupLabel = labelFor(this.group, 'group-entry', 'Gruppenpartie');
  private readonly code = document.createElement('input');
  private readonly codeLabel = labelFor(this.code, 'invitation-code', 'Einladungscode');
  public readonly fields = [this.modeLabel, this.mode, this.soloLabel, this.solo,
    this.groupLabel, this.group, this.codeLabel, this.code];

  private slot: ReturnType<typeof readSlot>;

  public constructor(private readonly lockCharacter: (id: string | null) => void) {
    this.group.append(new Option('Neue Gruppe gründen', 'new'), new Option('Mit Code beitreten', 'join'));
    this.code.autocomplete = 'off';
    this.code.spellcheck = false;
    this.code.oninput = () => this.code.setCustomValidity('');
    this.mode.onchange = this.group.onchange = this.solo.onchange = () => this.update();
    this.showWorld(undefined);
  }

  public showWorld(world: WorldSummary | undefined): void {
    const enabled = world?.playMode === 'solo' || world?.playMode === 'shared';
    this.modeLabel.hidden = this.mode.hidden = !enabled;
    this.mode.replaceChildren(new Option('Solo', 'solo'), new Option('Gemeinsam', 'shared'));
    if (enabled && (world.formatVersion === '1.22.0' || world.formatVersion === '1.23.0' || world.formatVersion === '1.24.0' || world.formatVersion === '1.25.0'))
      this.mode.add(new Option('Eigene Gruppe', 'group'));
    this.mode.value = world?.playMode ?? '';
    this.solo.replaceChildren();
    this.slot = enabled ? readSlot(world.id) : undefined;
    if (enabled && savedRun(world.id)) this.solo.add(new Option('Laufendes Spiel fortsetzen', 'resume'));
    if (this.slot) {
      const time = new Date(this.slot.savedAt).toLocaleString('de-DE', { dateStyle: 'short', timeStyle: 'short' });
      this.solo.add(new Option(this.slot.savedGame ? 'Spielstand laden · ' + time : 'Spielstand beschädigt', 'load'));
    }
    this.solo.add(new Option('Neues Spiel', 'new'));
    this.group.value = 'new';
    this.update();
  }

  private update(): void {
    this.soloLabel.hidden = this.solo.hidden = this.mode.value !== 'solo';
    this.lockCharacter(!this.solo.hidden && this.solo.value === 'load' ? this.slot?.characterId ?? null : null);
    this.groupLabel.hidden = this.group.hidden = this.mode.value !== 'group';
    this.codeLabel.hidden = this.code.hidden = this.group.hidden || this.group.value !== 'join';
    if (this.code.hidden) this.code.value = '';
    this.code.setCustomValidity('');
  }

  public selection(worldId: string): PlayEntry | undefined {
    if (this.mode.hidden) return { playMode: null };
    if (this.mode.value === 'solo' && this.solo.value === 'load')
      return { playMode: 'solo', savedGame: this.slot?.savedGame ?? '' };
    if (this.mode.value === 'solo')
      return { playMode: 'solo', ...(this.solo.value === 'resume' && savedRun(worldId)) };
    if (this.mode.value === 'shared') return { playMode: 'shared' };
    if (this.mode.value !== 'group') return undefined;
    if (this.group.value === 'new') return { playMode: 'group' };
    const invitationCode = this.code.value.trim();
    if (invitationCode) return { playMode: 'group', invitationCode };
    this.code.setCustomValidity('Bitte den Einladungscode eingeben.');
    this.code.reportValidity();
    return undefined;
  }
}
