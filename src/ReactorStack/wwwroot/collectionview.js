export function attach(element, dotNet) {
  detach(element);
  const notify = () => {
    const box = metrics(element);
    dotNet.invokeMethodAsync("OnViewport", box[0], box[1], box[2], box[3], remaining(element));
  };
  element.addEventListener("scroll", notify, { passive: true });
  element.__reactorCollection = { notify };
  notify();
}

export function detach(element) {
  const state = element && element.__reactorCollection;
  if (!state) {
    return;
  }
  element.removeEventListener("scroll", state.notify);
  delete element.__reactorCollection;
}

export function metrics(element) {
  return [
    element.scrollTop,
    element.scrollLeft,
    element.scrollHeight,
    element.scrollWidth,
    element.clientHeight,
    element.clientWidth,
  ];
}

export function scrollTo(element, top, left) {
  element.scrollTop = top;
  element.scrollLeft = left;
}

export function remaining(element) {
  const horizontal = element.dataset.axis === "x";
  const view = element.getBoundingClientRect();
  const end = horizontal ? view.right : view.bottom;
  let count = 0;
  element.querySelectorAll("[data-item]").forEach((item) => {
    const rect = item.getBoundingClientRect();
    const start = horizontal ? rect.left : rect.top;
    if (start >= end - 1) {
      count += 1;
    }
  });
  return count;
}
