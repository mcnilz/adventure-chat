export class GroupInvitation {
  private readonly trigger = document.createElement('button');
  private readonly dialog = document.createElement('dialog');
  private readonly code = document.createElement('input');

  public constructor(leave: HTMLButtonElement) {
    this.trigger.id = 'group-invite';
    this.trigger.textContent = 'Einladen';
    this.trigger.setAttribute('aria-haspopup', 'dialog');
    this.trigger.hidden = true;
    leave.after(this.trigger);

    this.dialog.id = 'group-invitation';
    this.dialog.setAttribute('aria-labelledby', 'group-title');
    this.dialog.onkeydown = event => event.stopPropagation();
    const title = document.createElement('h2');
    title.id = 'group-title';
    title.textContent = 'Deine Gruppe';
    const instructions = document.createElement('p');
    instructions.textContent = 'Wer den Code hat, kann in dieser Welt „Eigene Gruppe“ und „Mit Code beitreten“ wählen.';
    this.code.id = 'group-code';
    this.code.readOnly = true;
    this.code.setAttribute('aria-label', 'Einladungscode');
    this.code.onclick = () => this.code.select();
    const note = document.createElement('p');
    note.textContent = 'Bewahre den Code für den Wiedereintritt auf. Nach 30 Minuten ohne Mitglieder endet die Partie.';
    const close = document.createElement('button');
    close.id = 'group-close';
    close.textContent = 'Schließen';
    close.onclick = () => this.dialog.close();
    const copy = document.createElement('button');
    copy.textContent = 'Code kopieren';
    const status = document.createElement('p');
    status.setAttribute('role', 'status');
    copy.onclick = async () => {
      try {
        await navigator.clipboard.writeText(this.code.value);
        status.textContent = 'Einladungscode kopiert.';
      } catch {
        this.code.select();
        status.textContent = 'Bitte den markierten Code manuell kopieren.';
      }
    };
    this.dialog.append(title, instructions, this.code, copy, close, status, note);
    this.trigger.onclick = () => {
      status.textContent = '';
      this.dialog.showModal();
      this.code.select();
    };
    document.body.append(this.dialog);
  }

  public joined(code: string): void {
    this.code.value = code;
    this.trigger.hidden = false;
  }

  public dispose(): void {
    this.dialog.close();
    this.dialog.remove();
    this.trigger.remove();
  }
}
