import { actorHeightAt } from './depth-scale.js';
import { ObjectRenderer, compareObjectDepth } from './object-renderer.js';
import { HorizontalCamera, resizeCanvas, viewSize } from './camera.js';
import { CLICK_MARKER_DURATION } from '../constants.js';
import type { Character, ObjectActorAnimation, ObjectMovement, Point, RenderedRoom, RoomExit, RoomObject, SpeechBubble } from '../types.js';
import { CharacterRenderer, type ReactionFrame } from './character-renderer.js';
import { OverlayRenderer, type ClickMarker } from './overlay-renderer.js';
import { SpeechBubbleRenderer, type SpeechLayout } from './speech-bubble-renderer.js';
import { bubbleIsActive } from '../state/speech-bubbles.js';
import { continueObjectMovements, frameIndexAt, objectAtTime } from '../simulation/object-movement.js';
import { drawExitSigns } from './exit-signs.js';
import { drawInteractionHints } from './interaction-hints.js';

export { type ClickMarker } from './overlay-renderer.js';

export class RoomRenderer {
  private readonly objects = new ObjectRenderer();
  private readonly reactions = new Map<string, ObjectMovement>();
  private readonly interrupted = new WeakMap<Character, number>();
  private readonly ctx: CanvasRenderingContext2D;
  private readonly backgroundImage: HTMLImageElement;
  private readonly characterRenderer: CharacterRenderer;
  private readonly speechBubbleRenderer: SpeechBubbleRenderer;
  private readonly overlayRenderer: OverlayRenderer;

  public readonly camera = new HorizontalCamera();
  private cameraInitialized = false;
  private backgroundLoaded = false;
  private clickMarkers: ClickMarker[] = [];
  private hoveredExit: RoomExit | null = null;
  private interactionHintsVisible = false;
  private dialogueBubble: { speakerId: string; bubble: SpeechBubble; layout: SpeechLayout | null } | null = null;
  public showDebugOverlay = false;

  public constructor(
    private readonly canvas: HTMLCanvasElement,
    private room: RenderedRoom,
    private readonly imageUrl = (path: string) => path
  ) {
    const context = this.canvas.getContext('2d');
    if (!context) {
      throw new Error('Canvas 2D context is not supported');
    }
    this.ctx = context;
    this.ctx.imageSmoothingEnabled = false;

    this.characterRenderer = new CharacterRenderer();
    this.prepareRoomAnimations(room);
    this.speechBubbleRenderer = new SpeechBubbleRenderer();
    this.overlayRenderer = new OverlayRenderer();

    this.backgroundImage = new Image();
    this.backgroundImage.src = this.room.backgroundUrl;
    this.backgroundImage.onload = () => {
      this.backgroundLoaded = true;
    };
  }

  public setHoveredExit(exit: RoomExit | null): void {
    this.hoveredExit = exit;
  }

  public setInteractionHintsVisible(visible: boolean): void {
    this.interactionHintsVisible = visible;
  }

  public setRoom(newRoom: RenderedRoom): void {
    this.room = newRoom;
    this.hoveredExit = null;
    this.dialogueBubble = null;
    this.prepareRoomAnimations(newRoom);
    this.cameraInitialized = false;
    if (!this.backgroundImage.src.endsWith(newRoom.backgroundUrl)) {
      this.backgroundLoaded = false;
      this.backgroundImage.src = newRoom.backgroundUrl;
    }
  }

  private prepareRoomAnimations(room: RenderedRoom): void {
    this.updateReactions(room);
    for (const object of room.objects ?? []) {
      for (const action of object.interaction?.actions ?? [])
        for (const path of Object.values(action.actorAnimation?.sprites ?? {}))
          this.characterRenderer.preload(this.imageUrl(path));
      for (const transition of object.interaction?.transitions ?? []) {
        if (!transition.frames) continue;
        for (const frame of transition.frames) this.objects.preload(this.imageUrl(frame.image));
        for (const path of Object.values(transition.sprites ?? {})) this.characterRenderer.preload(this.imageUrl(path));
        const target = object.interaction?.states.find(state => state.id === transition.to);
        if (target) this.objects.preload(this.imageUrl(target.image));
      }
    }
  }

  private updateReactions(room: RenderedRoom): void {
    this.reactions.clear();
    for (const { movement } of room.objects ?? []) {
      if (!movement?.actorId || !movement.sequence?.sprites) continue;
      const previous = this.reactions.get(movement.actorId);
      if (!previous || previous.startedAtMs < movement.startedAtMs)
        this.reactions.set(movement.actorId, movement);
    }
  }

  private reactionFor(character: Character, now: number): ReactionFrame | undefined {
    const movement = this.reactions.get(character.id);
    if (!movement || movement.startedAtMs <= (this.interrupted.get(character) ?? -1)) return;
    if (character.state === 'walk' || character.actorAnimation) {
      this.interrupted.set(character, movement.startedAtMs);
      return;
    }
    const id = character.characterId ?? character.appearance?.id;
    const path = id && movement.sequence?.sprites?.[id];
    const index = frameIndexAt(movement, now);
    return path && index !== undefined ? { image: this.imageUrl(path), index } : undefined;
  }

  public async prepareActorAnimation(animation: ObjectActorAnimation, characterId: string | null | undefined): Promise<void> {
    const path = characterId && animation.sprites?.[characterId];
    if (path) await this.characterRenderer.prepare(this.imageUrl(path));
  }

  public setObjects(objects: ReadonlyArray<RoomObject>): void {
    this.room = { ...this.room, objects };
  }

  public updateRoomState(room: RenderedRoom): void {
    this.room = room.objects
      ? { ...room, objects: continueObjectMovements(room.objects, this.room.objects ?? []) }
      : room;
    this.updateReactions(this.room);
    this.hoveredExit = null;
  }

