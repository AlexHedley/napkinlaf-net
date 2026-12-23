export function tabs(host) {
    const list = host.querySelector('[role="tablist"]');
    const onKeyDown = event => {
        const tab = event.target.closest('[role="tab"]');
        if (!tab || !list.contains(tab)) return;
        const enabled = [...list.querySelectorAll('[role="tab"]:not(:disabled)')];
        const index = enabled.indexOf(tab);
        let next;
        switch (event.key) {
            case "ArrowRight": next = enabled[(index + 1) % enabled.length]; break;
            case "ArrowLeft": next = enabled[(index + enabled.length - 1) % enabled.length]; break;
            case "Home": next = enabled[0]; break;
            case "End": next = enabled.at(-1); break;
            default: return;
        }
        event.preventDefault();
        next?.focus();
        next?.click();
    };
    list.addEventListener("keydown", onKeyDown);
    return { dispose() { list.removeEventListener("keydown", onKeyDown); } };
}

export function menu(host) {
    const summary = host.querySelector(":scope > summary");
    const onClick = event => {
        if (event.target.closest("[data-napkin-menu-item]:not(:disabled)")) {
            host.open = false;
            summary.focus();
        }
    };
    const onKeyDown = event => {
        if (event.key === "Escape" && host.open && !event.defaultPrevented) {
            event.preventDefault();
            host.open = false;
            summary.focus();
        }
    };
    const onOutsideClick = event => {
        if (!host.contains(event.target)) host.open = false;
    };
    host.addEventListener("click", onClick);
    host.addEventListener("keydown", onKeyDown);
    document.addEventListener("click", onOutsideClick);
    return {
        dispose() {
            host.removeEventListener("click", onClick);
            host.removeEventListener("keydown", onKeyDown);
            document.removeEventListener("click", onOutsideClick);
        }
    };
}

export function tooltip(host) {
    const activate = () => host.classList.remove("napkin-tooltip-dismissed");
    const onKeyDown = event => {
        if (event.key === "Escape" && !event.defaultPrevented &&
            !host.classList.contains("napkin-tooltip-dismissed") &&
            (host.matches(":hover") || host.matches(":focus-within"))) {
            host.classList.add("napkin-tooltip-dismissed");
            event.preventDefault();
        }
    };
    host.addEventListener("pointerenter", activate);
    host.addEventListener("focusin", activate);
    document.addEventListener("keydown", onKeyDown);
    return {
        dispose() {
            host.removeEventListener("pointerenter", activate);
            host.removeEventListener("focusin", activate);
            document.removeEventListener("keydown", onKeyDown);
        }
    };
}

export function dialog(host) {
    let returnFocus;
    const onClose = () => {
        if (returnFocus?.isConnected) returnFocus.focus();
    };
    host.addEventListener("close", onClose);
    return {
        setOpen(open) {
            if (open && !host.open) {
                returnFocus = document.activeElement;
                host.showModal();
            } else if (!open && host.open) {
                host.close();
            }
        },
        dispose() {
            host.removeEventListener("close", onClose);
            if (host.open) {
                host.close();
                onClose();
            }
        }
    };
}
