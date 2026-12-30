import { SPEECH_BUBBLE_DURATION } from '../constants.js';
import type { RoomNetworkClient } from '../network/room-client.js';
import type { RoomRenderer } from '../rendering/renderer.js';
import type { RoomState } from '../state/room-state.js';
import type { DialogueOption, InteractionVerb, NpcPresence, ReadingDocument } from '../types.js';
import { InputHandler } from './input-handler.js';
import { NpcDialogueFlow, type ChooseDialogueOption } from './npc-dialogue-flow.js';
import { targetsAt } from './interaction-hit.js';
import { actionForVerb, giftTarget } from './object-action.js';
import { ObjectActionFlow, type ConfirmedAction } from './object-action-flow.js';
import { nearestUsePoints, objectUsePoints } from './object-use-points.js';
import { describeObservation } from './observation.js';
import { detailReply } from './room-detail.js';
import type { PlayerNavigation } from './player-navigation.js';

export interface InteractionEvents {
  onRead?: (title: string, content: ReadingDocument, itemId?: string) => void;
  onObjectActionConfirmed?: (action: ConfirmedAction) => void;
  onActionChanged?: (actionText: string) => void;
  onActionFeedback?: (text: string) => void;
  onVerbSelected?: (verb: InteractionVerb) => void;
  onInventorySelectionChanged?: () => void;
  onDialogueOpened?: (npc: NpcPresence, options: readonly DialogueOption[], choose: ChooseDialogueOption) => void;
  onDialogueClosed?: () => void;
}

interface InteractionContext {
  state: RoomState;
  renderer: RoomRenderer;
  network: RoomNetworkClient;
  navigation: PlayerNavigation;
  tourActive: () => boolean;
  changingRoom: () => boolean;
  legacyActionFallback: boolean;
}

/** Coordinates the selected verb, pending approach and conversation for one player. */
export class PlayerInteractions {
  public readonly inputHandler: InputHandler;
  private verb: InteractionVerb = 'walk';
  private selectedItem: string | undefined;
  private approach: { verb: InteractionVerb; objectId: string; actionId: string; state: string | undefined } | null = null;
  private readonly objectActionFlow: ObjectActionFlow;
  private readonly dialogueFlow: NpcDialogueFlow;
  private objectWalkToken = 0;

