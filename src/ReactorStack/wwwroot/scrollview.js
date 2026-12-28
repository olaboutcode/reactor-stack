export function attach(element, dotNet) {
  detach(element);
  const notify = () => {
    dotNet.invokeMethodAsync(
      "OnBrowserScroll",
      element.scrollLeft,
      element.scrollTop,
      element.scrollWidth,
      element.scrollHeight);
  };
  const observer = new ResizeObserver(notify);
  observer.observe(element);
  if (element.firstElementChild) {
    observer.observe(element.firstElementChild);
  }
  element.addEventListener("scroll", notify, { passive: true });
  element.__reactorScroll = { observer, notify };
  notify();
}

export function detach(element) {
  const state = element && element.__reactorScroll;
  if (!state) {
    return;
  }
  state.observer.disconnect();
  element.removeEventListener("scroll", state.notify);
  delete element.__reactorScroll;
}

function clamp(value, max) {
  if (value < 0) {
    return 0;
  }
  if (value > max) {
    return max;
  }
  return value;
}

function waitForScrollEnd(element) {
  return new Promise((resolve) => {
    let settled = false;
    const finish = () => {
      if (settled) {
        return;
      }
      settled = true;
      element.removeEventListener("scrollend", finish);
      resolve();
    };
    element.addEventListener("scrollend", finish);
    setTimeout(finish, 700);
  });
}

export function scrollTo(element, x, y, animated) {
  const left = clamp(x, Math.max(0, element.scrollWidth - element.clientWidth));
  const top = clamp(y, Math.max(0, element.scrollHeight - element.clientHeight));
  if (element.scrollLeft === left && element.scrollTop === top) {
    return Promise.resolve();
  }
  element.scrollTo({ left, top, behavior: animated ? "smooth" : "auto" });
  if (!animated) {
    return Promise.resolve();
  }
  return waitForScrollEnd(element);
}

export function scrollToElement(element, target, block, inline, animated) {
  if (!target) {
    return Promise.resolve();
  }
  target.scrollIntoView({ behavior: animated ? "smooth" : "auto", block, inline });
  if (!animated) {
    return Promise.resolve();
  }
  return waitForScrollEnd(element);
}
