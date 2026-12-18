export function bindInteractionHintKey(
  canvas: HTMLCanvasElement,
  available: () => boolean,
  setVisible: (visible: boolean) => void,
): { clear: () => void; dispose: () => void } {
  const listeners = new AbortController();
  const options = { signal: listeners.signal };
  const isGameTarget = (target: EventTarget | null): boolean => target === canvas || target === document.body;
  const clear = (): void => setVisible(false);

  window.addEventListener('keydown', event => {
    if (event.defaultPrevented || event.key !== ' ' || event.isComposing ||
        event.altKey || event.ctrlKey || event.metaKey || event.shiftKey ||
        !available() || !isGameTarget(event.target) || !isGameTarget(document.activeElement)) return;
    event.preventDefault();
    if (!event.repeat) setVisible(true);
  }, options);
  window.addEventListener('keyup', event => {
    if (event.key === ' ') clear();
  }, { ...options, capture: true });
  window.addEventListener('blur', clear, options);
  canvas.addEventListener('blur', clear, options);
  document.addEventListener('visibilitychange', clear, options);
  document.addEventListener('focusin', event => {
    if (!isGameTarget(event.target)) clear();
  }, options);

  return {
    clear,
    dispose: () => { listeners.abort(); clear(); },
  };
}
