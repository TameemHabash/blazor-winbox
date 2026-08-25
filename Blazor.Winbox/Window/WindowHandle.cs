using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using System.ComponentModel;
using System.Globalization;

namespace BlazorWinbox;

/// <summary>
/// The default <see cref="IWindowHandle"/> implementation, backed by a single WinBox instance.
/// </summary>
/// <remarks>
/// Instances are created by <see cref="WinBoxWindowManager"/>; application code receives them
/// through <see cref="IWindowHandle"/> and never constructs one directly. The type is public
/// because it exposes the <see cref="JSInvokableAttribute"/> callbacks WinBox routes its events
/// through.
/// </remarks>
public sealed class WindowHandle : IWindowHandle, IWindowReference
{
    private readonly TaskCompletionSource<WindowResult> _resultCompletion =
        new(TaskCreationOptions.RunContinuationsAsynchronously);

    private readonly TaskCompletionSource<WindowHandle> _createdCompletion =
        new(TaskCreationOptions.RunContinuationsAsynchronously);

    private readonly WinBoxInterop _interop;
    private readonly Action<WindowHandle, WindowResult> _onClosed;
    private readonly Dictionary<string, Action> _controls = new(StringComparer.Ordinal);

    private DotNetObjectReference<WindowHandle> _selfReference;
    private WindowState _state = WindowState.Empty;
    private bool _ready;
    private bool _closing;
    private bool _closed;

    internal WindowHandle(
        Guid id,
        string windowId,
        WindowOptions options,
        WinBoxInterop interop,
        Action<WindowHandle, WindowResult> onClosed)
    {
        Id = id;
        WindowId = windowId;
        Options = options;
        _interop = interop;
        _onClosed = onClosed;
        _selfReference = DotNetObjectReference.Create(this);
    }

    /// <inheritdoc />
    public Guid Id { get; }

    /// <inheritdoc />
    public string WindowId { get; }

    /// <inheritdoc />
    public WindowOptions Options { get; }

    /// <inheritdoc />
    public WindowState State => _state;

    /// <inheritdoc />
    public bool IsOpen => _ready && !_closed;

    /// <inheritdoc />
    public Task<WindowResult> Result => _resultCompletion.Task;

    /// <summary>Completes once the WinBox instance exists in the browser.</summary>
    internal Task<WindowHandle> CreatedTask => _createdCompletion.Task;

    /// <inheritdoc />
    public event EventHandler Created;

    /// <inheritdoc />
    public event EventHandler Focused;

    /// <inheritdoc />
    public event EventHandler Blurred;

    /// <inheritdoc />
    public event EventHandler<WindowMovedEventArgs> Moved;

    /// <inheritdoc />
    public event EventHandler<WindowResizedEventArgs> Resized;

    /// <inheritdoc />
    public event EventHandler Minimized;

    /// <inheritdoc />
    public event EventHandler Maximized;

    /// <inheritdoc />
    public event EventHandler EnteredFullscreen;

    /// <inheritdoc />
    public event EventHandler Restored;

    /// <inheritdoc />
    public event EventHandler Shown;

    /// <inheritdoc />
    public event EventHandler Hidden;

    /// <inheritdoc />
    public event EventHandler Loaded;

    /// <inheritdoc />
    public event EventHandler<WindowClosedEventArgs> Closed;

    #region creation

    /// <summary>
    /// Creates the WinBox instance. Called once, either straight from the manager for a window
    /// without Blazor content, or by <see cref="WindowInstance"/> after its host element rendered.
    /// </summary>
    internal async Task CreateAsync(ElementReference? mount, CancellationToken cancellationToken)
    {
        if (_ready || _closed)
        {
            return;
        }

        try
        {
            if (mount.HasValue)
            {
                Options.MountElement = mount;
            }

            WindowState xState = await _interop
                .CreateAsync(WindowId, Options, _selfReference, cancellationToken)
                .ConfigureAwait(false);

            _state = xState ?? WindowState.Empty;
            _ready = true;

            Options.OnCreate?.Invoke();
            Created?.Invoke(this, EventArgs.Empty);

            _createdCompletion.TrySetResult(this);
        }
        catch (Exception xException)
        {
            _createdCompletion.TrySetException(xException);

            // Callers of the obsolete Open<T> never await creation, and an unawaited faulted task
            // would resurface later as an unobserved task exception. Observing it here does not
            // stop OpenAsync from rethrowing it.
            _ = _createdCompletion.Task.Exception;

            Complete(WindowResult.Cancel());
            throw;
        }
    }

    #endregion

    #region WinBox instance methods

    /// <inheritdoc />
    public Task<WindowState> MountAsync(ElementReference element, CancellationToken cancellationToken = default) =>
        InvokeAsync("mount", new object[] { element }, cancellationToken);