  public constructor(
    canvas: HTMLCanvasElement,
    private readonly context: InteractionContext,
    private readonly events: InteractionEvents,
  ) {
    const { state, renderer, navigation, network } = context;
    this.objectActionFlow = new ObjectActionFlow(
      () => ({ roomId: state.room.id, position: state.character.position, idle: state.character.state === 'idle',
        revision: state.objectRevision, stateOf: id => state.objectStates.get(id) }),
      point => navigation.setTarget(point),
      (room, object, action, revision, approach, useItem) => {
        this.approach = approach ? { verb: this.verb, objectId: object, actionId: action, state: state.objectStates.get(object) } : null;
        return network.requestObjectAction(room, object, action, revision, approach, useItem);
      },
      (error, pending, resultName, confirmed) => {
        if (confirmed) this.events.onObjectActionConfirmed?.(confirmed);
        if (error) this.speakLocally(error);
        else if (resultName && !state.character.speechBubble?.spoken) this.speakLocally(resultName, true);
        this.selectVerb('walk');
        this.events.onActionFeedback?.(error ?? (pending ? '' : 'Aktion ausgeführt.'));
      },
      animation => renderer.prepareActorAnimation(animation, state.character.characterId),
      true
    );

    this.dialogueFlow = new NpcDialogueFlow(
      () => ({ roomId: state.room.id, position: state.character.position,
        idle: state.character.state === 'idle', changingRoom: context.changingRoom() }),
      point => navigation.setTarget(point),
      (...request) => network.requestNpcDialogue(...request),
      (npc, options, choose) => {
        this.selectVerb('walk');
        this.events.onDialogueOpened?.(npc, options, choose);
      },
      text => this.reportDialogueError(text),
      id => { void network.endNpcDialogue(id); }
    );

    this.inputHandler = new InputHandler(
      canvas,
      {
        canInteract: () => !this.context.tourActive(),
        onHoverExitChanged: (exit, actionText) => {
          renderer.setHoveredExit(exit);
          this.events.onActionChanged?.(actionText);
        },
        onNavigateToExit: (exit, immediate) => navigation.toExit(exit, immediate),
        onNavigateToPoint: point => navigation.toPoint(point),
        onNavigateToObject: async object => {
          state.pendingExit = null;
          const token = this.objectWalkToken;
          for (const point of nearestUsePoints(objectUsePoints(object), state.character.position)) {
            const result = await navigation.setTarget(point);
            if (token !== this.objectWalkToken || result.accepted) return;
          }
          this.speakLocally('Der Weg zum Objekt ist nicht erreichbar.');
          this.selectVerb('walk');
        },
        onToggleDebug: () => {
          renderer.toggleDebugOverlay();
        },
        onObjectAction: async object => {
          const roomId = state.room.id, expectedState = state.objectStates.get(object.id);
          const actionId = actionForVerb(object, expectedState, this.verb, this.selectedItem, context.legacyActionFallback);
          state.pendingExit = null;
          if (this.approach && (this.approach.actionId !== actionId || this.approach.state !== expectedState)) this.cancelObjectApproach();
          await this.objectActionFlow.start(roomId, object, actionId, expectedState, this.selectedItem);
        },
        onUnavailableTarget: () => {
          this.cancelObjectApproach();
          this.speakLocally('Das geht nicht.');
          this.selectVerb('walk');
          this.events.onActionFeedback?.('Das geht nicht.');
        },
        onCanvasAction: (objectId, leavingRoom) => {
          if (state.character.speechBubble?.observation) state.character.speechBubble = null;
          if (this.approach && (this.verb === 'walk' || this.approach.objectId !== objectId)) this.cancelObjectApproach();
          this.objectWalkToken++;
          this.objectActionFlow.cancel();
          const interruptedDialogue = this.cancelDialogue();
          this.events.onActionFeedback?.(interruptedDialogue && leavingRoom
            ? 'Gespräch abgebrochen. Du hast einen Ausgang gewählt.' : '');
        },
        onTalk: npc => {
          state.pendingExit = null;
          this.selectVerb('walk');
          return this.dialogueFlow.start(npc);
        },
        onGive: async npc => {
          const item = this.selectedItem;
          const gift = item && giftTarget(state.room.objects ?? [], id => state.objectStates.get(id), npc, item);
          if (!item || !gift) {
            this.selectVerb('walk');
            this.objectFeedback(item ? `${npc.name} braucht das nicht.` : 'Wähle zuerst einen Gegenstand aus.');
            return;
          }
          state.pendingExit = null;
          const object = gift.object;
          await this.objectActionFlow.start(state.room.id, object, gift.actionId, state.objectStates.get(object.id), item);
        },
        onLook: async target => {
          this.selectVerb('walk');
          const discovery = target?.kind === 'detail' && target.detail.discovery;
          const token = this.objectWalkToken;
          const message = discovery
            ? await network.examineDetail(state.room.id, discovery.id)
            : describeObservation(target, id => state.objectStates.get(id));
          if (token !== this.objectWalkToken) return;
          this.speakLocally(message, true);
          if (target?.kind === 'detail' && target.detail.document) {
            this.events.onRead?.(target.detail.name, target.detail.document);
          }
        },
        onDetail: (detail, verb) => {
          const message = detailReply(detail, verb, this.selectedItem);
          this.selectVerb('walk');
          this.speakLocally(message);
          this.events.onActionFeedback?.(message);
        },
      },
      {
        room: () => state.room,
        playerPosition: () => state.character.position,
        cameraOffset: () => renderer.camera.offset,
        verb: () => this.verb,
        selectedItem: () => this.selectedItem,
        selectedItemName: () => this.selectedItem && state.inventory.find(item => item.id === this.selectedItem)?.name,
        legacyActionFallback: () => context.legacyActionFallback,
        targetsAt: point => targetsAt(state.room, state.npcCast, point, renderer.objectAt(point)),
        objectState: id => state.objectStates.get(id),
      }
    );
  }