  public objectAt(point: Point): RoomObject | undefined {
    return this.objectsAtTime(performance.now()).reverse()
      .find(object => this.objects.containsVisiblePixel(object, point));
  }

  public setDialogueBubble(speakerId: string, bubble: SpeechBubble | null, hasDomFallback = true): boolean {
    const { width, height } = viewSize(this.room);
    const layout = bubble && this.speechBubbleRenderer.prepareDialogue(this.ctx, bubble.text, width, height);
    this.dialogueBubble = bubble && (layout || hasDomFallback) ? { speakerId, bubble, layout } : null;
    return !bubble || !!layout;
  }

  private objectsAtTime(now: number): RoomObject[] {
    return (this.room.objects ?? []).map(object => objectAtTime(object, now, this.imageUrl)).sort(compareObjectDepth);
  }

  public addClickMarker(x: number, y: number, type: 'valid' | 'invalid'): void {
    this.clickMarkers.push({
      x,
      y,
      type,
      startTime: performance.now(),
      duration: CLICK_MARKER_DURATION,
    });
  }

  public toggleDebugOverlay(): boolean {
    this.showDebugOverlay = !this.showDebugOverlay;
    return this.showDebugOverlay;
  }

  public render(
    localCharacter: Character,
    remoteCharacters: Character[] = [],
    connectionStatus: 'connected' | 'connecting' | 'disconnected' = 'connected'
  ): void {
    const { ctx, canvas, room } = this;

    resizeCanvas(canvas, room);
    ctx.imageSmoothingEnabled = false;
    if (!this.cameraInitialized) { this.camera.reset(room, localCharacter.position.x); this.cameraInitialized = true; }
    this.camera.follow(room, localCharacter.position.x);
    ctx.clearRect(0, 0, canvas.width, canvas.height);
    ctx.save();
    ctx.translate(-this.camera.offset, 0);

    // 1. Background Image
    if (this.backgroundLoaded) {
      ctx.drawImage(this.backgroundImage, 0, 0, room.width, room.height);
    } else {
      ctx.fillStyle = '#2d3748';
      ctx.fillRect(0, 0, room.width, room.height);
    }

    // 1b. Exit doorway debug rendering (only in debug mode)
    if (this.showDebugOverlay) {
      this.overlayRenderer.drawExits(ctx, room);
    }

    const allCharacters = [localCharacter, ...remoteCharacters];

    // 2. Debug Overlay
    if (this.showDebugOverlay) {
      this.overlayRenderer.drawDebugOverlay(ctx, room, allCharacters);
    }

    // 3. Target Position Marker
    if (localCharacter.target && localCharacter.state === 'walk') {
      this.overlayRenderer.drawTargetMarker(ctx, localCharacter.target.x, localCharacter.target.y);
    }

    // 4. Click Feedback Ripples
    const now = performance.now();
    this.clickMarkers = this.overlayRenderer.drawClickMarkers(ctx, this.clickMarkers, now);

    const dialogue = this.dialogueBubble && bubbleIsActive(this.dialogueBubble.bubble, now)
      ? this.dialogueBubble : null;
    const dialogueSpeaker = dialogue && allCharacters.find(character => character.id === dialogue.speakerId);

    // Objects win over actors behind their line; actors win at equality.
    allCharacters.sort((a, b) => a.position.y - b.position.y);
    const objects = this.objectsAtTime(now);
    let index = 0;
    for (const char of allCharacters) {
      while (index < objects.length && objects[index]!.depthY <= char.position.y) {
        this.objects.draw(ctx, objects[index++]!);
      }
      const bubble = char === dialogueSpeaker ? dialogue?.bubble : char.speechBubble;
      const speech = bubble?.spoken && bubbleIsActive(bubble, now)
        ? { elapsed: now - bubble.startTime, gesture: bubble.gesture ?? null } : undefined;
      this.characterRenderer.drawCharacter(ctx, char, char.id === localCharacter.id, room, objects.length === 0, speech,
        this.reactionFor(char, now));
    }
    while (index < objects.length) this.objects.draw(ctx, objects[index++]!);
    if (objects.length > 0) for (const char of allCharacters) this.characterRenderer.drawName(ctx, char, char.id === localCharacter.id, room);

    const viewportRight = this.camera.offset + canvas.width;
    if (connectionStatus === 'connected') {
      if (this.interactionHintsVisible) {
        drawInteractionHints(ctx, room, objects, allCharacters, this.camera.offset, viewportRight);
      }
      drawExitSigns(ctx, room, this.hoveredExit, this.interactionHintsVisible, this.camera.offset, viewportRight);
    }

    // 6. Draw Speech Bubbles
    for (const char of allCharacters) {
      if (char !== dialogueSpeaker) this.speechBubbleRenderer.drawSpeechBubble(ctx, char, viewportRight, now,
        actorHeightAt(room, char.position.y), this.camera.offset, !!room.depthScale);
    }
    if (dialogueSpeaker && dialogue?.layout) {
      this.speechBubbleRenderer.drawSpeechBubble(ctx, { ...dialogueSpeaker, speechBubble: dialogue.bubble }, viewportRight,
        now, actorHeightAt(room, dialogueSpeaker.position.y), this.camera.offset, !!room.depthScale, dialogue.layout);
    }

    // 7. Hovered Exit Highlight (only in debug mode to keep screen clean)
    if (this.hoveredExit && this.showDebugOverlay) {
      this.overlayRenderer.drawHoveredExitAction(ctx, this.hoveredExit);
    }

    ctx.restore();

    // 8. Connection Status Indicator
    if (connectionStatus !== 'connected') {
      this.overlayRenderer.drawConnectionStatus(ctx, connectionStatus);
    }
  }
}
