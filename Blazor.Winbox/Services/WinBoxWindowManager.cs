using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace BlazorWinbox;

/// <summary>
/// The default <see cref="IWindowManager"/>, backed by WinBox.js.
/// </summary>
/// <remarks>
/// Registered as a scoped service by
/// <see cref="WebAssemblyHostBuilderExtensions.AddBlazorWinbox(Microsoft.Extensions.DependencyInjection.IServiceCollection)"/>.
/// Disposing the scope closes every window the manager still has open and releases the JavaScript
/// module reference, so nothing is left behind when a Blazor Server circuit ends.
/// </remarks>
public partial class WinBoxWindowManager : IWindowManager, IAsyncDisposable
{
    private readonly WinBoxInterop _interop;
    private readonly Dictionary<Guid, WindowHandle> _windows = new();

    private bool _disposed;

    /// <summary>Creates a manager on top of a JavaScript runtime.</summary>
    /// <param name="js">The Blazor JavaScript runtime for the current scope.</param>
    /// <exception cref="ArgumentNullException"><paramref name="js"/> is <see langword="null"/>.</exception>
    public WinBoxWindowManager(IJSRuntime js)
    {
        _interop = new WinBoxInterop(js);
    }

    /// <inheritdoc />
    public event Action<IWindowReference> OnWindowInstanceAdded;

    /// <inheritdoc />
    public event Action<IWindowReference, WindowResult> OnWindowCloseRequested;

    /// <inheritdoc />
    public GlobalWindowOptions GlobalOptions { get; set; }

    /// <inheritdoc />
    public IReadOnlyCollection<IWindowHandle> Windows => _windows.Values.ToArray();

    /// <inheritdoc />
    public Task PreloadAsync(CancellationToken cancellationToken = default) =>
        _interop.PreloadAsync(cancellationToken);