    /// <inheritdoc />
    public Task<WindowState> UnmountAsync(ElementReference? destination = null, CancellationToken cancellationToken = default) =>
        InvokeAsync("unmount", new object[] { destination }, cancellationToken);

    /// <inheritdoc />
    public Task<WindowState> MoveAsync(double x, double y, CancellationToken cancellationToken = default) =>
        InvokeAsync("move", new object[] { x, y }, cancellationToken);

    /// <inheritdoc />
    public Task<WindowState> MoveAsync(string x, string y, CancellationToken cancellationToken = default) =>
        InvokeAsync("move", new object[] { x, y }, cancellationToken);

    /// <inheritdoc />
    public Task<WindowState> ResizeAsync(double width, double height, CancellationToken cancellationToken = default) =>
        InvokeAsync("resize", new object[] { width, height }, cancellationToken);

    /// <inheritdoc />
    public Task<WindowState> ResizeAsync(string width, string height, CancellationToken cancellationToken = default) =>
        InvokeAsync("resize", new object[] { width, height }, cancellationToken);

    /// <inheritdoc />
    public Task<WindowState> FocusAsync(CancellationToken cancellationToken = default) =>
        InvokeAsync("focus", Array.Empty<object>(), cancellationToken);

    /// <inheritdoc />
    public Task<WindowState> BlurAsync(CancellationToken cancellationToken = default) =>
        InvokeAsync("blur", Array.Empty<object>(), cancellationToken);

    /// <inheritdoc />
    public Task<WindowState> HideAsync(CancellationToken cancellationToken = default) =>
        InvokeAsync("hide", Array.Empty<object>(), cancellationToken);

    /// <inheritdoc />
    public Task<WindowState> ShowAsync(CancellationToken cancellationToken = default) =>
        InvokeAsync("show", Array.Empty<object>(), cancellationToken);

    /// <inheritdoc />
    public Task<WindowState> MinimizeAsync(CancellationToken cancellationToken = default) =>
        InvokeAsync("minimize", Array.Empty<object>(), cancellationToken);

    /// <inheritdoc />
    public Task<WindowState> MaximizeAsync(CancellationToken cancellationToken = default) =>
        InvokeAsync("maximize", Array.Empty<object>(), cancellationToken);

    /// <inheritdoc />
    public Task<WindowState> FullscreenAsync(CancellationToken cancellationToken = default) =>
        InvokeAsync("fullscreen", Array.Empty<object>(), cancellationToken);

    /// <inheritdoc />
    public Task<WindowState> RestoreAsync(CancellationToken cancellationToken = default) =>
        InvokeAsync("restore", Array.Empty<object>(), cancellationToken);

    /// <inheritdoc />
    public Task<WindowState> SetTitleAsync(string title, CancellationToken cancellationToken = default)
    {
        Options.Title = title;
        return InvokeAsync("setTitle", new object[] { title ?? string.Empty }, cancellationToken);
    }

    /// <inheritdoc />
    public Task<WindowState> SetIconAsync(string url, CancellationToken cancellationToken = default)
    {
        Options.Icon = url;
        return InvokeAsync("setIcon", new object[] { url }, cancellationToken);
    }

    /// <inheritdoc />
    public Task<WindowState> SetUrlAsync(string url, CancellationToken cancellationToken = default)
    {
        Options.Url = url;
        return InvokeAsync("setUrl", new object[] { url }, cancellationToken);
    }

    /// <inheritdoc />
    public Task<WindowState> SetBackgroundAsync(string background, CancellationToken cancellationToken = default)
    {
        Options.Background = background;
        return InvokeAsync("setBackground", new object[] { background }, cancellationToken);
    }

    /// <inheritdoc />
    public Task<WindowState> AddClassAsync(string className, CancellationToken cancellationToken = default) =>
        InvokeAsync("addClass", new object[] { className }, cancellationToken);

    /// <inheritdoc />
    public Task<WindowState> RemoveClassAsync(string className, CancellationToken cancellationToken = default) =>
        InvokeAsync("removeClass", new object[] { className }, cancellationToken);

    /// <inheritdoc />
    public Task<WindowState> ToggleClassAsync(string className, CancellationToken cancellationToken = default) =>
        InvokeAsync("toggleClass", new object[] { className }, cancellationToken);

    /// <inheritdoc />
    public async Task<bool> HasClassAsync(string className, CancellationToken cancellationToken = default)
    {
        if (!IsOpen)
        {
            return false;
        }

        try
        {
            return await _interop.HasClassAsync(WindowId, className, cancellationToken).ConfigureAwait(false);
        }
        catch (Exception xException) when (WinBoxInterop.IsTeardown(xException))
        {
            return false;
        }
    }

