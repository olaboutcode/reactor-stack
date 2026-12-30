export function attach(element, dotNet) {
  detach(element);
  const notify = () => {
    const box = metrics(element);
    dotNet.invokeMethodAsync("OnViewport", box[0], box[1], box[2], box[3], remaining(element));
  };
  const settle = () => {
    const hit = nearest(element);
    if (!hit) {
      return;
    }
    dotNet.invokeMethodAsync("OnSettled", hit.index, hit.clone);
  };
  element.addEventListener("scroll", notify, { passive: true });
  element.addEventListener("scrollend", settle);
  element.__reactorCarousel = { notify, settle };
  notify();
}

export function detach(element) {
  const state = element && element.__reactorCarousel;
  if (!state) {
    return;
  }
  element.removeEventListener("scroll", state.notify);
  element.removeEventListener("scrollend", state.settle);
  delete element.__reactorCarousel;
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

export function scrollTo(element, top, left, smooth) {
  element.scrollTo({ top, left, behavior: smooth ? "smooth" : "auto" });
}

export function pageOffset(element, index) {
  const item = [...element.querySelectorAll("[data-index]")].find(
    (node) => node.dataset.index === String(index) && !node.hasAttribute("data-clone"),
  );
  if (!item) {
    return [element.scrollTop, element.scrollLeft];
  }
  return place(element, item);
}

export function remaining(element) {
  const horizontal = element.dataset.axis === "x";
  const view = element.getBoundingClientRect();
  const end = horizontal ? view.right : view.bottom;
  let count = 0;
  element.querySelectorAll("[data-index]:not([data-clone])").forEach((item) => {
    const rect = item.getBoundingClientRect();
    const start = horizontal ? rect.left : rect.top;
    if (start >= end - 1) {
      count += 1;
    }
  });
  return count;
}

function nearest(element) {
  const items = [...element.querySelectorAll("[data-index]")];
  if (items.length === 0) {
    return null;
  }
  const horizontal = element.dataset.axis === "x";
  const origin = edge(element, horizontal);
  let best = items[0];
  let bestDist = Number.POSITIVE_INFINITY;
  for (const item of items) {
    const dist = Math.abs(point(item, element.dataset.align, horizontal) - origin);
    if (dist < bestDist) {
      best = item;
      bestDist = dist;
    }
  }
  return { index: Number(best.dataset.index), clone: best.hasAttribute("data-clone") };
}

function place(element, item) {
  const horizontal = element.dataset.axis === "x";
  const align = element.dataset.align || "center";
  const view = element.getBoundingClientRect();
  const rect = item.getBoundingClientRect();
  const style = getComputedStyle(element);
  const padStart = parseFloat(horizontal ? style.scrollPaddingLeft : style.scrollPaddingTop) || 0;
  const padEnd = parseFloat(horizontal ? style.scrollPaddingRight : style.scrollPaddingBottom) || 0;
  const start = horizontal ? rect.left - view.left + element.scrollLeft : rect.top - view.top + element.scrollTop;
  const size = horizontal ? rect.width : rect.height;
  const viewport = horizontal ? element.clientWidth : element.clientHeight;
  let next = start - padStart;
  if (align === "center") {
    next = start - (viewport - size) / 2;
  } else if (align === "end") {
    next = start + size - (viewport - padEnd);
  }
  next = Math.max(0, next);
  return horizontal ? [element.scrollTop, next] : [next, element.scrollLeft];
}

function edge(element, horizontal) {
  const align = element.dataset.align || "center";
  const view = element.getBoundingClientRect();
  const style = getComputedStyle(element);
  const padStart = parseFloat(horizontal ? style.scrollPaddingLeft : style.scrollPaddingTop) || 0;
  const padEnd = parseFloat(horizontal ? style.scrollPaddingRight : style.scrollPaddingBottom) || 0;
  const start = horizontal ? view.left : view.top;
  const size = horizontal ? view.width : view.height;
  if (align === "end") {
    return start + size - padEnd;
  }
  if (align === "center") {
    return start + (size + padStart - padEnd) / 2;
  }
  return start + padStart;
}

function point(item, align, horizontal) {
  const rect = item.getBoundingClientRect();
  const start = horizontal ? rect.left : rect.top;
  const size = horizontal ? rect.width : rect.height;
  if (align === "end") {
    return start + size;
  }
  if (align === "center") {
    return start + size / 2;
  }
  return start;
}
