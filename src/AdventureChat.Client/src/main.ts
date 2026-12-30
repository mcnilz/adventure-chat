import { AdventureGame } from './game.js';
import { GameAudio } from './audio/game-audio.js';
import { PackageAudio } from './audio/package-audio.js';
import { referenceAudio } from './audio/reference-audio.js';
import { ChatUiController } from './ui/chat-ui.js';
import type { ChatMessageDto } from './types.js';
import { chooseWorld, loadWorlds, showStartupError } from './ui/world-picker.js';
import { GameViewport } from './ui/game-viewport.js';
import { VerbBar } from './ui/verb-bar.js';
import { InventoryPanel } from './ui/inventory.js';
import { DocumentReader } from './ui/document-reader.js';
import { GroupInvitation } from './ui/group-invitation.js';
import { saveSlot } from './state/solo-save.js';
import { NpcDialoguePanel } from './ui/npc-dialogue-panel.js';
import { NpcTourPanel } from './ui/npc-tour-panel.js';
import { npcActorId } from './state/npc-cast.js';
import { bindInteractionHintKey } from './input/interaction-hint-key.js';

declare global {
  interface Window {
    __ADVENTURE_GAME__?: AdventureGame;
  }
}

async function initialize(): Promise<void> {
  const container = document.getElementById('game-container')!;
  container.hidden = true;
  const worlds = await loadWorlds();
  const selection = worlds.length ? await chooseWorld(worlds) : undefined;
  const worldId = selection?.worldId;
  const catalog = selection?.catalog;
  const participant = selection?.participant;
  const canvas = document.getElementById('game-canvas') as HTMLCanvasElement | null;
  if (!canvas) {
    throw new Error('Canvas element #game-canvas not found');
  }

  const format = worlds.find(world => world.id === worldId)?.formatVersion;
  const [major = 0, minor = 0] = (format ?? '').split('.').map(Number);
  const legacyFallback = major < 1 || (major === 1 && minor < 17);
  container.classList.toggle('has-inventory', !legacyFallback);
  const game = new AdventureGame(canvas, undefined, participant?.name, worldId, participant?.characterId, catalog, legacyFallback,
    selection?.entry);
  const world = worlds.find(world => world.id === worldId);
  const packageAudio = world?.hasAudio ? new PackageAudio(path =>
    `/world-assets/${encodeURIComponent(world.id)}/audio/${path.slice('assets/audio/'.length)}`) : undefined;
  const score = packageAudio ? undefined : referenceAudio(world);
  const audio = score && new GameAudio(score);
  const reader = new DocumentReader();
  let invitation: GroupInvitation | undefined;
  let soloSave: HTMLButtonElement | undefined;
  game.onStopped = () => {
    reader.close();
    invitation?.dispose();
    audio?.dispose();
    packageAudio?.dispose();
  };
  if (audio) game.onLocalMotion = (foot, moved, seconds) => audio.advance(foot, moved, seconds);
  game.onObjectActionConfirmed = action => audio?.action(action);
  game.onActionSound = (object, action) => packageAudio?.confirmed(object, action);
  window.__ADVENTURE_GAME__ = game;

  const chatUi = new ChatUiController(
    {},
    async (text: string) => {
      const result = await game.sendChatMessage(text);
      return { success: result.success, error: result.error };
    }
  );
  const verbBar = new VerbBar(canvas, verb => game.chooseVerb(verb), !legacyFallback);
  if (!legacyFallback) document.getElementById('action-bar')!.title += ' Rechtsklick führt das türkis unterstrichene Verb aus.';
  const inventory = new InventoryPanel(game);
  game.onObjectsChanged = () => {
    reader.inventory(game.state.inventory);
    inventory.update();
  };
  game.onInventorySelectionChanged = () => inventory.update();
  game.onVerbSelected = verb => verbBar.setSelected(verb);
  game.inputHandler.onDefaultVerbChanged = verb => verbBar.setDefault(verb);
  const dialogue = new NpcDialoguePanel(
    canvas,
    {
      verbs: document.getElementById('verb-bar')!,
      returnFocus: document.querySelector<HTMLElement>('#verb-bar button[data-verb="talk"]')!,
      onModeChanged: npcName => {
        if (npcName) chatUi.setActionText(`Spreche mit ${npcName}`);
        else {
          game.closeNpcDialogue();
          game.inputHandler.updateVerb();
        }
      }
    },
    (bubble, npcId) => game.renderer.setDialogueBubble(npcId ? npcActorId(npcId) : game.character.id, bubble)
  );
  game.onDialogueClosed = () => dialogue.close();

  game.onChatMessage = (msg: ChatMessageDto) => {
    chatUi.appendChatMessage(msg, game.sessionId);
  };

  const roomLabel = document.getElementById('game-room')!;
  game.onRoomChanged = (room) => {
    reader.close();
    inventory.update();
    audio?.enter(room.id);
    packageAudio?.enter(room.audio);
    roomLabel.textContent = room.name;
    roomLabel.title = room.name;
    chatUi.appendSystemMessage(`Raum gewechselt: ${room.name}`);
  };

  const actionFeedback = document.getElementById('action-feedback');
  game.onActionFeedback = text => {
    if (actionFeedback) actionFeedback.textContent = text;
  };
  const tour = new NpcTourPanel(() => game.networkClient.cancelNpcTour(), text => game.onActionFeedback?.(text));
  let started = false;
  const hints = bindInteractionHintKey(canvas,
    () => started && game.connectionStatus === 'connected' && !dialogue.isOpen && !tour.active && !reader.isOpen,
    visible => game.renderer.setInteractionHintsVisible(visible));
  game.onRead = (title, content, itemId) => {
    hints.clear();
    reader.open(title, content, itemId);
  };
  game.onDialogueOpened = (npc, options, choose) => {
    hints.clear();
    dialogue.open(npc, options, choose);
  };
  game.onConnectionStatusChanged = status => {
    if (soloSave) soloSave.disabled = status !== 'connected';
    if (status !== 'connected') reader.close();
    chatUi.setConnectionStatus(status);
    if (status !== 'connected') hints.clear();
  };
  game.onActionChanged = text => {
    if (!dialogue.isOpen && !tour.active) chatUi.setActionText(text);
  };
  game.onTourStatus = status => {
    const modeChanged = tour.active !== status.active;
    if (status.active) hints.clear();
    tour.show(status);
    if (modeChanged && status.active) chatUi.setActionText('Führung läuft');
    if (modeChanged && !status.active) game.inputHandler.updateVerb();
  };

  chatUi.setConnectionStatus(game.connectionStatus);

  game.onWorldUnavailable = message => {
    audio?.dispose();
    packageAudio?.dispose();
    sessionStorage.setItem('world-selection-error', message);
    location.reload();
  };
  if (worldId) {
    const leave = document.createElement('button');
    leave.id = 'world-leave';
    leave.textContent = 'Zur Weltwahl';
    leave.addEventListener('click', async () => {
      leave.disabled = true;
      audio?.dispose();
      packageAudio?.dispose();
      try { await game.networkClient.leaveWorld(); }
      finally { location.reload(); }
    });
    const toolbar = document.getElementById('game-toolbar')!;
    toolbar.prepend(leave);
    if (selection?.entry.playMode === 'solo') {
      const save = document.createElement('button');
      soloSave = save;
      save.disabled = true;
      save.id = 'solo-save';
      save.textContent = 'Speichern';
      save.title = 'Solospiel in diesem Browser speichern';
      save.onclick = async () => {
        save.disabled = leave.disabled = true;
        const status = await saveSlot(worldId, game.character.characterId ?? null, () => game.networkClient.saveSolo());
        game.onActionFeedback?.(status);
        leave.disabled = false;
        save.disabled = game.connectionStatus !== 'connected';
      };
      leave.after(save);
    }
    if (selection?.entry.playMode === 'group') {
      invitation = new GroupInvitation(leave);
      game.onGroupJoined = code => invitation?.joined(code);
    }
  }
  container.hidden = false;
  const viewport = new GameViewport(
    document.getElementById('app')!, container,
    document.getElementById('game-scale') as HTMLButtonElement
  );
  document.getElementById('game-scale')!.addEventListener('click', () => audio?.uiFeedback());
  try { await game.start(); started = true; }
  catch (error) {
    hints.dispose();
    viewport.dispose();
    game.stop();
    container.hidden = true;
    if (invitation || (selection?.entry.playMode === 'solo' && selection.entry.savedGame !== undefined))
      game.onWorldUnavailable(error instanceof Error ? error.message : String(error));
    else showStartupError(error);
    return;
  }

  console.log('Adventure Chat game initialized with modular architecture.');
}

if (document.readyState === 'loading') {
  document.addEventListener('DOMContentLoaded', () => { void initialize().catch(showStartupError); });
} else {
  void initialize().catch(showStartupError);
}
