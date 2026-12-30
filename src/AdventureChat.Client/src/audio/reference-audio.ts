import type { WorldSummary } from '../ui/world-picker.js';
import type { Soundtrack } from './game-audio.js';
import { walkingEffects, type Soundscape } from './walking-sounds.js';

// Coordinates are room pixels, independent of scrolling and perspective.
const soundscape: Soundscape = {
  surface(room, { x, y }) {
    switch (room) {
      case 'lounge':
      case 'workshop':
      case 'harbour': return 'wood';
      case 'coastal-steps': return y > 388 - 0.2 * x ? 'wood' : 'stone';
      case 'tour-map':
        return x >= 1028 && x <= 1102 && y < 150 - (x - 1028) * 0.18 ? 'grass' : 'stone';
      case 'tour-depth':
        return x >= 212 && x <= 390 && y < 290 ? 'stone' : 'earth';
      default: return 'stone';
    }
  },
  // The foot of the wall directly below the pendulum, behind the table.
  nearClock: (room, { x, y }) => room === 'lounge' && (x - 288) ** 2 + (y - 222) ** 2 <= 72 ** 2
};

const effects = ['door-open', 'door-close', 'gate-open', 'gate-close', 'wood', 'switch',
  'bell', 'paper', 'success', 'horn-short', 'signal', 'ui', 'sit'] as const;
type Accent = { sound: typeof effects[number]; cue?: 'discovery' | 'treasure' | 'regatta' };

// Only the confirmed action's primary object is scored. Linked changes stay silent.
const door = { open: { sound: 'door-open' }, closed: { sound: 'door-close' } } as const;
const gate = { on: { sound: 'gate-open' }, off: { sound: 'gate-close' } } as const;
const actions: Record<string, Record<string, Accent>> = {
  'lounge/bell': { rung: { sound: 'bell' }, ready: { sound: 'switch' } },
  'workshop/boat-hook': { taken: { sound: 'wood' } },
  'harbour/floating-key': { recovered: { sound: 'success', cue: 'discovery' } },
  'lounge/captains-chest': {
    unlocked: { sound: 'wood' }, closed: { sound: 'wood' }, displayed: { sound: 'wood' },
    one: { sound: 'wood' }, two: { sound: 'wood' }, miss: { sound: 'switch' },
    ready: { sound: 'success' }, open: { sound: 'wood', cue: 'treasure' }, locked: { sound: 'wood' }
  },
  'garden/workshop-door': door,
  'garden/post-gull': {
    gulp: { sound: 'wood' }, parcel: { sound: 'paper' }, extended: { sound: 'wood' },
    free: { sound: 'success' }, letter: { sound: 'paper', cue: 'discovery' }
  },
  'workshop/door': door,
  'workshop/switch': gate,
  'workshop/gate': { closed: { sound: 'gate-close' } },
  'workshop/chair': { pulled: { sound: 'wood' }, table: { sound: 'wood' } },
  'workshop/lift-up': { ready: { sound: 'switch' } },
  'workshop/lift-down': { ready: { sound: 'switch' } },
  'harbour/stair-switch': gate,
  'harbour/beacon': { dark: { sound: 'switch' } },
  'harbour/foghorn': {
    patched: { sound: 'success' },
    idle: { sound: 'wood' }, uncorked: { sound: 'wood' }, stowed: { sound: 'wood' },
    'first-short': { sound: 'switch' }, 'first-long': { sound: 'switch' },
    'second-short': { sound: 'switch' }, 'second-long': { sound: 'switch' },
    'wrong-first': { sound: 'signal' }, 'wrong-second': { sound: 'horn-short' },
    'awaiting-long': { sound: 'horn-short' }, sounded: { sound: 'signal', cue: 'regatta' }
  }
};

export function referenceAudio(world?: WorldSummary): Soundtrack | undefined {
  if (world?.id !== 'reference' || !['6.0.1', '6.1.0', '7.0.0', '7.1.0'].includes(world.contentVersion)) return undefined;
  const environment = world.contentVersion === '6.0.1' ? undefined : soundscape;
  return {
    assets: '/js/audio-assets/reference/',
    scenes: new Set(['lounge', 'garden', 'workshop', 'harbour', 'tour-map', 'tour-depth', 'tour-combined', 'coastal-steps']),
    effects: environment ? [...effects, ...walkingEffects] : effects,
    environment,
    ui: 'ui',
    action: (room, { objectId, actionId, targetState }): Accent | undefined => {
      if (room === 'workshop' && objectId === 'chair' && actionId === 'sit') return { sound: 'sit' };
      if (room === 'lounge' && objectId === 'captains-chest' && actionId === 'take') return { sound: 'success' };
      return actions[`${room}/${objectId}`]?.[targetState];
    }
  };
}
