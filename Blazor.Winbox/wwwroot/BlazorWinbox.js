/**
 * Blazor.Winbox - JavaScript interop module for WinBox.js
 *
 * This module is the single place where the wrapper talks to WinBox.js. It is
 * imported on demand from .NET (IJSRuntime.InvokeAsync<IJSObjectReference>("import", ...)),
 * lazily bootstraps the vendored WinBox bundle and keeps one registry entry per
 * open window so that .NET only ever has to pass a window id around.
 *
 * WinBox.js v0.2.82 - Apache-2.0 - https://github.com/nextapps-de/winbox
 */

/** @type {Map<string, {id: string, dotnet: object, win: object, closed: boolean, closing: boolean}>} */
const registry = new Map();

/** WinBox instance methods that .NET is allowed to invoke through `invoke()`. */
const METHODS = new Set([
    "mount", "unmount", "setTitle", "setIcon", "setBackground", "setUrl",
    "focus", "blur", "hide", "show", "minimize", "maximize", "fullscreen",
    "restore", "move", "resize", "addClass", "removeClass", "toggleClass",
    "removeControl"
]);

let bundlePromise = null;

/** Resolves an asset that ships next to this module, independent of <base href>. */
function assetUrl(name) {
    return new URL(name, import.meta.url).href;
}

function loadScript(src) {
    return new Promise((resolve, reject) => {
        const el = document.createElement("script");
        el.src = src;
        el.async = false;
        el.onload = () => resolve();
        el.onerror = () => reject(new Error("Blazor.Winbox: unable to load '" + src + "'."));
        document.head.appendChild(el);
    });
}

/**
 * Returns the global WinBox constructor, loading the vendored bundle on first
 * use. Consumers that already reference winbox.bundle.min.js from their host
 * page are detected here and no second copy is fetched.
 */
async function ensureWinBox() {
    if (globalThis.WinBox) {
        return globalThis.WinBox;
    }

    if (!bundlePromise) {
        bundlePromise = loadScript(assetUrl("winbox.bundle.min.js"));
    }

    await bundlePromise;

    if (!globalThis.WinBox) {
        throw new Error("Blazor.Winbox: winbox.bundle.min.js loaded but window.WinBox is undefined.");
    }

    return globalThis.WinBox;
}

/**
 * Projects the readable state of a WinBox instance. Only properties that
 * survive WinBox's closure-compiled dist build are read here - `minwidth`,
 * `maxwidth`, `header` and `overflow` are mangled in the minified bundle and
 * therefore intentionally absent.
 */
function snapshot(win) {
    if (!win) {
        return null;
    }

    return {
        id: win.id,
        title: win.title || "",
        x: win.x,
        y: win.y,
        width: win.width,
        height: win.height,
        top: win.top,
        right: win.right,
        bottom: win.bottom,
        left: win.left,
        index: win.index || 0,
        min: !!win.min,
        max: !!win.max,
        full: !!win.full,
        hidden: !!win.hidden,
        focused: !!win.focused
    };
}

function alive(id) {
    const entry = registry.get(id);
    return entry && !entry.closed && entry.win ? entry : null;
}

/**
 * Calls a .NET callback on a window without waiting for it.
 *
 * `invokeMethodAsync` returns a promise, so a plain try/catch would only see a
 * synchronous failure and let every rejection escape as an unhandledrejection.
 * Both are absorbed here: a rejection means either that the .NET side is gone
 * (a torn down circuit) or that application code in the callback threw, and
 * Blazor already reports the latter through its own interop error handling.
 *
 * @returns {boolean} whether .NET could be reached at all
 */
function invokeDotNet(entry, method, ...args) {
    if (!entry || entry.closed || !entry.dotnet) {
        return false;
    }

    try {
        const pending = entry.dotnet.invokeMethodAsync(method, ...args);

        if (pending && typeof pending.catch === "function") {
            pending.catch(() => { /* absorbed: see above */ });
        }

        return true;
    } catch (e) {
        return false;
    }
}

function fire(entry, type) {
    invokeDotNet(entry, "OnWindowEvent", type);
}

function destroy(entry) {
    entry.closed = true;
    entry.dotnet = null;
    entry.win = null;
    registry.delete(entry.id);
}

/** Loads WinBox ahead of the first window so that opening is a single round trip. */
export async function preload() {
    await ensureWinBox();
}

