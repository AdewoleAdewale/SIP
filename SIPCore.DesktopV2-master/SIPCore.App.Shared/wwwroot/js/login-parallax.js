// wwwroot/js/login-parallax.js
// Eases two elements toward the pointer position for a soft parallax "drag" feel.
// Loaded via Blazor JS isolation (JS.InvokeAsync<IJSObjectReference>("import", "./js/login-parallax.js")),
// so it does NOT need to be referenced in index.html / _Host.cshtml.

let raf = null;
let targets = [];
let current = [];
let mouse = { x: 0, y: 0 };
let handler = null;

function loop() {
    targets.forEach((el, i) => {
        if (!el) return;
        const depth = parseFloat(el.dataset.depth || "1");
        const maxShift = parseFloat(el.dataset.maxShift || "30");
        const targetX = mouse.x * maxShift * depth;
        const targetY = mouse.y * maxShift * depth;

        // Simple lerp — the 0.06 factor is what makes it trail the cursor instead of snapping.
        current[i].x += (targetX - current[i].x) * 0.06;
        current[i].y += (targetY - current[i].y) * 0.06;

        el.style.transform = `translate3d(${current[i].x.toFixed(2)}px, ${current[i].y.toFixed(2)}px, 0)`;
    });
    raf = requestAnimationFrame(loop);
}

export function init(ids) {
    dispose(); // guard against double-init on Blazor re-render

    targets = ids.map(id => document.getElementById(id)).filter(Boolean);
    current = targets.map(() => ({ x: 0, y: 0 }));

    handler = function (e) {
        const w = window.innerWidth, h = window.innerHeight;
        mouse.x = (e.clientX / w) * 2 - 1; // -1 .. 1
        mouse.y = (e.clientY / h) * 2 - 1;
    };

    window.addEventListener("pointermove", handler, { passive: true });
    if (!raf) raf = requestAnimationFrame(loop);
}

export function dispose() {
    if (handler) window.removeEventListener("pointermove", handler);
    if (raf) cancelAnimationFrame(raf);
    raf = null;
    targets = [];
    current = [];
    handler = null;
}