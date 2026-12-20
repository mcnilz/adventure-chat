import type { WorldSummary } from '../ui/world-picker.js';
import type { Soundtrack } from './game-audio.js';

const effects = ['door-open', 'door-close', 'gate-open', 'gate-close', 'wood', 'switch',
  'bell', 'paper', 'success', 'horn-short', 'signal', 'ui', 'sit'] as const;
type Accent = { sound: typeof effects[number]; cue?: 'discovery' | 'treasure' | 'regatta' };

// Only the confirmed action's primary object is scored. Linked changes stay silent.
const door = { open: { sound: 'door-open' }, closed: { sound: 'door-close' } } as const;
const gate = { on: { sound: 'gate-open' }, off: { sound: 'gate-close' } } as const;
const actions: Record<string, Record<string, Accent>> = {
  'lounge/bell': { rung: { sound: 'bell' }, ready: { sound: 'switch' } },
  'lounge/captains-chest': {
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
    idle: { sound: 'wood' }, uncorked: { sound: 'wood' }, stowed: { sound: 'wood' },
    'first-short': { sound: 'switch' }, 'first-long': { sound: 'switch' },
    'second-short': { sound: 'switch' }, 'second-long': { sound: 'switch' },
    'wrong-first': { sound: 'signal' }, 'wrong-second': { sound: 'horn-short' },
    'awaiting-long': { sound: 'horn-short' }, sounded: { sound: 'signal', cue: 'regatta' }
  }
};

export function referenceAudio(world?: WorldSummary): Soundtrack | undefined {
  if (world?.id !== 'reference' || world.contentVersion !== '6.0.1') return undefined;
  return {
    assets: '/js/audio-assets/reference/',
    scenes: new Set(['lounge', 'garden', 'workshop', 'harbour', 'tour-map', 'tour-depth', 'tour-combined']),
    effects,
    ui: 'ui',
    action: (room, { objectId, actionId, targetState }): Accent | undefined => {
      if (room === 'workshop' && objectId === 'chair' && actionId === 'sit') return { sound: 'sit' };
      return actions[`${room}/${objectId}`]?.[targetState];
    }
  };
}
