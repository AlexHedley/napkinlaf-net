const tags = new Set(["strong", "em", "u"]);

function selectedRange(editor) {
    const selection = document.getSelection();
    if (!editor || !selection?.rangeCount || !editor.contains(selection.anchorNode) || !editor.contains(selection.focusNode)) return;
    return selection.getRangeAt(0);
}

export function attach(host) {
    const onPaste = event => {
        const editor = event.target.closest("[contenteditable]");
        if (!editor || !host.contains(editor)) return;
        event.preventDefault();
        const range = selectedRange(editor);
        if (!range || !event.clipboardData) return;
        const text = document.createTextNode(event.clipboardData.getData("text/plain"));
        range.deleteContents();
        range.insertNode(text);
        range.setStartAfter(text);
        range.collapse(true);
        const selection = document.getSelection();
        selection.removeAllRanges();
        selection.addRange(range);
    };
    host.addEventListener("paste", onPaste);
    return {
        format(tag) {
            if (!tags.has(tag)) throw new TypeError("Unsupported notebook format.");
            const range = selectedRange(host.querySelector(".napkin-rich-editor"));
            if (!range || range.collapsed) return;
            const wrapper = document.createElement(tag);
            wrapper.append(range.extractContents());
            range.insertNode(wrapper);
            const updated = document.createRange();
            updated.selectNodeContents(wrapper);
            const selection = document.getSelection();
            selection.removeAllRanges();
            selection.addRange(updated);
        },
        dispose() { host.removeEventListener("paste", onPaste); }
    };
}