/**
 * Creates a WinBox window. Resolves only once the instance exists in the DOM,
 * which is what lets `IWindowManager.OpenAsync` hand back a usable handle with
 * no polling and no race.
 *
 * @param {string} id unique window id, also used as the DOM element id
 * @param {object} options WinBox constructor options
 * @param {object} dotnet DotNetObjectReference receiving the window callbacks
 * @returns {object} the initial window state
 */
export async function create(id, options, dotnet) {
    const WinBox = await ensureWinBox();

    if (registry.has(id)) {
        throw new Error("Blazor.Winbox: a window with id '" + id + "' is already open.");
    }

    const entry = { id: id, dotnet: dotnet, win: null, closed: false, closing: false };
    registry.set(id, entry);

    const params = Object.assign({}, options);
    params.id = id;

    params.onshow = () => fire(entry, "show");
    params.onhide = () => fire(entry, "hide");
    params.onfocus = () => fire(entry, "focus");
    params.onblur = () => fire(entry, "blur");
    params.onminimize = () => fire(entry, "minimize");
    params.onmaximize = () => fire(entry, "maximize");
    params.onfullscreen = () => fire(entry, "fullscreen");
    params.onrestore = () => fire(entry, "restore");
    params.onload = () => fire(entry, "load");

    params.onmove = (x, y) => invokeDotNet(entry, "OnWindowMove", x, y);
    params.onresize = (width, height) => invokeDotNet(entry, "OnWindowResize", width, height);

    // WinBox treats a truthy return as "veto the close". .NET close guards are
    // asynchronous, so the close is always vetoed first and re-issued from .NET
    // through close() below, which sets `closing` to let it through.
    //
    // Vetoing is safe even when the .NET call fails: WinBox re-invokes onclose on
    // every close attempt, so the next click on the toolbar button asks again.
    // Only an unreachable .NET side lets the close through immediately.
    params.onclose = (force) => {
        if (entry.closing) {
            return false;
        }

        return invokeDotNet(entry, "OnWindowCloseRequested", !!force);
    };

    try {
        entry.win = new WinBox(params);
    } catch (e) {
        registry.delete(id);
        throw e;
    }

    return snapshot(entry.win);
}

/**
 * Invokes a WinBox instance method and returns the resulting window state, so
 * that a call such as `resize` refreshes the cached .NET state for free.
 */
export function invoke(id, method, args) {
    const entry = alive(id);
    if (!entry) {
        return null;
    }

    if (!METHODS.has(method)) {
        throw new Error("Blazor.Winbox: unsupported WinBox method '" + method + "'.");
    }

    if (method === "setUrl") {
        // WinBox only attaches an onload handler when it creates the iframe, so it has to be
        // supplied on every setUrl call for the Loaded event to keep working.
        entry.win.setUrl(args[0], () => fire(entry, "load"));
        return snapshot(entry.win);
    }

    entry.win[method].apply(entry.win, args || []);
    return snapshot(entry.win);
}

/** Reads the current window state without changing anything. */
export function state(id) {
    const entry = alive(id);
    return entry ? snapshot(entry.win) : null;
}

/**
 * WinBox's own `hasClass` is inlined away by the closure-compiled dist build,
 * so the class list is read from the window element instead.
 */
export function hasClass(id, className) {
    const entry = alive(id);
    return !!(entry && entry.win.window && entry.win.window.classList.contains(className));
}

/** Adds a custom toolbar control whose click is routed back to .NET. */
export function addControl(id, control) {
    const entry = alive(id);
    if (!entry) {
        return null;
    }

    const className = control["class"];

    entry.win.addControl({
        "class": className,
        image: control.image,
        index: control.index,
        click: () => invokeDotNet(entry, "OnWindowControlClick", className)
    });

    return snapshot(entry.win);
}

/**
 * Closes a window and drops its registry entry. Always forced: the .NET side
 * has already run any close guard by the time this is called.
 */
export function close(id) {
    const entry = registry.get(id);
    if (!entry) {
        return false;
    }

    entry.closing = true;

    try {
        if (entry.win) {
            entry.win.close(true);
        }
    } catch (e) { /* already detached */ }

    destroy(entry);
    return true;
}

/** Ids of every open WinBox window, ordered by focus history (last = topmost). */
export async function stack() {
    const WinBox = await ensureWinBox();
    const windows = (WinBox.stack && WinBox.stack()) || [];
    return windows.map(w => w && w.id).filter(id => !!id);
}
