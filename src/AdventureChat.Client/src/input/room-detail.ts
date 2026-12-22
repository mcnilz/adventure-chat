import type { InteractionVerb, Point, RoomDetail } from '../types.js';

export function detailAt(details: readonly RoomDetail[] | null | undefined, point: Point): RoomDetail | undefined {
  return details?.find(detail => point.x >= detail.x && point.x < detail.x + detail.width &&
    point.y >= detail.y && point.y < detail.y + detail.height);
}

export function detailReply(detail: RoomDetail, verb: InteractionVerb, item?: string): string {
  if (verb === 'look') return detail.description;
  if (item) return 'Das kann ich hier nicht benutzen.';
  const replies = detail.replies;
  switch (verb) {
    case 'take': return replies?.take ?? 'Ich kann das nicht nehmen.';
    case 'open': return replies?.open ?? 'Ich kann das nicht öffnen.';
    case 'close': return replies?.close ?? 'Ich kann das nicht schließen.';
    case 'push': return replies?.push ?? 'Ich kann das nicht drücken.';
    case 'pull': return replies?.pull ?? 'Ich kann das nicht ziehen.';
    case 'use': return replies?.use ?? 'Ich kann das nicht benutzen.';
    default: return 'Das geht nicht.';
  }
}