    /// <inheritdoc />
    public async Task<IWindowHandle> OpenAsync(WindowOptions options = null, CancellationToken cancellationToken = default)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);

        WindowHandle xHandle = CreateHandle(options, title: null);
        _windows[xHandle.Id] = xHandle;

        await xHandle.CreateAsync(mount: null, cancellationToken).ConfigureAwait(false);
        return xHandle;
    }

    /// <inheritdoc />
    public Task<IWindowHandle> OpenAsync<TComponent>(
        string title = null,
        WindowParameters windowParameters = null,
        WindowOptions windowOptions = null,
        CancellationToken cancellationToken = default) where TComponent : IComponent =>
        OpenAsync(typeof(TComponent), title, windowParameters, windowOptions, cancellationToken);

    /// <inheritdoc />
    public async Task<IWindowHandle> OpenAsync(
        Type componentType,
        string title = null,
        WindowParameters windowParameters = null,
        WindowOptions windowOptions = null,
        CancellationToken cancellationToken = default)
    {
        WindowHandle xHandle = AddComponentWindow(componentType, title, windowParameters, windowOptions);

        // Completes from WindowInstance, once the host element rendered and the WinBox instance
        // was created. No polling and no arbitrary delay is involved.
        await xHandle.CreatedTask.WaitAsync(cancellationToken).ConfigureAwait(false);
        return xHandle;
    }

    /// <inheritdoc />
    public async Task<WindowResult> OpenAndWaitAsync<TComponent>(
        string title = null,
        WindowParameters windowParameters = null,
        WindowOptions windowOptions = null,
        CancellationToken cancellationToken = default) where TComponent : IComponent
    {
        IWindowHandle xWindow = await OpenAsync<TComponent>(title, windowParameters, windowOptions, cancellationToken)
            .ConfigureAwait(false);

        return await xWindow.Result.WaitAsync(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc />
    public bool TryGetWindow(Guid id, out IWindowHandle window)
    {
        bool xFound = _windows.TryGetValue(id, out WindowHandle xHandle);
        window = xHandle;
        return xFound;
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<IWindowHandle>> GetStackAsync(CancellationToken cancellationToken = default)
    {
        string[] xWindowIds = await _interop.GetStackAsync(cancellationToken).ConfigureAwait(false);

        if (xWindowIds is null or { Length: 0 })
        {
            return Array.Empty<IWindowHandle>();
        }

        List<IWindowHandle> xStack = new(xWindowIds.Length);

        foreach (string iWindowId in xWindowIds)
        {
            foreach (WindowHandle iHandle in _windows.Values)
            {
                if (string.Equals(iHandle.WindowId, iWindowId, StringComparison.Ordinal))
                {
                    xStack.Add(iHandle);
                    break;
                }
            }
        }

        return xStack;
    }

    /// <inheritdoc />
    public async Task<int> CloseAllAsync(bool force = true, CancellationToken cancellationToken = default)
    {
        int xClosed = 0;

        foreach (WindowHandle iHandle in _windows.Values.ToArray())
        {
            if (await iHandle.CloseAsync(WindowResult.Cancel(), force, cancellationToken).ConfigureAwait(false))
            {
                xClosed++;
            }
        }

        return xClosed;
    }

    /// <summary>
    /// Registers a component window and asks <see cref="WindowProvider"/> to render it. The
    /// WinBox instance is created afterwards by <see cref="WindowInstance"/>.
    /// </summary>
    private WindowHandle AddComponentWindow(
        Type componentType,
        string title,
        WindowParameters windowParameters,
        WindowOptions windowOptions)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        ArgumentNullException.ThrowIfNull(componentType);

        if (!typeof(IComponent).IsAssignableFrom(componentType))
        {
            throw new ArgumentException(
                $"'{componentType.FullName}' is not a Blazor component.",
                nameof(componentType));
        }

        if (OnWindowInstanceAdded is null)
        {
            throw new InvalidOperationException(
                "No WindowProvider is listening for windows. Add <WindowProvider /> once to your " +
                "application layout, or use OpenAsync(WindowOptions) for windows without Blazor content.");
        }

        WindowHandle xHandle = CreateHandle(windowOptions, title);

        RenderFragment xComponent = builder =>
        {
            int xSequence = 0;
            builder.OpenComponent(xSequence++, componentType);

            if (windowParameters is { Count: > 0 })
            {
                foreach (KeyValuePair<string, object> iParameter in windowParameters)
                {
                    builder.AddAttribute(xSequence++, iParameter.Key, iParameter.Value);
                }
            }

            builder.CloseComponent();
        };

        RenderFragment xWindowInstance = builder =>
        {
            builder.OpenComponent<WindowInstance>(0);
            builder.SetKey(xHandle.Id);
            builder.AddAttribute(1, nameof(WindowInstance.Handle), xHandle);
            builder.AddAttribute(2, nameof(WindowInstance.Content), xComponent);
            builder.CloseComponent();
        };

        IWindowReference xReference = xHandle;
        xReference.InjectRenderFragment(xWindowInstance);

        _windows[xHandle.Id] = xHandle;
        OnWindowInstanceAdded?.Invoke(xReference);

        return xHandle;
    }

    /// <summary>
    /// Builds the effective options for a new window: the caller's options are copied, global
    /// defaults are filled in and an id is assigned.
    /// </summary>
    private WindowHandle CreateHandle(WindowOptions options, string title)
    {
        WindowOptions xOptions = options is null
            ? new WindowOptions()
            : (WindowOptions)options.ShallowCopy();

        if (!string.IsNullOrEmpty(title))
        {
            xOptions.Title = title;
        }

        xOptions.ApplyDefaults(GlobalOptions);

        // WinBox places a window at 0,0 by default; centering matches what this wrapper has
        // always done and is the more useful default for application windows.
        if (string.IsNullOrEmpty(xOptions.X))
        {
            xOptions.X = "center";
        }

        if (string.IsNullOrEmpty(xOptions.Y))
        {
            xOptions.Y = "center";
        }

        Guid xId = Guid.NewGuid();
        string xWindowId = string.IsNullOrWhiteSpace(xOptions.Id)
            ? "winbox-" + xId.ToString("N")
            : xOptions.Id;

        xOptions.Id = xWindowId;

        return new WindowHandle(xId, xWindowId, xOptions, _interop, OnHandleClosed);
    }

    /// <summary>
    /// The single place a closed window is unregistered from: called by <see cref="WindowHandle"/>
    /// no matter which path closed the window.
    /// </summary>
    private void OnHandleClosed(WindowHandle handle, WindowResult result)
    {
        _windows.Remove(handle.Id);

        OnWindowCloseRequested?.Invoke(handle, result);
    }

    /// <summary>
    /// Closes every remaining window and releases the JavaScript module reference.
    /// </summary>
    public async ValueTask DisposeAsync()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;

        foreach (WindowHandle iHandle in _windows.Values.ToArray())
        {
            try
            {
                await iHandle.DisposeAsync().ConfigureAwait(false);
            }
            catch (Exception xException) when (WinBoxInterop.IsTeardown(xException))
            {
                // The browser is gone; the window went with it.
            }
        }

        _windows.Clear();
        await _interop.DisposeAsync().ConfigureAwait(false);
    }
}