    /// <inheritdoc />
    public async Task<WindowState> AddControlAsync(WindowControl control, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(control);

        if (string.IsNullOrWhiteSpace(control.Class))
        {
            throw new ArgumentException(
                "WindowControl.Class is required: it identifies the control inside the toolbar.",
                nameof(control));
        }

        if (!IsOpen)
        {
            return _state;
        }

        _controls[control.Class] = control.OnClick;

        try
        {
            WindowState xState = await _interop.AddControlAsync(WindowId, control, cancellationToken).ConfigureAwait(false);
            return UpdateState(xState);
        }
        catch (Exception xException) when (WinBoxInterop.IsTeardown(xException))
        {
            return _state;
        }
    }

    /// <inheritdoc />
    public Task<WindowState> RemoveControlAsync(string className, CancellationToken cancellationToken = default)
    {
        if (!string.IsNullOrEmpty(className))
        {
            _controls.Remove(className);
        }

        return InvokeAsync("removeControl", new object[] { className }, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<WindowState> RefreshStateAsync(CancellationToken cancellationToken = default)
    {
        if (!IsOpen)
        {
            return _state;
        }

        try
        {
            WindowState xState = await _interop.GetStateAsync(WindowId, cancellationToken).ConfigureAwait(false);
            return UpdateState(xState);
        }
        catch (Exception xException) when (WinBoxInterop.IsTeardown(xException))
        {
            return _state;
        }
    }

    #endregion

    #region closing

    /// <inheritdoc />
    public Task<bool> CloseAsync(CancellationToken cancellationToken = default) =>
        CloseAsync(WindowResult.Cancel(), false, cancellationToken);

    /// <inheritdoc />
    public async Task<bool> CloseAsync(WindowResult result, bool force = false, CancellationToken cancellationToken = default)
    {
        if (_closed || _closing)
        {
            return true;
        }

        if (!force && !await RunCloseGuardsAsync().ConfigureAwait(false))
        {
            return false;
        }

        _closing = true;

        try
        {
            await _interop.CloseAsync(WindowId, cancellationToken).ConfigureAwait(false);
        }
        finally
        {
            _closing = false;
            Complete(result);
        }

        return true;
    }

    /// <summary>
    /// Runs the configured close guards. Both run; either one can veto the close by returning
    /// <see langword="false"/>.
    /// </summary>
    private async Task<bool> RunCloseGuardsAsync()
    {
        if (Options.OnClose is not null && Options.OnClose() is false)
        {
            return false;
        }

        if (Options.OnCloseAsync is not null && await Options.OnCloseAsync().ConfigureAwait(false) is false)
        {
            return false;
        }
        
        return true;
    }

    /// <summary>
    /// Runs the single teardown path: completes <see cref="Result"/>, notifies the manager so the
    /// render fragment is removed, raises <see cref="Closed"/> and releases the .NET object
    /// reference JavaScript was holding.
    /// </summary>
    private void Complete(WindowResult result)
    {
        if (_closed)
        {
            return;
        }

        _closed = true;
        result ??= WindowResult.Cancel();

        _resultCompletion.TrySetResult(result);
        _createdCompletion.TrySetResult(this);

        _controls.Clear();
        _onClosed?.Invoke(this, result);

        Options.OnClosed?.Invoke(result);
        Closed?.Invoke(this, new WindowClosedEventArgs(result));

        DotNetObjectReference<WindowHandle> xReference = _selfReference;
        _selfReference = null;
        xReference?.Dispose();
    }

    #endregion

    #region JavaScript callbacks

    /// <summary>
    /// Receives the WinBox lifecycle events that carry no payload. Not part of the public API.
    /// </summary>
    /// <param name="type">The WinBox event name.</param>
    [JSInvokable]
    [EditorBrowsable(EditorBrowsableState.Never)]
    public void OnWindowEvent(string type)
    {
        switch (type)
        {
            case "focus":
                _state = _state with { IsFocused = true };
                Raise(Focused, Options.OnFocus);
                break;

            case "blur":
                _state = _state with { IsFocused = false };
                Raise(Blurred, Options.OnBlur);
                break;

            case "minimize":
                _state = _state with { IsMinimized = true, IsMaximized = false };
                Raise(Minimized, Options.OnMinimize);
                break;

            case "maximize":
                _state = _state with { IsMaximized = true, IsMinimized = false };
                Raise(Maximized, Options.OnMaximize);
                break;

            case "fullscreen":
                _state = _state with { IsFullscreen = true };
                Raise(EnteredFullscreen, Options.OnFullScreen);
                break;

            case "restore":
                _state = _state with { IsMinimized = false, IsMaximized = false, IsFullscreen = false };
                if (_ready)
                {
                    Options.OnRestore?.Invoke();
                    Restored?.Invoke(this, EventArgs.Empty);
                }
                break;

            case "hide":
                _state = _state with { IsHidden = true };
                Raise(Hidden, Options.OnHide);
                break;

            case "show":
                _state = _state with { IsHidden = false };
                Raise(Shown, Options.OnShow);
                break;

            case "load":
                if (_ready)
                {
                    Options.OnLoad?.Invoke();
                    Loaded?.Invoke(this, EventArgs.Empty);
                }
                break;
        }
    }

    /// <summary>Receives WinBox's <c>onmove</c> callback. Not part of the public API.</summary>
    /// <param name="x">The new horizontal position in pixels.</param>
    /// <param name="y">The new vertical position in pixels.</param>
    [JSInvokable]
    [EditorBrowsable(EditorBrowsableState.Never)]
    public void OnWindowMove(double x, double y)
    {
        _state = _state with { X = x, Y = y };

        if (!_ready)
        {
            return;
        }

        Options.OnMove?.Invoke(
            x.ToString(CultureInfo.InvariantCulture),
            y.ToString(CultureInfo.InvariantCulture));

        Moved?.Invoke(this, new WindowMovedEventArgs(x, y));
    }

    /// <summary>Receives WinBox's <c>onresize</c> callback. Not part of the public API.</summary>
    /// <param name="width">The new width in pixels.</param>
    /// <param name="height">The new height in pixels.</param>
    [JSInvokable]
    [EditorBrowsable(EditorBrowsableState.Never)]
    public void OnWindowResize(double width, double height)
    {
        _state = _state with { Width = width, Height = height };

        if (!_ready)
        {
            return;
        }

        Options.OnResize?.Invoke(
            width.ToString(CultureInfo.InvariantCulture),
            height.ToString(CultureInfo.InvariantCulture));

        Resized?.Invoke(this, new WindowResizedEventArgs(width, height));
    }

    /// <summary>
    /// Receives WinBox's <c>onclose</c> callback. WinBox has already vetoed the close, so the
    /// guards run here and the close is re-issued from .NET when they allow it.
    /// Not part of the public API.
    /// </summary>
    /// <param name="force"><see langword="true"/> when the close was forced from JavaScript.</param>
    [JSInvokable]
    [EditorBrowsable(EditorBrowsableState.Never)]
    public Task OnWindowCloseRequested(bool force) =>
        CloseAsync(WindowResult.Cancel(), force, CancellationToken.None);

    /// <summary>
    /// Receives clicks on custom toolbar controls. Not part of the public API.
    /// </summary>
    /// <param name="className">The class name the control was registered with.</param>
    [JSInvokable]
    [EditorBrowsable(EditorBrowsableState.Never)]
    public void OnWindowControlClick(string className)
    {
        if (className is not null && _controls.TryGetValue(className, out Action xClick))
        {
            xClick?.Invoke();
        }
    }

    #endregion

    #region helpers

    private async Task<WindowState> InvokeAsync(string method, object[] args, CancellationToken cancellationToken)
    {
        if (!IsOpen)
        {
            return _state;
        }

        try
        {
            WindowState xState = await _interop.InvokeAsync(WindowId, method, args, cancellationToken).ConfigureAwait(false);
            return UpdateState(xState);
        }
        catch (Exception xException) when (WinBoxInterop.IsTeardown(xException))
        {
            return _state;
        }
    }

    private WindowState UpdateState(WindowState state)
    {
        if (state is not null)
        {
            _state = state;
        }

        return _state;
    }

    private void Raise(EventHandler handler, Action<bool?> callback)
    {
        if (!_ready)
        {
            return;
        }

        callback?.Invoke(true);
        handler?.Invoke(this, EventArgs.Empty);
    }

    #endregion

    #region legacy IWindowReference

    RenderFragment IWindowReference.RenderFragment { get; set; }

    void IWindowReference.Close() => _ = CloseAsync(WindowResult.Cancel(), true, CancellationToken.None);

    void IWindowReference.Close(WindowResult result) => _ = CloseAsync(result, true, CancellationToken.None);

    void IWindowReference.InjectRenderFragment(RenderFragment renderFragment) =>
        ((IWindowReference)this).RenderFragment = renderFragment;

    #endregion

    /// <summary>
    /// Closes the window without running any close guard and releases the resources it holds.
    /// </summary>
    public async ValueTask DisposeAsync()
    {
        if (_closed)
        {
            return;
        }

        await CloseAsync(WindowResult.Cancel(), true, CancellationToken.None).ConfigureAwait(false);
    }
}
