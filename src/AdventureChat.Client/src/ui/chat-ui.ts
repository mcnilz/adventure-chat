import type { ChatMessageDto } from '../types.js';

const CHAT_PLACEHOLDERS = {
  connected: 'Nachricht eingeben',
  connecting: 'Verbindung wird aufgebaut …',
  disconnected: 'Chatverbindung unterbrochen',
};

function isUnmodifiedKey(event: KeyboardEvent): boolean {
  return !event.defaultPrevented && !event.isComposing && event.keyCode !== 229 &&
    !event.altKey && !event.ctrlKey && !event.metaKey && !event.shiftKey;
}

export interface ChatUiElements {
  chatContainer: HTMLElement | null;
  chatMessages: HTMLElement | null;
  chatForm: HTMLFormElement | null;
  chatInput: HTMLInputElement | null;
  chatSend: HTMLButtonElement | null;
  actionText: HTMLElement | null;
}

export class ChatUiController {
  private readonly elements: ChatUiElements;
  private readonly catchUpButton: HTMLButtonElement | null;
  private hasNewMessages = false;

  public constructor(
    elements?: Partial<ChatUiElements>,
    private readonly onSendMessage?: (text: string) => Promise<{ success: boolean; error?: string | null }>
  ) {
    this.elements = {
      chatContainer: elements?.chatContainer ?? document.getElementById('chat-container'),
      chatMessages: elements?.chatMessages ?? document.getElementById('chat-messages'),
      chatForm: elements?.chatForm ?? (document.getElementById('chat-form') as HTMLFormElement | null),
      chatInput: elements?.chatInput ?? (document.getElementById('chat-input') as HTMLInputElement | null),
      chatSend: elements?.chatSend ?? (document.getElementById('chat-send') as HTMLButtonElement | null),
      actionText: elements?.actionText ?? document.getElementById('action-text'),
    };

    this.catchUpButton = this.setupHistory();
    this.setupListeners();
    this.setupKeyboardShortcuts();
  }

  public setConnectionStatus(status: 'connected' | 'connecting' | 'disconnected'): void {
    const isConnected = status === 'connected';
    if (this.elements.chatInput) {
      this.elements.chatInput.disabled = !isConnected;
      this.elements.chatInput.placeholder = CHAT_PLACEHOLDERS[status];
    }
    if (this.elements.chatSend) {
      this.elements.chatSend.disabled = !isConnected;
    }
  }

  public setActionText(text: string): void {
    if (this.elements.actionText && this.elements.actionText.textContent !== text) {
      this.elements.actionText.textContent = text;
    }
  }

  public appendChatMessage(msg: ChatMessageDto, localSessionId: string): void {
    if (!this.elements.chatMessages) return;

    const msgEl = document.createElement('div');
    msgEl.className = 'chat-message';

    const senderEl = document.createElement('span');
    senderEl.className = 'chat-sender';
    if (msg.sessionId === localSessionId) {
      senderEl.classList.add('local');
    }
    senderEl.textContent = `${msg.senderName}: `;

    const textEl = document.createElement('span');
    textEl.className = 'chat-text';
    // Use textContent exclusively to guarantee XSS protection
    textEl.textContent = msg.text;

    msgEl.appendChild(senderEl);
    msgEl.appendChild(textEl);
    this.appendToHistory(msgEl, msg.sessionId !== localSessionId);
  }

  public appendSystemMessage(text: string): void {
    if (!this.elements.chatMessages) return;

    const msgEl = document.createElement('div');
    msgEl.className = 'chat-system-message';
    msgEl.textContent = text;
    this.appendToHistory(msgEl, true);
  }

  public appendSystemError(errorMessage: string): void {
    if (!this.elements.chatMessages) return;

    const errorEl = document.createElement('div');
    errorEl.className = 'chat-system-error';
    errorEl.textContent = errorMessage;
    this.appendToHistory(errorEl, true);
  }

