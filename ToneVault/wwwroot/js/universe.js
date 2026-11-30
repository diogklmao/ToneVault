(() => {
    "use strict";
    const atlas = document.querySelector("#atlas");
    if (!atlas) return;

    const $ = id => document.getElementById(id);
    const tones = JSON.parse($("atlas-data").textContent);
    const byId = new Map(tones.map(p => [p.id, p]));
    const form = $("atlas-filters");
    const map = $("star-map");
    const query = new URLSearchParams(location.search);
    const normalize = value => (value || "").normalize("NFD").replace(/[\u0300-\u036f]/g, "").toLowerCase().trim();
    const categoryOrder = ["clean", "lead", "highgain", "ambient", "crunch", "rhythm"];
    const starElements = new Map();
    const listButtons = new Map();
    const regions = new Map();
    const edges = new Map();
    const ns = "http://www.w3.org/2000/svg";
    function svg(tag, attributes, parent) {
        const el = document.createElementNS(ns, tag);
        for (const [key, value] of Object.entries(attributes)) el.setAttribute(key, value);
        parent.append(el);
        return el;
    }
    function element(tag, value, parent) {
        const el = document.createElement(tag);
        el.textContent = value;
        parent.append(el);
        return el;
    }

    // Each ID owns a permanent slot in its category, including after another preset is removed.
    const groups = new Map();
    for (const p of tones) {
        if (!groups.has(p.category)) groups.set(p.category, []);
        groups.get(p.category).push(p);
        p.searchText = normalize([p.name, p.artist, p.album, p.song].join(" "));
        p.links = [];
    }
    const regionWidth = 300;
    const regionHeight = 250;
    for (const p of tones) {
        const region = categoryOrder.indexOf(p.category);
        const band = Math.floor((p.id - 1) / 15);
        const slot = ((p.id - 1) * 7) % 15;
        const column = slot % 3;
        p.x = (region % 3) * regionWidth + 69 + column * 81;
        p.y = Math.floor(region / 3) * regionHeight + 82 + Math.floor(slot / 3) * 36
            + (column % 2) * 17 + (region < 3 ? -1 : 1) * band * regionHeight;
    }
    const worldWidth = regionWidth * 3;
    const worldTop = tones.reduce((top,p) => Math.min(top,p.y-68),0);
    const worldBottom = tones.reduce((bottom,p) => Math.max(bottom,p.y+60),540);
    const worldHeight = worldBottom-worldTop;
    const camera = { x: 0, y: 0, scale: 1 };
    let width = 900, height = 560, fit = 1;
    function measure() {
        if (!map.clientWidth || !map.clientHeight) return;
        width = map.clientWidth;
        height = map.clientHeight;
        fit = Math.min(width / worldWidth, height / worldHeight);
        map.setAttribute("viewBox", `0 0 ${width} ${height}`);
    }
    function applyCamera() {
        $("sky-camera").setAttribute("transform", `translate(${camera.x} ${camera.y}) scale(${camera.scale})`);
    }
    function resetCamera() {
        camera.scale = fit;
        camera.x = (width - worldWidth * fit) / 2;
        camera.y = (height - worldHeight * fit) / 2 - worldTop * fit;
        applyCamera();
    }
    function zoom(factor, x = width / 2, y = height / 2) {
        const scale = Math.max(fit * .5, Math.min(Math.max(4, fit * 5), camera.scale * factor));
        const change = scale / camera.scale;
        camera.x = x - (x - camera.x) * change;
        camera.y = y - (y - camera.y) * change;
        camera.scale = scale;
        applyCamera();
    }
    function center(p) {
        camera.scale = Math.max(camera.scale, fit, 1);
        camera.x = width / 2 - p.x * camera.scale;
        camera.y = height / 2 - p.y * camera.scale;
        applyCamera();
    }

    const dust = $("sky-dust");
    svg("rect", { x:-worldWidth, y:-worldHeight, width:worldWidth*3, height:worldHeight*3, fill:"url(#sky-grid)" }, dust);
    for (let i = 1; i <= 420; i++) {
        const x = ((i * .61803398875) % 1) * worldWidth;
        const y = ((i * i * .41421356237) % 1) * worldHeight;
        svg("circle", { cx:x, cy:y, r:i % 7 === 0 ? 1.35 : .75, fill:"#dddfe9", opacity:.18 + (i % 5) * .11 }, dust);
    }
    function preview(p, star) {
        const tip = $("star-tip");
        tip.replaceChildren();
        element("strong", p.name, tip);
        element("span", [p.artist, p.album, p.categoryLabel].filter(Boolean).join(" · "), tip);
        tip.hidden = false;
        const frame = $("sky").getBoundingClientRect();
        const point = star.getBoundingClientRect();
        tip.style.left = Math.max(5, Math.min(frame.width-tip.offsetWidth-5, point.left-frame.left)) + "px";
        tip.style.top = Math.max(5, Math.min(frame.height-tip.offsetHeight-5, point.top-frame.top-tip.offsetHeight-6)) + "px";
    }
    function hidePreview() { $("star-tip").hidden = true; }

    for (const [category, members] of groups) {
        const index = categoryOrder.indexOf(category);
        const left = (index % 3) * regionWidth;
        const top = Math.floor(index / 3) * regionHeight + 46 + [12, 0, 24][index % 3];
        const region = svg("g", { "data-color":category, class:"sky-region" }, $("sky-regions"));
        regions.set(category, region);
        svg("ellipse", {cx:left+regionWidth/2, cy:top+regionHeight*.47, rx:regionWidth*.44, ry:regionHeight*.36,
            transform:`rotate(-17 ${left+regionWidth/2} ${top+regionHeight*.47})`}, region);
        svg("text", { x:left+regionWidth/2, y:top+4 }, region).textContent = members[0].categoryLabel.toLocaleUpperCase("pt-PT");
        members.forEach(p => {
            const star = svg("g", { class:"sky-star", role:"button", tabindex:0, "data-color":category,
                "aria-label":p.name + " · " + p.artist + " · " + p.categoryLabel, transform:`translate(${p.x} ${p.y})` }, $("sky-stars"));
            svg("circle", {r:21, class:"hit"}, star);
            svg("circle", {r:15, class:"halo"}, star);
            svg("circle", {r:8, class:"ring"}, star);
            svg("circle", {r:4, class:"core"}, star);
            const label = svg("text", {y:32}, star);
            label.textContent = p.name.length > 21 ? p.name.slice(0,20) + "…" : p.name;
            starElements.set(p.id, star);
            star.addEventListener("click", () => choose(p));
            star.addEventListener("keydown", e => {
                if (e.key === "Enter" || e.key === " ") { e.preventDefault(); choose(p); }
            });
            star.addEventListener("pointerenter", () => preview(p,star));
            star.addEventListener("pointerleave", hidePreview);
            star.addEventListener("focus", () => {
                if (star.matches(":focus-visible")) center(p);
                preview(p,star);
            });
            star.addEventListener("blur", hidePreview);

            const button = element("button", "", $("atlas-list"));
            button.type = "button";
            button.dataset.color = category;
            element("b", p.name, button);
            element("span", [p.artist,p.album,p.categoryLabel].filter(Boolean).join(" · "), button);
            button.addEventListener("click", () => choose(p));
            listButtons.set(p.id,button);
        });
    }

    // Link adjacent members of each shared metadata bucket instead of building a dense clique.
    const previous = new Map();
    function connect(p, key, reason) {
        const other = previous.get(key);
        previous.set(key,p);
        if (!other) return;
        const pair = other.id + "-" + p.id;
        let edge = edges.get(pair);
        if (!edge) {
            const line = svg("line", {x1:other.x,y1:other.y,x2:p.x,y2:p.y}, $("sky-edges"));
            edge = {a:other,b:p,line,reasons:[]};
            edges.set(pair,edge);
            p.links.push(edge);
            other.links.push(edge);
        }
        edge.reasons.push(reason);
    }
    for (const p of tones) {
        connect(p,"category:"+p.category,"Categoria · "+p.categoryLabel);
        if (normalize(p.amplifier)) connect(p,"amp:"+normalize(p.amplifier),"Amplificador · "+p.amplifier);
        const names = new Set();
        for (const effect of p.effects) {
            const name = normalize(effect.name);
            if (!effect.isEnabled || !name || names.has(name)) continue;
            names.add(name);
            connect(p,"effect:"+name,"Pedal · "+effect.name);
        }
    }

    for (const field of form.elements) {
        if (field.type === "checkbox") field.checked = query.get(field.name) === "1";
        else field.value = query.get(field.name) || "";
    }
    const compactFilters = window.matchMedia("(max-width: 700px)");
    function sizeFilters() { $("atlas-options").open = !compactFilters.matches; }
    sizeFilters();
    compactFilters.addEventListener("change", sizeFilters);
    let mode = query.get("view") === "list" ? "list" : "map";
    let chosen = byId.get(Number(query.get("preset"))) || tones.find(p=>p.isFeatured) || tones[0];
    let visible = new Set();
    function updateAddress() {
        const params = new URLSearchParams(new FormData(form));
        for (const key of [...params.keys()]) if (!params.get(key)) params.delete(key);
        if (chosen) params.set("preset",chosen.id);
        if (mode === "list") params.set("view","list");
        const target = location.pathname + (params.size ? "?" + params : "");
        history.replaceState(null,"",target);
        $("atlas-inspector").querySelector('[name="returnUrl"]').value = target;
    }
    function choose(p) {
        chosen = p;
        hidePreview();
        const panel = $("atlas-inspector");
        panel.hidden = !p;
        const neighbors = new Set(p?.links.map(edge => edge.a === p ? edge.b.id : edge.a.id));
        if (p) {
            panel.dataset.color = p.category;
            $("sky-edges").dataset.color = p.category;
        }
        for (const [id,star] of starElements) {
            const active = id === p?.id;
            star.classList.toggle("is-distant", Boolean(p) && !active && !neighbors.has(id));
            star.setAttribute("aria-pressed", String(active));
            listButtons.get(id).setAttribute("aria-pressed",String(active));
        }
        for (const edge of edges.values()) edge.line.classList.toggle("selected", edge.a===p || edge.b===p);
        if (p) {
            $("chosen-name").textContent = p.name;
            $("chosen-art").src = p.artworkUrl;
            $("chosen-category").textContent = p.categoryLabel;
            $("chosen-category").dataset.color = p.category;
            $("chosen-source").textContent = p.source;
            $("chosen-artist").textContent = p.artist;
            $("chosen-desc").textContent = p.description;
            const specs = $("chosen-specs");
            specs.replaceChildren();
            for (const [label,value] of [["Álbum",p.album],["Música",p.song],["Ganho",p.gain+" / 10"],["Amplificador",p.amplifier],
                ["Efeitos",p.effects.map(e => e.name + (e.isEnabled ? "" : " (desativado)")).join(" → ") || "Sem pedais"]]) {
                if (value) { element("dt",label,specs); element("dd",value,specs); }
            }
            $("chosen-details").href = p.url;
            $("chosen-chain").href = p.url + "#explorar-cadeia";
            panel.querySelector('[name="id"]').value = p.id;
            $("chosen-favorite").setAttribute("aria-pressed",String(p.isFavorite));
            $("chosen-favorite").querySelector("span").textContent = p.isFavorite ? "Remover dos favoritos" : "Adicionar aos favoritos";
            const related = $("chosen-related");
            related.replaceChildren();
            for (const edge of p.links) {
                const other = edge.a===p ? edge.b : edge.a;
                if (!visible.has(other.id)) continue;
                const item = element("li","",related);
                const link = element("button",other.name,item);
                link.type="button";
                link.onclick=()=>{center(other);choose(other);};
                element("small",edge.reasons.join(" / "),item);
            }
            if (!related.children.length) element("li","Sem ligações nesta seleção.",related);
        }
        updateAddress();
    }
    function render(locate=false) {
        const f = form.elements;
        const count = [f.category.value, f.artist.value, f.album.value, f.source.value, f.favorites.checked].filter(Boolean).length;
        $("atlas-filter-count").textContent = count ? String(count) : "";
        const q = normalize(f.q.value);
        const matches = tones.filter(p=>(!q || p.searchText.includes(q)) && (!f.category.value || p.category===f.category.value)
            && (!f.artist.value || p.artist===f.artist.value) && (!f.album.value || p.album===f.album.value)
            && (!f.source.value || p.source===f.source.value) && (!f.favorites.checked || p.isFavorite));
        visible = new Set(matches.map(p=>p.id));
        for (const p of tones) {
            const show = visible.has(p.id);
            starElements.get(p.id).style.display = show ? "" : "none";
            listButtons.get(p.id).hidden = !show;
        }
        for (const [category,region] of regions) region.style.display = groups.get(category).some(p=>visible.has(p.id)) ? "" : "none";
        for (const edge of edges.values()) edge.line.style.display = visible.has(edge.a.id) && visible.has(edge.b.id) ? "" : "none";
        $("atlas-count").textContent = matches.length + " de " + tones.length + " presets";
        $("atlas-heading").textContent = mode==="list" ? "Lista de presets" : "Mapa de tons";
        $("atlas-empty").hidden = matches.length>0;
        $("jump-selection").hidden = !matches.length;
        $("sky").hidden = mode!=="map" || !matches.length;
        $("atlas-list").hidden = mode!=="list" || !matches.length;
        document.querySelectorAll("[data-mode]").forEach(b=>b.setAttribute("aria-pressed",String(b.dataset.mode===mode)));
        choose(visible.has(chosen?.id) ? chosen : matches[0]);
        if (locate && chosen) center(chosen);
    }
    function mapPoint(e) {
        return new DOMPoint(e.clientX,e.clientY).matrixTransform(map.getScreenCTM().inverse());
    }
    const panKeys = { ArrowLeft: [48, 0], ArrowRight: [-48, 0], ArrowUp: [0, 48], ArrowDown: [0, -48] };
    map.addEventListener("keydown", event => {
        const delta = panKeys[event.key];
        if (!delta || event.altKey || event.ctrlKey || event.metaKey) return;
        event.preventDefault();
        hidePreview();
        camera.x += delta[0];
        camera.y += delta[1];
        applyCamera();
    });
    let drag=null;
    map.addEventListener("pointerdown", e=>{
        if (e.button!==0 || e.target.closest(".sky-star") || drag) return;
        const start=mapPoint(e);
        drag={id:e.pointerId,start,x:camera.x,y:camera.y};
        map.setPointerCapture(e.pointerId);
        hidePreview();
    });
    map.addEventListener("pointermove",e=>{
        if (drag?.id !== e.pointerId) return;
        if (!e.buttons) { drag=null; return; }
        const point=mapPoint(e);
        camera.x=drag.x+point.x-drag.start.x;
        camera.y=drag.y+point.y-drag.start.y;
        applyCamera();
    });
    function finishDrag(e) {
        if (drag?.id === e.pointerId) drag = null;
    }
    map.addEventListener("pointerup",finishDrag);
    map.addEventListener("pointercancel",finishDrag);
    map.addEventListener("lostpointercapture",finishDrag);
    map.addEventListener("wheel",e=>{
        e.preventDefault();
        const point=mapPoint(e); zoom(e.deltaY<0?1.15:1/1.15,point.x,point.y); hidePreview();
    },{passive:false});
    document.querySelectorAll("[data-zoom]").forEach(b=>b.onclick=()=>{
        hidePreview();
        if(b.dataset.zoom==="reset") resetCamera(); else zoom(b.dataset.zoom==="in"?1.3:1/1.3);
    });
    form.addEventListener("input",()=>render(true));
    form.addEventListener("submit",e=>{e.preventDefault();render(true);});
    $("atlas-clear").onclick=()=>{form.reset();resetCamera();render();};
    document.querySelectorAll("[data-mode]").forEach(b=>b.onclick=()=>{mode=b.dataset.mode;render();});
    atlas.hidden=false;
    document.querySelector(".view-switch").hidden=false;
    measure();
    resetCamera();
    render(width < 620 || query.has("q") || query.has("preset"));
    new ResizeObserver(() => {
        if (!map.clientWidth || (map.clientWidth===width && map.clientHeight===height)) return;
        measure();
        resetCamera();
        if (width < 620 && chosen) center(chosen);
    }).observe(map);
})();
