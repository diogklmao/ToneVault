(() => {
    "use strict";

    const body = document.body;
    const sidebar = document.getElementById("sidebar");
    const backdrop = document.querySelector("[data-nav-backdrop]");
    const openButton = document.querySelector("[data-nav-open]");
    const closeButtons = document.querySelectorAll("[data-nav-close]");

    if (!sidebar || !backdrop || !openButton) {
        return;
    }

    const mobileNav = window.matchMedia("(max-width: 900px)");
    const main = document.querySelector(".app-main");
    sidebar.inert = mobileNav.matches;

    const setOpen = (open) => {
        sidebar.inert = mobileNav.matches && !open;
        main.inert = open;
        document.querySelector(".skip-link").inert = open;
        body.classList.toggle("nav-open", open);
        backdrop.toggleAttribute("data-visible", open);
        openButton.setAttribute("aria-expanded", String(open));

        if (open) {
            sidebar.querySelector("a, button")?.focus({ preventScroll: true });
        } else {
            openButton.focus({ preventScroll: true });
        }
    };

    openButton.addEventListener("click", () => setOpen(true));

    closeButtons.forEach((button) => {
        button.addEventListener("click", () => setOpen(false));
    });

    backdrop.addEventListener("click", () => setOpen(false));

    document.addEventListener("keydown", (event) => {
        if (!body.classList.contains("nav-open") || sidebar.querySelector(":popover-open")) return;
        if (event.key === "Tab") {
            const links = [...sidebar.querySelectorAll("a[href], button:not(:disabled)")];
            const from = event.shiftKey ? links[0] : links.at(-1);
            if (document.activeElement === from) {
                event.preventDefault();
                (event.shiftKey ? links.at(-1) : links[0]).focus();
            }
        }
        if (event.key === "Escape") {
            setOpen(false);
        }
    });

    mobileNav.addEventListener("change", () => {
        sidebar.inert = mobileNav.matches;
        if (!mobileNav.matches && body.classList.contains("nav-open")) {
            setOpen(false);
        }
    });
})();

(() => {
    "use strict";

    const list = document.querySelector("[data-effects]");

    if (!list) {
        return;
    }

    const form = list.closest("form");
    const effectTemplate = document.getElementById("effect-template");
    const parameterTemplate = document.getElementById("parameter-template");
    const addEffectButton = document.querySelector("[data-add-effect]");
    const emptyMessage = document.querySelector("[data-effects-empty]");

    const effects = () => Array.from(list.querySelectorAll("[data-effect]"));

    const updateEmptyState = () => {
        if (emptyMessage) {
            emptyMessage.hidden = effects().length > 0;
        }
    };

    const updateMoveButtons = () => {
        const rows = effects();

        rows.forEach((effect, index) => {
            const up = effect.querySelector("[data-move-up]");
            const down = effect.querySelector("[data-move-down]");

            if (up) {
                up.disabled = index === 0;
            }

            if (down) {
                down.disabled = index === rows.length - 1;
            }
        });
    };

    const reindex = () => {
        effects().forEach((effect, effectIndex) => {
            const indexLabel = effect.querySelector("[data-effect-index]");

            if (indexLabel) {
                indexLabel.textContent = String(effectIndex + 1);
            }

            effect.querySelectorAll("[name]").forEach((field) => {
                field.name = field.name.replace(/Effects\[(?:\d+|__e__)\]/, `Effects[${effectIndex}]`);
            });

            effect.querySelectorAll(".effect-editor__grid .field").forEach(group => {
                const field = group.querySelector("input, select");
                const label = group.querySelector("label");
                if (field && label) {
                    field.id = field.name;
                    label.htmlFor = field.id;
                }
            });

            effect.querySelectorAll("[data-param]").forEach((parameter, parameterIndex) => {
                parameter.querySelectorAll("[name]").forEach((field) => {
                    field.name = field.name.replace(/Parameters\[(?:\d+|__p__)\]/, `Parameters[${parameterIndex}]`);
                });
            });
        });

        updateEmptyState();
        updateMoveButtons();
    };

    const addParameter = (effect) => {
        const container = effect.querySelector("[data-params]");
        const addButton = container?.querySelector("[data-add-param]");

        if (!container || !parameterTemplate) {
            return null;
        }

        const row = parameterTemplate.content.firstElementChild.cloneNode(true);
        container.insertBefore(row, addButton ?? null);

        return row;
    };

    const addEffect = () => {
        if (!effectTemplate) {
            return;
        }

        const effect = effectTemplate.content.firstElementChild.cloneNode(true);
        list.insertBefore(effect, emptyMessage ?? null);
        addParameter(effect);
        reindex();
        effect.querySelector("input[name$='.Name']")?.focus();
    };

    addEffectButton?.addEventListener("click", addEffect);

    list.addEventListener("click", (event) => {
        const button = event.target.closest("button");

        if (!button) {
            return;
        }

        const effect = button.closest("[data-effect]");

        if (!effect) {
            return;
        }

        if (button.matches("[data-remove-effect]")) {
            const focusTarget = effect.nextElementSibling?.querySelector("[data-remove-effect]")
                ?? effect.previousElementSibling?.querySelector("[data-remove-effect]") ?? addEffectButton;
            effect.remove();
            reindex();
            focusTarget?.focus();
            return;
        }

        if (button.matches("[data-add-param]")) {
            const row = addParameter(effect);
            reindex();
            row?.querySelector("input")?.focus();
            return;
        }

        if (button.matches("[data-remove-param]")) {
            button.closest("[data-param]")?.remove();
            reindex();
            effect.querySelector("[data-add-param]")?.focus();
            return;
        }

        if (button.matches("[data-move-up]")) {
            const previous = effect.previousElementSibling;

            if (previous?.matches("[data-effect]")) {
                list.insertBefore(effect, previous);
                reindex();
                (button.disabled ? effect.querySelector("[data-move-down]") : button)?.focus();
            }

            return;
        }

        if (button.matches("[data-move-down]")) {
            const next = effect.nextElementSibling;

            if (next?.matches("[data-effect]")) {
                list.insertBefore(next, effect);
                reindex();
                (button.disabled ? effect.querySelector("[data-move-up]") : button)?.focus();
            }
        }
    });

    list.addEventListener("input", (event) => {
        const field = event.target;

        if (!field.matches(".effect-editor__grid input[name$='.Name']")) {
            return;
        }

        const effect = field.closest("[data-effect]");
        const label = effect?.querySelector("[data-effect-name]");

        if (label) {
            label.textContent = field.value.trim() || "Novo efeito";
        }
    });

    document.addEventListener("submit", (event) => {
        if (event.target !== form || event.defaultPrevented) return;
        list.querySelectorAll("[data-param]").forEach((parameter) => {
            const inputs = parameter.querySelectorAll("input");
            const isEmpty = Array.from(inputs).every((input) => !input.value.trim());

            if (isEmpty) {
                parameter.remove();
            }
        });

        reindex();
    });

    reindex();
    const snapshot = () => new URLSearchParams(new FormData(form)).toString();
    const initialFields = snapshot();
    let saving = false;
    const hasUnsavedChanges = () => !saving &&
        (initialFields !== snapshot() || form.querySelector(".validation-summary-errors") !== null);
    window.addEventListener("tonevault:closing", event => {
        if (hasUnsavedChanges()) event.preventDefault();
    });
    window.addEventListener("beforeunload", (event) => {
        if (hasUnsavedChanges()) {
            event.preventDefault();
            event.returnValue = "";
        }
    });
    document.addEventListener("submit", (event) => {
        if (event.target === form && !event.defaultPrevented) saving = true;
    });
    window.addEventListener("pageshow", () => { saving = false; });
})();


