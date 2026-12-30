export function room(anchor, panel) {
  const field = anchor.getBoundingClientRect();
  const list = panel.getBoundingClientRect();
  return [field.top, field.bottom, list.height, window.innerHeight];
}
