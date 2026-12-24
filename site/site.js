const search = document.querySelector("#gallery-search");
const figures = Array.from(document.querySelectorAll("#gallery figure"));
const status = document.querySelector("#gallery-status");

search.parentElement.hidden = false;
search.addEventListener("input", () => {
    const query = search.value.trim().toLowerCase();
    let visible = 0;
    for (const figure of figures) {
        figure.hidden = !figure.querySelector("figcaption").textContent.toLowerCase().includes(query);
        if (!figure.hidden) visible++;
    }
    status.textContent = query ? `${visible} ${visible === 1 ? "control" : "controls"} found.` : "";
});

let ideas = 0;
document.querySelector("#idea-button").addEventListener("click", () => {
    ideas++;
    document.querySelector("#idea-count").textContent = `${ideas} ${ideas === 1 ? "idea" : "ideas"}`;
});

const toggle = document.querySelector("#toggle");
toggle.addEventListener("click", () => {
    toggle.setAttribute("aria-pressed", toggle.getAttribute("aria-pressed") !== "true");
});

const tabs = Array.from(document.querySelectorAll('[role="tab"]'));
function selectTab(tab) {
    for (const item of tabs) {
        const selected = item === tab;
        item.setAttribute("aria-selected", selected);
        item.tabIndex = selected ? 0 : -1;
    }
    const panel = document.querySelector("#tab-panel");
    panel.setAttribute("aria-labelledby", tab.id);
    panel.textContent = tab.id === "tab-notes" ? "A place for ideas." : "Paper, ink, and imagination.";
}
for (const tab of tabs) {
    tab.addEventListener("click", () => selectTab(tab));
    tab.addEventListener("keydown", event => {
        const index = tabs.indexOf(tab);
        let next;
        if (event.key === "ArrowRight") next = (index + 1) % tabs.length;
        else if (event.key === "ArrowLeft") next = (index + tabs.length - 1) % tabs.length;
        else if (event.key === "Home") next = 0;
        else if (event.key === "End") next = tabs.length - 1;
        else return;
        event.preventDefault();
        selectTab(tabs[next]);
        tabs[next].focus();
    });
}

document.querySelector("#dialog-open").addEventListener("click", () => {
    document.querySelector("#example-dialog").showModal();
});
document.querySelector("#split-range").addEventListener("input", event => {
    document.querySelector("#split").style.setProperty("--split", `${event.target.value}%`);
});
