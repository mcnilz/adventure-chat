import { moveTowards } from '../math.js';
import { WALK_FRAME_INTERVAL } from '../constants.js';
import type { Character, Direction, PlayerDto, Point } from '../types.js';

export function applyActorAnimation(character: Character, player: PlayerDto, assetUrl = (path: string) => path): void {
  const animation = player.actorAnimation;
  character.actorAnimation = animation ? {
    ...animation, image: animation.image ? assetUrl(animation.image) : null,
    startedAt: performance.now() - animation.elapsedMs
  } : null;
  if (animation) character.facing = player.direction;
}

/**
 * Calculates the cardinal direction based on the movement delta vector.
 */
export function calculateFacingDirection(dx: number, dy: number, currentFacing: Direction): Direction {
  if (Math.abs(dx) >= Math.abs(dy)) {
    if (dx < -1) return 'left';
    if (dx > 1) return 'right';
  } else {
    if (dy < -1) return 'up';
    if (dy > 1) return 'down';
  }
  return currentFacing;
}

function stopMovement(char: Character): void {
  char.waypoints.length = 0;
  char.target = null;
  char.state = 'idle';
  char.walkFrame = 0;
  char.frameTimer = 0;
}

/**
 * Advances a character to its next waypoint in the queue.
 */
export function advanceToNextWaypoint(char: Character): void {
  if (char.waypoints.length === 0) {
    stopMovement(char);
    return;
  }

  if (char.state !== 'walk' || !char.target || char.walkFrame === 0) {
    char.walkFrame = 1;
    char.frameTimer = 0;
  }
  const nextTarget = char.waypoints.shift()!;
  char.target = nextTarget;
  char.state = 'walk';

  const dx = nextTarget.x - char.position.x;
  const dy = nextTarget.y - char.position.y;
  char.facing = calculateFacingDirection(dx, dy, char.facing);
}

/**
 * Sets a new sequence of waypoints for a character.
 */
export function assignPathToCharacter(char: Character, waypoints: Point[]): void {
  char.waypoints = waypoints.slice(1);
  advanceToNextWaypoint(char);
}

/**
 * Steps character movement forward by delta time dt.
 */
export function updateCharacterMovement(char: Character, dt: number): void {
  if (char.target && char.state === 'walk') {
    let maxDistance = char.speed * dt;
    while (char.target && char.state === 'walk') {
      const distance = Math.hypot(char.target.x - char.position.x, char.target.y - char.position.y);
      const { position, reached } = moveTowards(char.position, char.target, maxDistance);

      char.position = position;

      if (reached) {
        maxDistance = Math.max(0, maxDistance - distance);
        advanceToNextWaypoint(char);
      } else {
        char.frameTimer += dt;
        if (char.frameTimer >= WALK_FRAME_INTERVAL) {
          const steps = Math.floor(char.frameTimer / WALK_FRAME_INTERVAL);
          char.frameTimer -= steps * WALK_FRAME_INTERVAL;
          // Phase zero is idle. The sprite sheet cycles through columns 1, 2, 3, 0.
          char.walkFrame = (char.walkFrame - 1 + steps) % 4 + 1;
        }
        break;
      }
    }
  } else {
    stopMovement(char);
  }
}