  private appendToHistory(entry: HTMLElement, isNewMessage: boolean): void {
    const history = this.elements.chatMessages;
    if (!history) return;

    const followEnd = this.isAtEnd(history);
    history.append(entry);
    if (followEnd) history.scrollTop = history.scrollHeight;
    if (!followEnd && isNewMessage) this.hasNewMessages = true;
    this.updateCatchUp(history);
  }

  private isAtEnd(history: HTMLElement): boolean {
    // scrollTop is fractional, while scrollHeight and clientHeight are rounded.
    return history.scrollHeight - history.clientHeight - history.scrollTop <= 1;
  }

  private updateCatchUp(history: HTMLElement): void {
    const atEnd = this.isAtEnd(history);
    if (atEnd) this.hasNewMessages = false;

    const button = this.catchUpButton;
    if (!button) return;
    if (atEnd && document.activeElement === button) history.focus({ preventScroll: true });
    const label = this.hasNewMessages ? 'Neue Nachrichten · Zum Ende' : 'Zum Ende';
    if (button.textContent !== label) button.textContent = label;
    button.hidden = atEnd;
  }

  private setupHistory(): HTMLButtonElement | null {
    const { chatContainer, chatMessages: history } = this.elements;
    if (!chatContainer || !history) return null;

    history.tabIndex = 0;
    history.setAttribute('role', 'region');
    history.setAttribute('aria-label', 'Chatverlauf');

    const button = document.createElement('button');
    button.type = 'button';
    button.id = 'chat-catch-up';
    button.setAttribute('aria-controls', history.id);
    button.textContent = 'Zum Ende';
    button.hidden = true;
    history.after(button);

    button.addEventListener('click', () => {
      history.scrollTop = history.scrollHeight;
      this.updateCatchUp(history);
    });
    history.addEventListener('scroll', () => this.updateCatchUp(history));
    new ResizeObserver(() => this.updateCatchUp(history)).observe(history);
    return button;
  }

  private setupKeyboardShortcuts(): void {
    const input = this.elements.chatInput;
    const canvas = document.getElementById('game-canvas');
    if (!input || !canvas) return;

    canvas.tabIndex = 0;
    document.addEventListener('keydown', event => {
      if (event.key !== 'Enter' || event.repeat || !isUnmodifiedKey(event) || input.disabled) return;
      if (event.target !== canvas && event.target !== document.body) return;
      if (canvas.closest('[hidden]') || document.querySelector('#npc-dialogue:not([hidden]), dialog[open]')) return;

      event.preventDefault();
      input.focus({ preventScroll: true });
    });
    input.addEventListener('keydown', event => {
      if (!isUnmodifiedKey(event)) return;
      if (event.key === 'Enter' && event.repeat) event.preventDefault();
      if (event.key !== 'Escape') return;

      event.preventDefault();
      canvas.focus({ preventScroll: true });
    });
  }

  private setupListeners(): void {
    // Prevent chat interactions from bubbling to canvas or triggering movement/shortcuts
    if (this.elements.chatContainer) {
      const stopEvent = (e: Event) => {
        e.stopPropagation();
      };
      this.elements.chatContainer.addEventListener('click', stopEvent);
      this.elements.chatContainer.addEventListener('mousedown', stopEvent);
      this.elements.chatContainer.addEventListener('pointerdown', stopEvent);
      this.elements.chatContainer.addEventListener('keydown', stopEvent);
      this.elements.chatContainer.addEventListener('keyup', stopEvent);
    }

    if (this.elements.chatForm && this.elements.chatInput) {
      this.elements.chatForm.addEventListener('submit', async (e) => {
        e.preventDefault();
        const input = this.elements.chatInput;
        if (!input) return;

        const rawText = input.value;
        if (!rawText || !rawText.trim()) return;

        const trimmed = rawText.trim();
        input.value = '';

        if (this.onSendMessage) {
          const result = await this.onSendMessage(trimmed);
          if (!result.success) {
            if (!input.value) input.value = rawText;
            this.appendSystemError(result.error || 'Nachricht konnte nicht gesendet werden.');
          }
        }
      });
    }
  }
}
