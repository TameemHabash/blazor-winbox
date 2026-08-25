# Blazor Winbox Repository Guide

## Overview

`Blazor.Winbox` is a .NET 6 Razor class library that exposes WinBox.js browser
windows as Blazor components. It supports Blazor WebAssembly; Blazor Server is
not a supported target because the implementation uses synchronous in-process
JavaScript interop.

The solution contains:

- `Blazor.Winbox/`: the reusable component library and packaged static assets.
- `Samples/Blazor.Winbox.Wasm/`: a WebAssembly application demonstrating the
  library.

## Architecture

- `IWindowManager` is the public API for opening windows and invoking WinBox
  operations.
- `WinBoxWindowManager` builds dynamic component `RenderFragment` instances,
  tracks .NET and JavaScript window references by `Guid`, and raises lifecycle
  events.
- `WindowProvider` subscribes to those events and renders all active window
  fragments. It must be placed in the host layout.
- `WindowInstance` combines provider-level `GlobalWindowOptions` with
  per-window `WindowOptions`, exposes window controls to child content through
  a cascading parameter, and handles close callbacks.
- `Window` renders the content element and, after first render, supplies its
  `ElementReference` to the manager to create/mount the WinBox instance.
- `WinBoxWindowReference` exposes a `Task<WindowResult>` backed by
  `TaskCompletionSource`, allowing callers to await a window result.

## JavaScript interop

- `wwwroot/winbox.bundle.min.js` is the vendored WinBox.js bundle.
- `wwwroot/BlazorWinbox.js` defines `window.WinBoxWindowManager`, which creates
  `WinBox` objects and routes close callbacks to .NET.
- The host must load `winbox.bundle.min.js` and `BlazorWinbox.min.js` after
  `_framework/blazor.webassembly.js`.
- The manager casts `IJSRuntime` to `IJSInProcessRuntime` and stores
  `IJSInProcessObjectReference` objects. Do not change this to server-oriented
  patterns without redesigning the runtime constraint.
- JavaScript callbacks use `DotNetObjectReference<WindowInstance>` and
  `[JSInvokable]` methods. Keep JavaScript method/property names aligned with
  their C# counterparts.

## Configuration and use

- Register the service with `builder.Services.AddBlazorWinbox()`.
- Add `<WindowProvider />` once in the application layout; pass
  `GlobalWindowOptions` there for shared defaults.
- Open typed components with `IWindowManager.Open<TComponent>()`. Supply
  component parameters through `WindowParameters`.
- Use `OpenReValAsync<TComponent>()` to await a `WindowResult`; child content
  can close through its cascaded `WindowInstance`.

## Coding conventions

- Use the `BlazorWinbox` namespace in the library.
- Keep Razor markup and component logic in matching `.razor` and `.razor.cs`
  partial files.
- Public types and members use PascalCase. Private fields use an underscore
  prefix; existing local variables often use an `x` prefix.
- Nullable reference analysis is disabled, so preserve explicit null guards and
  follow nearby null-handling style.
- Preserve the public API and XML documentation for package consumers.

## State and lifecycle constraints

- `WindowProvider` owns rendered window state. Do not introduce a second
  competing window collection.
- Window options follow per-instance-over-global precedence. Preserve this when
  extending options.
- The provider uses keyed render fragments and fixed cascading values to avoid
  unnecessary rerenders of unchanged windows.
- Ensure every close path completes the result, raises the provider removal
  event, and removes both managed reference entries as appropriate.

## Dependencies and validation

- Both projects target `net6.0`.
- The library references `Microsoft.AspNetCore.Components.Web` 6.0.9.
- The sample uses `Microsoft.AspNetCore.Components.WebAssembly` and its
  development server, both 6.0.9.
- No automated test project currently exists. Validate library changes by
  building the solution and manually exercising the sample's open, control,
  close, and return-value flows.
- Logging, authentication, authorization, and custom error-boundary handling
  are not currently implemented; do not imply that they exist in documentation
  or APIs.
