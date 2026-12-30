export function room(trigger, menu) {
  const field = trigger.getBoundingClientRect();
  const list = menu.getBoundingClientRect();
  return [field.top, field.bottom, list.height, window.innerHeight];
}