  public selectVerb(verb: InteractionVerb, item?: string): void {
    this.objectWalkToken++;
    this.objectActionFlow.cancel();
    const selectionChanged = item !== this.selectedItem;
    this.selectedItem = item;
    this.verb = verb;
    this.events.onActionFeedback?.('');
    this.events.onVerbSelected?.(verb);
    if (selectionChanged) this.events.onInventorySelectionChanged?.();
    this.inputHandler.updateVerb();
  }

  public chooseItem(id: string, inspect = false): void {
    if (this.context.tourActive()) return;
    const item = this.context.state.inventory.find(candidate => candidate.id === id);
    if (!item) return;
    this.cancelObjectApproach();
    this.cancelDialogue();
    if (inspect || this.verb === 'look') {
      this.selectVerb('walk');
      this.speakLocally(item.description, true);
      this.events.onActionFeedback?.(item.description);
      if (item.document) this.events.onRead?.(item.name, item.document, item.id);
      return;
    }
    this.selectVerb(this.verb === 'give' ? 'give' : 'use', id);
  }

  public get selectedInventoryItem(): string | undefined { return this.selectedItem; }

  public reconcileInventory(): void {
    if (this.selectedItem && !this.objectActionFlow.awaitingResult &&
      !this.context.state.inventory.some(item => item.id === this.selectedItem)) {
      this.selectVerb('walk');
      this.events.onActionFeedback?.('Der Gegenstand ist nicht mehr im Inventar.');
    }
  }

  public chooseVerb(verb: InteractionVerb): void {
    if (this.context.tourActive()) return;
    if (!this.context.legacyActionFallback && verb === this.verb && !this.approach && !this.objectActionFlow.hasPending) verb = 'walk';
    const selected = verb === 'give' ? this.selectedItem : undefined;
    const interruptedDialogue = this.cancelDialogue();
    if (this.approach && this.approach.verb !== verb) this.cancelObjectApproach();
    this.selectVerb(verb, selected);
    if (interruptedDialogue) this.events.onActionFeedback?.('Gespräch abgebrochen.');
  }

  private reportDialogueError(text: string): void {
    this.selectVerb('walk');
    this.speakLocally(text);
    this.events.onActionFeedback?.(text);
  }

  private cancelObjectApproach(): void {
    if (!this.approach) return;
    this.approach = null;
    void this.context.network.cancelObjectApproach();
  }

  private speakLocally(text: string, observation = false): void {
    this.context.state.character.speechBubble = {
      text, observation, spoken: observation, startTime: performance.now(), duration: SPEECH_BUBBLE_DURATION
    };
  }

  public closeNpcDialogue(): void { this.dialogueFlow.close(); }

  public cancelDialogue(): boolean {
    const interrupted = this.dialogueFlow.cancel();
    this.events.onDialogueClosed?.();
    return interrupted;
  }

  public roomChanged(): void {
    if (this.selectedItem) this.selectVerb('walk');
    this.approach = null;
    this.objectWalkToken++;
    this.objectActionFlow.cancel();
    if (this.cancelDialogue()) this.reportDialogueError('Das Gespräch wurde durch den Raumwechsel abgebrochen.');
  }

  public navigationStopped(): void {
    const interrupted = this.dialogueFlow.cancel();
    this.selectVerb('walk');
    if (interrupted) this.events.onActionFeedback?.('Der Weg zur Figur ist jetzt versperrt.');
  }

  public disconnected(): void {
    if (this.cancelDialogue()) this.reportDialogueError('Die Verbindung wurde unterbrochen.');
    if (this.objectActionFlow.cancel()) {
      this.speakLocally('Die Verbindung wurde unterbrochen.');
      this.selectVerb('walk');
    }
  }

  public objectFeedback(message: string): void {
    this.speakLocally(message);
    this.events.onActionFeedback?.(message);
  }

  public heldPoseStarted(): void {
    if (!this.approach) return;
    const { objectId, actionId } = this.approach;
    this.approach = null;
    const target = this.context.state.objectStates.get(objectId);
    if (target) this.events.onObjectActionConfirmed?.({ objectId, actionId, targetState: target });
  }

  public stop(): void {
    this.objectActionFlow.cancel();
    this.cancelDialogue();
  }

  public update(): void {
    this.objectActionFlow.update();
    this.dialogueFlow.update();
  }
}
