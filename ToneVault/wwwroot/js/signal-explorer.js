(() => {
    const chain = document.querySelector("#explorar-cadeia");
    if (!chain) return;
    const reader = chain.querySelector("#stage-reader");
    const open = chain.querySelector("#stage-open");
    const previous = chain.querySelector("#stage-prev");
    const next = chain.querySelector("#stage-next");
    const buttons = [...chain.querySelectorAll("[data-stage]")];
    const pages = [...chain.querySelectorAll("[data-stage-page]")];
    let current = 0;
    let trigger = open;
    function show(index) {
        current = index;
        reader.hidden = false;
        open.setAttribute("aria-expanded", "true");
        buttons.forEach((button, i) => button.setAttribute("aria-pressed", String(index === i)));
        pages.forEach((page, i) => { page.hidden = i !== index; });
        previous.disabled = index === 0;
        next.disabled = index === pages.length - 1;
        const track = chain.querySelector(".chain-wrap");
        const node = buttons[index].parentElement.getBoundingClientRect();
        const frame = track.getBoundingClientRect();
        if (node.right > frame.right) track.scrollLeft += node.right - frame.right + 8;
        if (node.left < frame.left) track.scrollLeft += node.left - frame.left - 8;
    }
    function close() {
        reader.hidden = true;
        buttons.forEach(button => button.setAttribute("aria-pressed", "false"));
        open.setAttribute("aria-expanded", "false");
        trigger.focus({preventScroll:true});
    }
    buttons.forEach((button,index) => {
        button.hidden = false;
        button.addEventListener("click", () => {
            trigger = button;
            show(index);
            reader.querySelector("h3").focus();
        });
    });
    chain.querySelector(".stage-tools").hidden = false;
    open.addEventListener("click", () => {
        trigger = open;
        if (reader.hidden) {
            show(current);
            reader.querySelector("h3").focus();
        } else close();
    });
    chain.querySelector("#stage-close").addEventListener("click", close);
    previous.addEventListener("click", () => show(current - 1));
    next.addEventListener("click", () => show(current + 1));
    chain.addEventListener("keydown", e => {
        if (e.key === "Escape" && !reader.hidden) close();
    });
    const followAnchor = () => { if (location.hash === "#explorar-cadeia") show(0); };
    window.addEventListener("hashchange", followAnchor);
    followAnchor();
})();
