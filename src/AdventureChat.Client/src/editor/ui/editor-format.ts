import { EditorApi, type PlayMode } from '../core/editor-api.js';

const PLAY_MODE_FORMAT = '1.18.0';
const DISCOVERY_FORMAT = '1.19.0';
const REQUIREMENT_FORMAT = '1.20.0';
const DOCUMENT_FORMAT = '1.21.0';
const GROUP_FORMAT = '1.22.0';
const TOPICS_FORMAT = '1.23.0';
const FRAMES_FORMAT = '1.24.0';
const AUDIO_FORMAT = '1.25.0';
const UPGRADE_FORMATS = ['1.8.0', '1.9.0', '1.10.0', '1.11.0', '1.12.0', '1.13.0', '1.14.0', '1.15.0', '1.16.0', '1.17.0',
  PLAY_MODE_FORMAT, DISCOVERY_FORMAT, REQUIREMENT_FORMAT, DOCUMENT_FORMAT, GROUP_FORMAT, TOPICS_FORMAT, FRAMES_FORMAT,
  AUDIO_FORMAT];

export class EditorFormat {
  private readonly selector = document.querySelector<HTMLSelectElement>('#world-format')!;
  private readonly playModeSelector = document.querySelector<HTMLSelectElement>('#world-play-mode')!;
  private readonly hint = document.querySelector('#world-format-change')!;
  private version: string | null = null;
  private playMode: PlayMode | null = null;
  private saving = false;

  public constructor(onChange: () => void) {
    const update = () => { this.showChange(); onChange(); };
    this.selector.onchange = update;
    this.playModeSelector.onchange = update;
  }

  public async init(): Promise<void> {
    const { formatVersion, playMode } = await EditorApi.status();
    this.showSettings(formatVersion ?? null, playMode ?? null);
  }

  public showSettings(version: string | null, playMode: PlayMode | null): void {
    this.version = version;
    this.playMode = playMode;
    this.selector.replaceChildren(new Option(version ?? 'Legacy', version ?? ''));
    for (const target of UPGRADE_FORMATS) {
      if (version && target.localeCompare(version, 'en', { numeric: true }) > 0) this.selector.add(new Option(target, target));
    }
    this.resetSelection();
  }

  public upgradeFrom(): string | undefined {
    return this.version && this.version !== this.selector.value ? this.version : undefined;
  }

  public supportsInventory(): boolean { return this.supports('1.17.0'); }
  public supportsDiscoveries(): boolean { return this.supports(DISCOVERY_FORMAT); }
  public supportsRequirements(): boolean { return this.supports(REQUIREMENT_FORMAT); }
  public supportsDocuments(): boolean { return this.supports(DOCUMENT_FORMAT); }
  public supportsTopics(): boolean { return this.supports(TOPICS_FORMAT); }
  public supportsFrames(): boolean { return this.supports(FRAMES_FORMAT); }
  public supportsAudio(): boolean { return this.supports(AUDIO_FORMAT); }

  public playModeChange(): PlayMode | '' | undefined {
    if (!this.supports(PLAY_MODE_FORMAT)) return undefined;
    const value = this.playModeSelector.value as PlayMode | '';
    return value !== (this.playMode ?? '') ? value : undefined;
  }

  public targetVersion(): string | undefined {
    return this.upgradeFrom() ? this.selector.value : undefined;
  }

  public setSaving(saving: boolean): void {
    this.saving = saving;
    this.showChange();
  }

  public resetSelection(): void {
    this.selector.value = this.version ?? '';
    this.playModeSelector.value = this.playMode ?? '';
    this.showChange();
  }

  private supports(version: string): boolean {
    return this.selector.value.localeCompare(version, 'en', { numeric: true }) >= 0;
  }

  private showChange(): void {
    const supportsPlayMode = this.supports(PLAY_MODE_FORMAT);
    this.selector.disabled = this.saving || this.selector.options.length < 2;
    this.playModeSelector.disabled = this.saving || !supportsPlayMode;
    if (!supportsPlayMode) this.playModeSelector.value = '';
    const from = this.upgradeFrom();
    const changes: string[] = [];
    if (from) changes.push(`Beim Speichern wird das Weltformat von ${from} auf ${this.selector.value} geändert.`);
    if (this.playModeChange() !== undefined) changes.push('Der Spieleinstieg wird mit dem Raum gespeichert.');
    if (this.supports(GROUP_FORMAT) && this.playModeSelector.value)
      changes.push('Zusätzlich können Spieler eigene Gruppen per Einladungscode bilden.');
    this.hint.textContent = changes.join(' ');
  }
}
