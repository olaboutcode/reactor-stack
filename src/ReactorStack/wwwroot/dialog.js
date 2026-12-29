export function attach(dialog, dotNet) {
  detach(dialog);
  const onCancel = (event) => {
    event.preventDefault();
    dotNet.invokeMethodAsync("Dismiss").catch(() => {});
  };
  const onClick = (event) => {
    if (event.target === dialog) {
      dotNet.invokeMethodAsync("Dismiss").catch(() => {});
    }
  };
  const onKeyDown = (event) => {
    if (event.key !== "Tab" || !dialog.open) {
      return;
    }

    const items = focusable(dialog);
    if (items.length === 0) {
      event.preventDefault();
      dialog.focus();
      return;
    }

    const first = items[0];
    const last = items[items.length - 1];
    const active = document.activeElement;
    if (event.shiftKey && (active === first || !dialog.contains(active))) {
      event.preventDefault();
      last.focus();
      return;
    }

    if (!event.shiftKey && (active === last || !dialog.contains(active))) {
      event.preventDefault();
      first.focus();
    }
  };
  dialog.addEventListener("cancel", onCancel);
  dialog.addEventListener("click", onClick);
  dialog.addEventListener("keydown", onKeyDown);
  dialog.__reactorDialog = { onCancel, onClick, onKeyDown };
}

function focusable(dialog) {
  return [...dialog.querySelectorAll("a[href], button, input, textarea, select, [tabindex]")].filter((element) => {
    if (element.hasAttribute("disabled") || element.getAttribute("tabindex") === "-1" || element.tabIndex < 0) {
      return false;
    }

    return element.getClientRects().length > 0;
  });
}

export function sync(dialog, open) {
  if (open) {
    if (!dialog.open) {
      dialog.showModal();
    }
    return;
  }

  if (dialog.open) {
    dialog.close();
  }
}

export function detach(dialog) {
  const state = dialog && dialog.__reactorDialog;
  if (!state) {
    return;
  }

  dialog.removeEventListener("cancel", state.onCancel);
  dialog.removeEventListener("click", state.onClick);
  dialog.removeEventListener("keydown", state.onKeyDown);
  delete dialog.__reactorDialog;
  if (dialog.open) {
    dialog.close();
  }
}
