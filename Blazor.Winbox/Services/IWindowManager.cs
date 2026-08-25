using Microsoft.AspNetCore.Components;

namespace BlazorWinbox;

/// <summary>
/// Opens and tracks WinBox windows. Register it with
/// <see cref="WebAssemblyHostBuilderExtensions.AddBlazorWinbox(Microsoft.Extensions.DependencyInjection.IServiceCollection)"/>
/// and inject it wherever a window has to be opened.
/// </summary>
/// <remarks>
/// <para>
/// Windows that host a Blazor component are rendered by <see cref="WindowProvider"/>, so the
/// provider has to be present once in the application layout. Windows created from plain options,
/// HTML or a url do not need it.
/// </para>
/// <para>
/// Every <c>OpenAsync</c> overload resolves only after the WinBox instance exists in the browser,
/// so the returned <see cref="IWindowHandle"/> can be used straight away.
/// </para>
/// </remarks>
/// <example>
/// <code>
/// @inject IWindowManager WindowManager
///
/// var window = await WindowManager.OpenAsync&lt;Counter&gt;("Counter");
///
/// await window.ResizeAsync(800, 600);
/// await window.FocusAsync();
/// </code>
/// </example>
public partial interface IWindowManager
{
    /// <summary>
    /// Raised when a window that hosts a Blazor component was added.
    /// <see cref="WindowProvider"/> subscribes to this to render the window's content.
    /// </summary>
    event Action<IWindowReference> OnWindowInstanceAdded;

    /// <summary>
    /// Raised after a window closed, so that <see cref="WindowProvider"/> can drop its content.
    /// </summary>
    event Action<IWindowReference, WindowResult> OnWindowCloseRequested;

    /// <summary>
    /// Defaults applied to every window opened afterwards. <see cref="WindowProvider"/> assigns
    /// its <see cref="WindowProvider.GlobalWindowsOptions"/> here, so this normally only needs to
    /// be set when no provider is used.
    /// </summary>
    GlobalWindowOptions GlobalOptions { get; set; }

    /// <summary>All windows this manager currently has open.</summary>
    IReadOnlyCollection<IWindowHandle> Windows { get; }

