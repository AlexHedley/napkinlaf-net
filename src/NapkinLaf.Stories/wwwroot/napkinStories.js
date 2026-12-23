const formatTags = new Set(["strong", "em", "u"]);
let pasteListener;
let pasteConsumerCount = 0;

export function attachPlainTextPaste() {
    if (pasteListener) {
        pasteConsumerCount++;
        return;
    }

    const onPaste = event => {
        const target = event.target instanceof Element ? event.target : null;
        const editor = target?.closest(".napkin-editor[contenteditable], .napkin-rich-editor[contenteditable]");
        if (!editor) {
            return;
        }

        event.preventDefault();

        const selection = document.getSelection();
        if (!event.clipboardData || !selection || !editor.contains(selection.anchorNode) || !editor.contains(selection.focusNode)) {
            return;
        }

        const range = selection.getRangeAt(0);
        range.deleteContents();
        const textNode = document.createTextNode(event.clipboardData.getData("text/plain"));
        range.insertNode(textNode);
        range.setStartAfter(textNode);
        range.collapse(true);
        selection.removeAllRanges();
        selection.addRange(range);
    };

    document.addEventListener("paste", onPaste, true);
    pasteListener = onPaste;
    pasteConsumerCount = 1;
}

export function detachPlainTextPaste() {
    if (!pasteListener) {
        return;
    }

    pasteConsumerCount--;
    if (pasteConsumerCount === 0) {
        document.removeEventListener("paste", pasteListener, true);
        pasteListener = undefined;
    }
}

export function formatSelection(editorId, tagName) {
    if (!formatTags.has(tagName)) {
        throw new TypeError("Unsupported formatting element.");
    }

    const editor = document.getElementById(editorId);
    const selection = document.getSelection();
    if (!editor || !selection || selection.isCollapsed || !editor.contains(selection.anchorNode) || !editor.contains(selection.focusNode)) {
        return;
    }

    const range = selection.getRangeAt(0);
    const wrapper = document.createElement(tagName);
    wrapper.append(range.extractContents());
    range.insertNode(wrapper);
    selection.removeAllRanges();
    const updatedRange = document.createRange();
    updatedRange.selectNodeContents(wrapper);
    selection.addRange(updatedRange);
}