document.querySelectorAll(".fader").forEach((input) => {
    const output = input.parentElement.querySelector("output");
    const refresh = () => {
        output.value = input.value;
        const position = input.valueAsNumber / Number(input.max);
        input.parentElement.style.setProperty("--level", (100 * position) + "%");
        input.parentElement.style.setProperty("--dial-angle", (-135 + position * 270) + "deg");
        input.parentElement.classList.add("dial-ready");
    };
    input.addEventListener("input", refresh);
    refresh();
});

(() => {
    const controls = document.querySelector(".highlight-controls");
    if (controls) {
        const slides = [...document.querySelectorAll("[data-highlight]")];
        const dots = [...controls.querySelectorAll("[data-slide]")];
        let current = 0;
        controls.hidden = false;
        controls.addEventListener("click", (event) => {
            const button = event.target.closest("button");
            if (!button) return;
            current = button.hasAttribute("data-slide")
                ? Number(button.dataset.slide)
                : (current + Number(button.dataset.slideStep) + slides.length) % slides.length;
            slides.forEach((slide, index) => { slide.hidden = index !== current; });
            dots.forEach((dot, index) => dot.setAttribute("aria-pressed", String(index === current)));
        });
    }

    const toggle = document.querySelector("#quiet-backgrounds");
    if (!toggle) return;
    try { toggle.checked = localStorage.getItem("tonevault.quietBackgrounds") === "true"; } catch {}
    // The desktop server gets a fresh loopback port on each launch.
    if (window.chrome?.webview) {
        toggle.checked = document.cookie.split("; ").includes("tonevault.quietBackgrounds=true");
    }
    const apply = () => document.body.classList.toggle("quiet-backgrounds", toggle.checked);
    apply();
    toggle.addEventListener("change", () => {
        apply();
        try { localStorage.setItem("tonevault.quietBackgrounds", String(toggle.checked)); } catch {}
        if (window.chrome?.webview) {
            document.cookie = "tonevault.quietBackgrounds=" + toggle.checked + "; Path=/; SameSite=Strict; Max-Age=31536000";
        }
    });
})();

document.querySelectorAll(".filter-options").forEach(options => {
    const compact = matchMedia("(max-width: 700px)");
    const adapt = () => { options.open = !compact.matches || options.dataset.active === "true"; };
    compact.addEventListener("change", adapt);
    adapt();
});

document.addEventListener("submit", event => {
    const form = event.target;
    if (form.method !== "post" || event.defaultPrevented) return;
    if (form.getAttribute("aria-busy") === "true") {
        event.preventDefault();
        return;
    }
    form.setAttribute("aria-busy", "true");
});
window.addEventListener("pageshow", () => {
    document.querySelectorAll("form[aria-busy]").forEach(form => form.removeAttribute("aria-busy"));
});
