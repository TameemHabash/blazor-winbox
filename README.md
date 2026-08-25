# Blazor Winbox

Multiple windows for Blazor, wrapping [WinBox.js](https://github.com/nextapps-de/winbox) in Blazor components.

*Windows management and rendering processes were inspired by [MudBlazor](https://mudblazor.com) dialogs*

```csharp
var window = await WindowManager.OpenAsync<Counter>("Counter");

await window.SetTitleAsync("Test");
await window.ResizeAsync(800, 600);
await window.FocusAsync();
```

`OpenAsync` resolves only once the WinBox instance exists in the browser, so the handle it returns
is ready to use — no delay, no polling, no race.

![Preview](./Docs/BlazorWinbox.gif)

---

## Contents

- [Compatibility](#compatibility)
- [Getting started](#getting-started)
- [Opening windows](#opening-windows)
- [Controlling a window](#controlling-a-window)
- [Window state](#window-state)
- [Events](#events)
- [Window options](#window-options)
- [Returning a value](#returning-a-value)
- [Close guards](#close-guards)
- [Themes and control classes](#themes-and-control-classes)
- [Global defaults](#global-defaults)
- [WinBox API coverage](#winbox-api-coverage)
- [Migrating from 0.2.x](#migrating-from-02x)

---

## Compatibility

| | |
|---|---|
| Target framework | `net9.0` |
| WinBox.js | 0.2.82 (vendored) |
| Blazor WebAssembly | supported |
| Blazor Server / interactive render modes | supported since v1.0 — all interop is asynchronous |

---

## Getting started

### 1. Install

```bash
dotnet add package Blazor.Winbox
```

The [NuGet package page](https://www.nuget.org/packages/Blazor.Winbox/) has the other install commands.

### 2. Import the namespace

```razor
@* _Imports.razor *@
@using BlazorWinbox
```

### 3. Register the service

```csharp
using BlazorWinbox;

builder.Services.AddBlazorWinbox();
```

### 4. Add the provider to your layout

```razor
@* MainLayout.razor *@
<WindowProvider />
```

That is all. **No `<script>` references are needed** — the library imports its own ES module and
loads `winbox.bundle.min.js` on demand. Only the optional themes are linked by hand:

```html
<link href="_content/Blazor.Winbox/css/themes/modern.min.css" rel="stylesheet" />
```

---

## Opening windows

Inject the manager:

```razor
@inject IWindowManager WindowManager
```

```csharp
// A window hosting a Blazor component
var window = await WindowManager.OpenAsync<Counter>("Counter");

// ...with component parameters and options
var window = await WindowManager.OpenAsync<CustomerWindow>(
    "Customer",
    new WindowParameters { { nameof(CustomerWindow.CustomerId), 42 } },
    new WindowOptions { Width = "600", Height = "400" });

// A window whose type is only known at runtime
var window = await WindowManager.OpenAsync(componentType, "Report");

// A window with no Blazor content — no WindowProvider needed
var window = await WindowManager.OpenAsync(new WindowOptions
{
    Title = "Docs",
    Url   = "https://example.com",
    Width = "70%"
});

// Open and wait for the result in one call
WindowResult result = await WindowManager.OpenAndWaitAsync<ConfirmWindow>("Confirm");
```

Component windows can wrap their content in `<Window>` to bind the title bar to component state.
It is optional since v1.0 — a component works unwrapped too.

```razor
<Window Title="@($"Order {OrderId}")">
    <h1>Order @OrderId</h1>
</Window>
```

### Manager-level API

| Member | Description |
|---|---|
| `OpenAsync(WindowOptions)` | Opens a window with no Blazor content |
| `OpenAsync<TComponent>(...)` | Opens a window hosting a component |
| `OpenAsync(Type, ...)` | Same, for a runtime component type |
| `OpenAndWaitAsync<TComponent>(...)` | Opens a window and awaits its `WindowResult` |
| `Windows` | Every window this manager has open |
| `TryGetWindow(Guid, out IWindowHandle)` | Looks a window up by id |
| `GetStackAsync()` | `WinBox.stack()` — open windows in focus order, last is on top |
| `CloseAllAsync(force)` | Closes every window, returns how many closed |
| `PreloadAsync()` | Loads the WinBox assets up front (`WindowProvider` does this for you) |
| `GlobalOptions` | Defaults applied to every window |

---

## Controlling a window

Every method on `IWindowHandle` maps to a WinBox instance method and returns the refreshed
[`WindowState`](#window-state), so a call never needs a follow-up read.

| `IWindowHandle` | WinBox |
|---|---|
| `MountAsync(ElementReference)` | `mount(src)` |
| `UnmountAsync(ElementReference?)` | `unmount(dest)` |
| `MoveAsync(double x, double y)` / `MoveAsync(string, string)` | `move(x, y)` |
| `ResizeAsync(double w, double h)` / `ResizeAsync(string, string)` | `resize(w, h)` |
| `FocusAsync()` | `focus()` |
| `BlurAsync()` | `blur()` |
| `HideAsync()` | `hide()` |
| `ShowAsync()` | `show()` |
| `MinimizeAsync()` | `minimize()` |
| `MaximizeAsync()` | `maximize()` |
| `FullscreenAsync()` | `fullscreen()` |
| `RestoreAsync()` | `restore()` |
| `SetTitleAsync(string)` | `setTitle(title)` |
| `SetIconAsync(string)` | `setIcon(url)` |
| `SetUrlAsync(string)` | `setUrl(url)` |
| `SetBackgroundAsync(string)` | `setBackground(background)` |
| `AddClassAsync(string)` | `addClass(name)` |
| `RemoveClassAsync(string)` | `removeClass(name)` |
| `ToggleClassAsync(string)` | `toggleClass(name)` |
| `HasClassAsync(string)` | `hasClass(name)` |
| `AddControlAsync(WindowControl)` | `addControl(control)` |
| `RemoveControlAsync(string)` | `removeControl(name)` |
| `CloseAsync(WindowResult, force)` | `close(force)` |
| `RefreshStateAsync()` | re-reads the window state |

WinBox's `state` argument is expressed as a pair of methods rather than an optional flag:
`MinimizeAsync()`/`RestoreAsync()` instead of `minimize(true)`/`minimize(false)`.

A window can also be controlled from the component inside it, through the cascaded `WindowInstance`:

```razor
@code {
    [CascadingParameter] public WindowInstance WindowInstance { get; set; }

    private Task MaximizeAsync() => WindowInstance.Window.MaximizeAsync();
}
```

Custom toolbar buttons route their clicks back to .NET:

```csharp
await window.AddControlAsync(new WindowControl
{
    Class   = "wb-help",
    Image   = "img/help.svg",
    OnClick = () => ShowHelp()
});
```

---

## Window state

`IWindowHandle.State` is kept current by every call the handle makes and by the events WinBox
raises, so reading it costs nothing.

| Property | Description |
|---|---|
| `Id` / `WindowId` | The manager's `Guid`, and the DOM id WinBox knows the window by |
| `X`, `Y` | Position in pixels |
| `Width`, `Height` | Size in pixels |
| `Top`, `Right`, `Bottom`, `Left` | Boundaries of the area the window is confined to |
| `Index` | Current z-index |
| `Title` | Current title |
| `IsMinimized`, `IsMaximized`, `IsFullscreen` | State flags |
| `IsHidden`, `IsFocused` | Visibility and focus |
| `IsRestored` | Neither minimized, maximized nor fullscreen |

`IWindowHandle.IsOpen` reports whether the window still exists. Calls on a closed window are
no-ops, so a stored handle never has to be null-checked.

---

## Events

Available both as .NET events on `IWindowHandle` and as callbacks on `WindowOptions`.

| Event | Callback | WinBox |
|---|---|---|
| `Created` | `OnCreate` | raised by the wrapper once the window exists |
| `Focused` | `OnFocus` | `onfocus` |
| `Blurred` | `OnBlur` | `onblur` |
| `Moved` | `OnMove` | `onmove` |
| `Resized` | `OnResize` | `onresize` |
| `Minimized` | `OnMinimize` | `onminimize` |
| `Maximized` | `OnMaximize` | `onmaximize` |
| `EnteredFullscreen` | `OnFullScreen` | `onfullscreen` |
| `Restored` | `OnRestore` | `onrestore` |
| `Shown` | `OnShow` | `onshow` |
| `Hidden` | `OnHide` | `onhide` |
| `Loaded` | `OnLoad` | `onload` (iframe windows) |
| `Closed` | `OnClosed` | raised after the window was removed |
| — | `OnClose` / `OnCloseAsync` | `onclose`, see [close guards](#close-guards) |

```csharp
window.Resized += (_, e) => Console.WriteLine($"{e.Width} x {e.Height}");
window.Closed  += (_, e) => Console.WriteLine($"cancelled: {e.Result.Cancelled}");
```

Callbacks run on the Blazor synchronization context, so they can touch component state directly.
They are not raised for the state a window is *created* in — read `State` after `OpenAsync` instead.

---

## Window options

`WindowOptions` covers every WinBox constructor option.

| Option | WinBox | Notes |
|---|---|---|
| `Id` | `id` | Auto-generated when unset |
| `Index` | `index` | Initial z-index |
| `Root` | `root` | Container element, defaults to `document.body` |
| `Template` | `template` | Custom window layout to clone |
| `Title` | `title` | |
| `Icon` | `icon` | Title bar icon url |
| `Html` | `html` | Raw HTML body — **not sanitized** |
| `Url` | `url` | Loads an iframe into the body |
| `Width`, `Height` | `width`, `height` | `px` and `%` |
| `MinWidth`, `MinHeight` | `minwidth`, `minheight` | |
| `MaxWidth`, `MaxHeight` | `maxwidth`, `maxheight` | |
| `AutoSize` | `autosize` | Size the window to its content |
| `Overflow` | `overflow` | Allow dragging past the viewport border |
| `X`, `Y` | `x`, `y` | `"center"`, `"right"`, `"bottom"`, `px`, `%` |
| `Top`, `Right`, `Bottom`, `Left` | `top`, `right`, `bottom`, `left` | Viewport limits, also used for split screens |
| `Max`, `Min`, `Hidden` | `max`, `min`, `hidden` | Initial state |
| `Modal` | `modal` | |
| `Background` | `background` | Any CSS `background` value |
| `Border` | `border` | |
| `Header` | `header` | Title bar height |
| `Class` | `class` | See [control classes](#themes-and-control-classes) |

`X` and `Y` default to `"center"` — WinBox itself defaults to the top left corner.

> **Bootstrap and `Modal`** — WinBox marks modal windows with the class `modal`, which collides with
> Bootstrap's `.modal { display: none }`. WinBox never sets `display` on `.winbox`, so Bootstrap
> wins and the window is invisible. Add this once to your stylesheet:
>
> ```css
> .winbox.modal { display: block; }
> ```

---

## Returning a value

```razor
@* ConfirmWindow.razor *@
<button @onclick="ConfirmAsync">OK</button>

@code {
    [CascadingParameter] public WindowInstance WindowInstance { get; set; }

    private Task ConfirmAsync() => WindowInstance.CloseAsync(WindowResult.Ok(true));
}
```

```csharp
WindowResult result = await WindowManager.OpenAndWaitAsync<ConfirmWindow>("Confirm");

if (!result.Cancelled && result.GetData<bool>())
{
    Delete();
}
```

`IWindowHandle.Result` exposes the same task, so a caller can keep using the window and observe the
result later. Closing a window from the toolbar always produces a cancelled result.

---

## Close guards

Both guards run and either can veto the close by returning `false`.

```csharp
new WindowOptions
{
    OnClose      = () => !_hasUnsavedChanges,
    OnCloseAsync = async () => await Confirm.AskAsync("Discard changes?")
}
```

Guards are skipped by `CloseAsync(result, force: true)` and by `DisposeAsync`.

> WinBox's own `onclose` is synchronous and inverted — a truthy return prevents the close. The
> wrapper vetoes the close, evaluates the .NET guards asynchronously and re-issues the close if
> they allow it, which is what makes `OnCloseAsync` possible.

---

## Themes and control classes

Anything passed in `Class` lands on the window element.

**Themes** — link the stylesheet, then use the class:

```html
<link href="_content/Blazor.Winbox/css/themes/modern.min.css" rel="stylesheet" />
<link href="_content/Blazor.Winbox/css/themes/white.min.css" rel="stylesheet" />
```

```csharp
new WindowOptions { Class = "modern" }
```

**Control classes** — settable at creation and toggleable over the window's lifetime:

`no-animation`, `no-shadow`, `no-header`, `no-min`, `no-max`, `no-full`, `no-close`, `no-resize`, `no-move`

```csharp
await window.AddClassAsync("no-resize");
await window.ToggleClassAsync("no-move");
```

**Utility classes** for content inside a window: `wb-hide` (hidden when mounted in a window) and
`wb-show` (hidden when not).

### Static assets

Everything WinBox ships is served from `_content/Blazor.Winbox/`:

| Path | |
|---|---|
| `winbox.bundle.min.js` | The bundle, loaded automatically |
| `js/winbox.min.js`, `css/winbox.min.css` | Standalone builds, if you prefer to link them yourself |
| `css/themes/modern.min.css`, `css/themes/white.min.css` | Themes |
| `img/*.svg` | Toolbar icons, for custom controls and templates |

---

## Global defaults

```razor
<WindowProvider GlobalWindowsOptions="@(new GlobalWindowOptions { Class = "modern", Border = "4" })" />
```

or, when no provider is used:

```csharp
builder.Services.AddBlazorWinbox(options =>
{
    options.Class = "modern";
    options.Border = "4";
});
```

Per-window options win over the defaults. `Class` is the exception: the global and per-window class
lists are concatenated.

---

## WinBox API coverage

Everything in the WinBox 0.2.82 API is exposed, with three documented exceptions.

| Not exposed | Why |
|---|---|
| `hasClass` on the WinBox instance | The closure-compiled dist build inlines it away, so it is not callable. `HasClassAsync` reads the window element's class list instead — same result. |
| `minwidth`, `minheight`, `maxwidth`, `maxheight`, `header`, `overflow` as *readable* properties | The same build renames these instance fields, so they cannot be read back. They are fully supported as **options**; only reading them after creation is unavailable. `WindowState` therefore reports the properties that survive minification. |
| `oncreate`'s ability to mutate the options | WinBox invokes `oncreate` synchronously while constructing the window. .NET callbacks are asynchronous, so the wrapper raises `Created` right after construction instead — observable, but too late to rewrite the options. |

Everything else — `WinBox.stack()`, `root`, `template`, `addControl`/`removeControl`, `mount`/`unmount`,
`setUrl`, `overflow`, the split screen boundaries, all lifecycle callbacks — is available.

---

## Migrating from 0.2.x

The 0.2.x API still compiles and works. It is marked `[Obsolete]` and forwards to the async API.

**Recommended changes**

| 0.2.x | 1.0 |
|---|---|
| `WindowManager.Open<T>(...)` | `await WindowManager.OpenAsync<T>(...)` |
| `await WindowManager.OpenReValAsync<T>(...)` | `await WindowManager.OpenAndWaitAsync<T>(...)` → `WindowResult` |
| `WindowManager.SetTitle(id, title)` | `await window.SetTitleAsync(title)` |
| `WindowInstance.Maximize()` | `await WindowInstance.Window.MaximizeAsync()` |

**Remove from your host page** — the library loads these itself now:

```html
<script src="_content/Blazor.Winbox/winbox.bundle.min.js"></script>
<script src="_content/Blazor.Winbox/BlazorWinbox.min.js"></script>
```

`BlazorWinbox.min.js` is still shipped as a no-op shim so existing pages do not 404; it logs a
notice asking you to remove the tags.

**Behaviour changes to be aware of**

- `MinWidth`, `MinHeight`, `MaxWidth`, `MaxHeight` and `AutoSize` **now work**. They were serialized
  as `minWidth`, `autoSize` and so on, which WinBox ignored. Windows that silently ignored these
  options before will start honouring them.
- Global and per-window `Class` values are now joined with a space; previously they were
  concatenated directly (`"a"` + `"b"` became `"ab"`).
- `WindowResult.Ok<T>(value)` now records `typeof(T)` in `DataType` instead of `null`.
- `WinBoxWindowManager` no longer requires `IJSInProcessRuntime`, so Blazor Server works.
- The DOM id of a window is now `winbox-{guid:N}` rather than the bare `{guid:N}`.
- `BasicWindowOptions.CreateCopy`, `XCloseHandlerName`, `OnCloseHandlerName`,
  `BlazorWindowInstanceReference` and `WinBoxWindowManager.CreateReference` are obsolete no-ops.
- `WindowOptions.OnMove` / `OnResize` are now driven by real WinBox events. They were previously
  invoked locally before the interop call and never fired for user-initiated drags.

---

## Sample

`Samples/Blazor.Winbox.Wasm` is a runnable WebAssembly app covering both the classic component flow
and the async API — events, live state, custom controls, close guards, url and HTML windows, themes
and `WinBox.stack()`.

```bash
dotnet run --project Samples/Blazor.Winbox.Wasm
```

---

## License

Blazor.Winbox is released under the license in [LICENSE](./LICENSE).
The vendored WinBox.js is Apache-2.0 — see [Docs/WINBOX-LICENSE.txt](./Docs/WINBOX-LICENSE.txt).
