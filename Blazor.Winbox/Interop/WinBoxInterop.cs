using Microsoft.JSInterop;

namespace BlazorWinbox;

/// <summary>
/// The single gateway between the wrapper and <c>BlazorWinbox.js</c>.
/// </summary>
/// <remarks>
/// One ES module reference is imported per scope and shared by every window, and each call is
/// addressed by window id, so no per-window JavaScript object references have to be tracked or
/// disposed. Every mutating call returns the fresh <see cref="WindowState"/> that the browser
/// ended up in, which keeps the cached .NET state accurate without a second round trip.
/// </remarks>
internal sealed class WinBoxInterop : IAsyncDisposable
{
    private const string ModulePath = "./_content/Blazor.Winbox/BlazorWinbox.js";

    private readonly IJSRuntime _js;
    private readonly SemaphoreSlim _moduleGate = new(1, 1);

    private IJSObjectReference _module;
    private bool _disposed;

    public WinBoxInterop(IJSRuntime js)
    {
        _js = js ?? throw new ArgumentNullException(nameof(js));
    }

    /// <summary>Imports the interop module, at most once per scope.</summary>
    private async ValueTask<IJSObjectReference> GetModuleAsync(CancellationToken cancellationToken)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);

        IJSObjectReference xModule = _module;
        if (xModule is not null)
        {
            return xModule;
        }

        await _moduleGate.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            ObjectDisposedException.ThrowIf(_disposed, this);

            _module ??= await _js.InvokeAsync<IJSObjectReference>("import", cancellationToken, ModulePath)
                                 .ConfigureAwait(false);

            return _module;
        }
        finally
        {
            _moduleGate.Release();
        }
    }

    /// <summary>Loads the interop module and the WinBox bundle ahead of the first window.</summary>
    public async Task PreloadAsync(CancellationToken cancellationToken = default)
    {
        IJSObjectReference xModule = await GetModuleAsync(cancellationToken).ConfigureAwait(false);
        await xModule.InvokeVoidAsync("preload", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Creates the WinBox instance. The returned task completes only after the window exists in
    /// the DOM, which is what makes the handle immediately usable.
    /// </summary>
    public async Task<WindowState> CreateAsync(
        string id,
        BasicWindowOptions options,
        DotNetObjectReference<WindowHandle> callbacks,
        CancellationToken cancellationToken = default)
    {
        IJSObjectReference xModule = await GetModuleAsync(cancellationToken).ConfigureAwait(false);
        return await xModule.InvokeAsync<WindowState>("create", cancellationToken, id, options, callbacks)
                            .ConfigureAwait(false);
    }

    /// <summary>Invokes a WinBox instance method and returns the resulting window state.</summary>
    public async Task<WindowState> InvokeAsync(
        string id,
        string method,
        object[] args,
        CancellationToken cancellationToken = default)
    {
        IJSObjectReference xModule = await GetModuleAsync(cancellationToken).ConfigureAwait(false);
        return await xModule.InvokeAsync<WindowState>("invoke", cancellationToken, id, method, args)
                            .ConfigureAwait(false);
    }

    /// <summary>Reads the current window state without changing anything.</summary>
    public async Task<WindowState> GetStateAsync(string id, CancellationToken cancellationToken = default)
    {
        IJSObjectReference xModule = await GetModuleAsync(cancellationToken).ConfigureAwait(false);
        return await xModule.InvokeAsync<WindowState>("state", cancellationToken, id).ConfigureAwait(false);
    }

    /// <summary>Tests whether the window element carries a class name.</summary>
    public async Task<bool> HasClassAsync(string id, string className, CancellationToken cancellationToken = default)
    {
        IJSObjectReference xModule = await GetModuleAsync(cancellationToken).ConfigureAwait(false);
        return await xModule.InvokeAsync<bool>("hasClass", cancellationToken, id, className).ConfigureAwait(false);
    }

    /// <summary>Adds a custom toolbar control whose clicks are routed back to .NET.</summary>
    public async Task<WindowState> AddControlAsync(string id, WindowControl control, CancellationToken cancellationToken = default)
    {
        IJSObjectReference xModule = await GetModuleAsync(cancellationToken).ConfigureAwait(false);
        return await xModule.InvokeAsync<WindowState>("addControl", cancellationToken, id, control).ConfigureAwait(false);
    }

    /// <summary>
    /// Destroys the WinBox instance and drops its JavaScript registry entry. Any close guard has
    /// already been evaluated on the .NET side by the time this runs.
    /// </summary>
    public async Task CloseAsync(string id, CancellationToken cancellationToken = default)
    {
        try
        {
            IJSObjectReference xModule = await GetModuleAsync(cancellationToken).ConfigureAwait(false);
            await xModule.InvokeVoidAsync("close", cancellationToken, id).ConfigureAwait(false);
        }
        catch (Exception xException) when (IsTeardown(xException))
        {
            // The browser is already gone: the window went with it.
        }
    }

    /// <summary>Ids of every open WinBox window, ordered by focus history.</summary>
    public async Task<string[]> GetStackAsync(CancellationToken cancellationToken = default)
    {
        IJSObjectReference xModule = await GetModuleAsync(cancellationToken).ConfigureAwait(false);
        return await xModule.InvokeAsync<string[]>("stack", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Recognises the exceptions raised when JavaScript is no longer reachable, so that disposal
    /// paths can ignore them instead of failing a circuit teardown or a page unload.
    /// </summary>
    internal static bool IsTeardown(Exception exception) =>
        exception is JSDisconnectedException
                  or ObjectDisposedException
                  or OperationCanceledException
                  or TaskCanceledException;

    /// <inheritdoc />
    public async ValueTask DisposeAsync()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;

        IJSObjectReference xModule = _module;
        _module = null;

        if (xModule is not null)
        {
            try
            {
                await xModule.DisposeAsync().ConfigureAwait(false);
            }
            catch (Exception xException) when (IsTeardown(xException))
            {
                // Nothing to release: the browser context is already gone.
            }
        }

        _moduleGate.Dispose();
    }
}