    /// <summary>
    /// Loads the interop module and the WinBox bundle up front, so that the first
    /// <c>OpenAsync</c> does not have to wait for them.
    /// </summary>
    /// <param name="cancellationToken">Cancels the JavaScript call.</param>
    /// <remarks><see cref="WindowProvider"/> calls this after its first render.</remarks>
    Task PreloadAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Opens a window that has no Blazor content: an empty window, or one filled through
    /// <see cref="BasicWindowOptions.Html"/> or <see cref="BasicWindowOptions.Url"/>.
    /// No <see cref="WindowProvider"/> is required.
    /// </summary>
    /// <param name="options">The window options. Global defaults are applied to a copy of this instance.</param>
    /// <param name="cancellationToken">Cancels the JavaScript call.</param>
    /// <returns>A handle to the window, usable as soon as the task completes.</returns>
    /// <example>
    /// <code>
    /// var window = await WindowManager.OpenAsync(new WindowOptions
    /// {
    ///     Title = "Docs",
    ///     Url = "https://example.com",
    ///     Width = "60%"
    /// });
    /// </code>
    /// </example>
    Task<IWindowHandle> OpenAsync(WindowOptions options = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Opens a window hosting <typeparamref name="TComponent"/>.
    /// </summary>
    /// <typeparam name="TComponent">The Blazor component rendered inside the window.</typeparam>
    /// <param name="title">The window title. Overrides <see cref="BasicWindowOptions.Title"/> when set.</param>
    /// <param name="windowParameters">Parameters passed to the component, by parameter name.</param>
    /// <param name="windowOptions">The window options. Global defaults are applied to a copy of this instance.</param>
    /// <param name="cancellationToken">Cancels the JavaScript call.</param>
    /// <returns>A handle to the window, usable as soon as the task completes.</returns>
    /// <exception cref="InvalidOperationException">No <see cref="WindowProvider"/> is present in the application.</exception>
    /// <example>
    /// <code>
    /// var window = await WindowManager.OpenAsync&lt;CustomerWindow&gt;(
    ///     "Customer",
    ///     new WindowParameters { { nameof(CustomerWindow.CustomerId), 42 } },
    ///     new WindowOptions { Width = "600", Height = "400" });
    /// </code>
    /// </example>
    Task<IWindowHandle> OpenAsync<TComponent>(
        string title = null,
        WindowParameters windowParameters = null,
        WindowOptions windowOptions = null,
        CancellationToken cancellationToken = default) where TComponent : IComponent;

    /// <summary>
    /// Opens a window hosting a component whose type is only known at runtime.
    /// </summary>
    /// <param name="componentType">The Blazor component type rendered inside the window.</param>
    /// <param name="title">The window title. Overrides <see cref="BasicWindowOptions.Title"/> when set.</param>
    /// <param name="windowParameters">Parameters passed to the component, by parameter name.</param>
    /// <param name="windowOptions">The window options. Global defaults are applied to a copy of this instance.</param>
    /// <param name="cancellationToken">Cancels the JavaScript call.</param>
    /// <returns>A handle to the window, usable as soon as the task completes.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="componentType"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="componentType"/> is not a Blazor component.</exception>
    /// <exception cref="InvalidOperationException">No <see cref="WindowProvider"/> is present in the application.</exception>
    Task<IWindowHandle> OpenAsync(
        Type componentType,
        string title = null,
        WindowParameters windowParameters = null,
        WindowOptions windowOptions = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Opens a window hosting <typeparamref name="TComponent"/> and waits until it closes.
    /// </summary>
    /// <typeparam name="TComponent">The Blazor component rendered inside the window.</typeparam>
    /// <param name="title">The window title. Overrides <see cref="BasicWindowOptions.Title"/> when set.</param>
    /// <param name="windowParameters">Parameters passed to the component, by parameter name.</param>
    /// <param name="windowOptions">The window options. Global defaults are applied to a copy of this instance.</param>
    /// <param name="cancellationToken">Cancels the JavaScript call.</param>
    /// <returns>The result the window was closed with, cancelled when the user closed it from the toolbar.</returns>
    /// <example>
    /// <code>
    /// WindowResult result = await WindowManager.OpenAndWaitAsync&lt;ConfirmWindow&gt;("Confirm");
    ///
    /// if (!result.Cancelled &amp;&amp; result.GetData&lt;bool&gt;())
    /// {
    ///     Delete();
    /// }
    /// </code>
    /// </example>
    Task<WindowResult> OpenAndWaitAsync<TComponent>(
        string title = null,
        WindowParameters windowParameters = null,
        WindowOptions windowOptions = null,
        CancellationToken cancellationToken = default) where TComponent : IComponent;

    /// <summary>Looks a window up by the id the manager assigned to it.</summary>
    /// <param name="id">The window id.</param>
    /// <param name="window">The window, or <see langword="null"/> when it is unknown or already closed.</param>
    /// <returns><see langword="true"/> when the window was found.</returns>
    bool TryGetWindow(Guid id, out IWindowHandle window);

    /// <summary>
    /// Reads WinBox's window stack, ordered by focus history: the last entry is the window on top.
    /// </summary>
    /// <param name="cancellationToken">Cancels the JavaScript call.</param>
    /// <returns>
    /// The open windows in focus order. Windows created outside this manager are not included,
    /// because there is no handle to represent them.
    /// </returns>
    /// <example>
    /// <code>
    /// var stack = await WindowManager.GetStackAsync();
    /// IWindowHandle topMost = stack.LastOrDefault();
    /// </code>
    /// </example>
    Task<IReadOnlyList<IWindowHandle>> GetStackAsync(CancellationToken cancellationToken = default);

    /// <summary>Closes every window this manager has open.</summary>
    /// <param name="force"><see langword="true"/> to skip the configured close guards.</param>
    /// <param name="cancellationToken">Cancels the JavaScript calls.</param>
    /// <returns>The number of windows that actually closed.</returns>
    Task<int> CloseAllAsync(bool force = true, CancellationToken cancellationToken = default);
}
