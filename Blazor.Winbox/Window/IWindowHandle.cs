using Microsoft.AspNetCore.Components;

namespace BlazorWinbox;

/// <summary>
/// A live handle to a WinBox window. Every member is safe to use the moment
/// <see cref="IWindowManager.OpenAsync(WindowOptions, CancellationToken)"/> returns, because the
/// handle is only produced once the window exists in the browser.
/// </summary>
/// <remarks>
/// <para>
/// Calls made after the window has closed are no-ops rather than errors, so a handle kept in a
/// field never needs to be null-checked before use. Check <see cref="IsOpen"/> when the
/// difference matters.
/// </para>
/// <para>
/// Disposing a handle closes its window without running any close guard. Handles opened through
/// <see cref="IWindowManager"/> are also closed when the manager's scope is disposed, so
/// explicit disposal is only needed for <c>await using</c> style scoping.
/// </para>
/// </remarks>
/// <example>
/// <code>
/// var window = await WindowManager.OpenAsync(new WindowOptions { Width = "600" });
///
/// await window.SetTitleAsync("Report");
/// await window.ResizeAsync(800, 600);
/// await window.FocusAsync();
/// </code>
/// </example>
public interface IWindowHandle : IAsyncDisposable
{
    /// <summary>The identifier the wrapper tracks this window by.</summary>
    Guid Id { get; }

    /// <summary>
    /// The DOM id of the window element, which is also the id WinBox knows the window by.
    /// Derived from <see cref="Id"/> unless <see cref="BasicWindowOptions.Id"/> was set.
    /// </summary>
    string WindowId { get; }

    /// <summary>
    /// The effective options the window was created with, after global defaults were applied.
    /// </summary>
    WindowOptions Options { get; }

    /// <summary>
    /// The last known window state. Kept current by every call made through this handle and by
    /// the move, resize, focus and state-change events WinBox raises, so reading it does not
    /// touch JavaScript. Call <see cref="RefreshStateAsync(CancellationToken)"/> to force a read.
    /// </summary>
    WindowState State { get; }

    /// <summary>Whether the window still exists in the browser.</summary>
    bool IsOpen { get; }

    /// <summary>
    /// Completes when the window is closed, with the result it was closed with.
    /// A window closed by the user through the toolbar produces a cancelled result.
    /// </summary>
    /// <example>
    /// <code>
    /// var window = await WindowManager.OpenAsync&lt;EditorWindow&gt;();
    /// WindowResult result = await window.Result;
    ///
    /// if (!result.Cancelled)
    /// {
    ///     Save(result.GetData&lt;Document&gt;());
    /// }
    /// </code>
    /// </example>
    Task<WindowResult> Result { get; }

    /// <summary>Raised once the window exists in the browser.</summary>
    event EventHandler Created;

    /// <summary>Raised when the window gained the focus and was brought to the front.</summary>
    event EventHandler Focused;

    /// <summary>Raised when the window lost the focus.</summary>
    event EventHandler Blurred;

    /// <summary>Raised while the window is being moved, with its new position.</summary>
    event EventHandler<WindowMovedEventArgs> Moved;

    /// <summary>Raised while the window is being resized, with its new size.</summary>
    event EventHandler<WindowResizedEventArgs> Resized;

    /// <summary>Raised when the window was minimized.</summary>
    event EventHandler Minimized;

    /// <summary>Raised when the window was maximized.</summary>
    event EventHandler Maximized;

    /// <summary>Raised when the window body entered fullscreen.</summary>
    event EventHandler EnteredFullscreen;

    /// <summary>
    /// Raised when the window returned to its windowed state from minimized, maximized or
    /// fullscreen.
    /// </summary>
    event EventHandler Restored;

    /// <summary>Raised when a hidden window was shown again.</summary>
    event EventHandler Shown;

    /// <summary>Raised when the window was hidden.</summary>
    event EventHandler Hidden;

    /// <summary>
    /// Raised when the iframe created from <see cref="BasicWindowOptions.Url"/> finished loading.
    /// </summary>
    event EventHandler Loaded;

    /// <summary>Raised after the window was closed and removed from the DOM.</summary>
    event EventHandler<WindowClosedEventArgs> Closed;

    /// <summary>
    /// Moves a DOM element into the window body, replacing whatever it contained. WinBox
    /// remembers where the element came from and puts it back when the window closes.
    /// </summary>
    /// <param name="element">The element to mount.</param>
    /// <param name="cancellationToken">Cancels the JavaScript call.</param>
    /// <returns>The window state after the call.</returns>
    Task<WindowState> MountAsync(ElementReference element, CancellationToken cancellationToken = default);

    /// <summary>
    /// Moves the mounted element out of the window body.
    /// </summary>
    /// <param name="destination">
    /// Where to move the element to. When omitted the element returns to the parent it was
    /// mounted from.
    /// </param>
    /// <param name="cancellationToken">Cancels the JavaScript call.</param>
    /// <returns>The window state after the call.</returns>
    Task<WindowState> UnmountAsync(ElementReference? destination = null, CancellationToken cancellationToken = default);

    /// <summary>Moves the window to an absolute pixel position.</summary>
    /// <param name="x">Distance from the left edge of the viewport, in pixels.</param>
    /// <param name="y">Distance from the top edge of the viewport, in pixels.</param>
    /// <param name="cancellationToken">Cancels the JavaScript call.</param>
    /// <returns>The window state after the call.</returns>
    Task<WindowState> MoveAsync(double x, double y, CancellationToken cancellationToken = default);

    /// <summary>Moves the window, accepting the keywords and units WinBox understands.</summary>
    /// <param name="x">Supports <c>"right"</c>, <c>"center"</c> and the units <c>px</c> and <c>%</c>.</param>
    /// <param name="y">Supports <c>"bottom"</c>, <c>"center"</c> and the units <c>px</c> and <c>%</c>.</param>
    /// <param name="cancellationToken">Cancels the JavaScript call.</param>
    /// <returns>The window state after the call.</returns>
    Task<WindowState> MoveAsync(string x, string y, CancellationToken cancellationToken = default);

    /// <summary>Resizes the window, clamped by its configured minimum and maximum size.</summary>
    /// <param name="width">The new width in pixels.</param>
    /// <param name="height">The new height in pixels.</param>
    /// <param name="cancellationToken">Cancels the JavaScript call.</param>
    /// <returns>The window state after the call.</returns>
    Task<WindowState> ResizeAsync(double width, double height, CancellationToken cancellationToken = default);

    /// <summary>Resizes the window, accepting the units WinBox understands.</summary>
    /// <param name="width">Supports the units <c>px</c> and <c>%</c>.</param>
    /// <param name="height">Supports the units <c>px</c> and <c>%</c>.</param>
    /// <param name="cancellationToken">Cancels the JavaScript call.</param>
    /// <returns>The window state after the call.</returns>
    Task<WindowState> ResizeAsync(string width, string height, CancellationToken cancellationToken = default);

    /// <summary>Brings the window to the front and gives it the focus.</summary>
    /// <param name="cancellationToken">Cancels the JavaScript call.</param>
    /// <returns>The window state after the call.</returns>
    Task<WindowState> FocusAsync(CancellationToken cancellationToken = default);

    /// <summary>Removes the focus from the window without changing its z-order.</summary>
    /// <param name="cancellationToken">Cancels the JavaScript call.</param>
    /// <returns>The window state after the call.</returns>
    Task<WindowState> BlurAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Hides the window. The window keeps its state and its content stays mounted, so
    /// <see cref="ShowAsync(CancellationToken)"/> brings it back unchanged.
    /// </summary>
    /// <param name="cancellationToken">Cancels the JavaScript call.</param>
    /// <returns>The window state after the call.</returns>
    Task<WindowState> HideAsync(CancellationToken cancellationToken = default);

    /// <summary>Shows a hidden window again.</summary>
    /// <param name="cancellationToken">Cancels the JavaScript call.</param>
    /// <returns>The window state after the call.</returns>
    Task<WindowState> ShowAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Minimizes the window into the strip at the bottom of its viewport. Call
    /// <see cref="RestoreAsync(CancellationToken)"/> to bring it back.
    /// </summary>
    /// <param name="cancellationToken">Cancels the JavaScript call.</param>
    /// <returns>The window state after the call.</returns>
    Task<WindowState> MinimizeAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Maximizes the window to fill its viewport. Call
    /// <see cref="RestoreAsync(CancellationToken)"/> to bring it back.
    /// </summary>
    /// <param name="cancellationToken">Cancels the JavaScript call.</param>
    /// <returns>The window state after the call.</returns>
    Task<WindowState> MaximizeAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Displays the window body fullscreen through the browser's Fullscreen API.
    /// </summary>
    /// <remarks>
    /// Browsers only grant fullscreen from within a user gesture. When the API is unavailable
    /// WinBox adds the <c>no-full</c> class to the window and the request is ignored.
    /// </remarks>
    /// <param name="cancellationToken">Cancels the JavaScript call.</param>
    /// <returns>The window state after the call.</returns>
    Task<WindowState> FullscreenAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns the window to its windowed state from minimized, maximized or fullscreen.
    /// </summary>
    /// <param name="cancellationToken">Cancels the JavaScript call.</param>
    /// <returns>The window state after the call.</returns>
    Task<WindowState> RestoreAsync(CancellationToken cancellationToken = default);

    /// <summary>Sets the text shown in the title bar.</summary>
    /// <param name="title">The new title.</param>
    /// <param name="cancellationToken">Cancels the JavaScript call.</param>
    /// <returns>The window state after the call.</returns>
    Task<WindowState> SetTitleAsync(string title, CancellationToken cancellationToken = default);

    /// <summary>Sets the image shown in front of the title and makes the icon visible.</summary>
    /// <param name="url">Url of the icon image.</param>
    /// <param name="cancellationToken">Cancels the JavaScript call.</param>
    /// <returns>The window state after the call.</returns>
    Task<WindowState> SetIconAsync(string url, CancellationToken cancellationToken = default);

    /// <summary>
    /// Loads a url into an iframe filling the window body, replacing any content it had.
    /// <see cref="Loaded"/> is raised once the iframe finished loading.
    /// </summary>
    /// <param name="url">The url to load.</param>
    /// <param name="cancellationToken">Cancels the JavaScript call.</param>
    /// <returns>The window state after the call.</returns>
    Task<WindowState> SetUrlAsync(string url, CancellationToken cancellationToken = default);

    /// <summary>Sets the background of the window frame.</summary>
    /// <param name="background">
    /// Anything the CSS <c>background</c> shorthand accepts, including gradients and images.
    /// </param>
    /// <param name="cancellationToken">Cancels the JavaScript call.</param>
    /// <returns>The window state after the call.</returns>
    Task<WindowState> SetBackgroundAsync(string background, CancellationToken cancellationToken = default);

    /// <summary>
    /// Adds a class name to the window element. Use it with WinBox's control classes such as
    /// <c>no-move</c> or <c>no-resize</c> to change a window's behaviour at runtime.
    /// </summary>
    /// <param name="className">The class name to add.</param>
    /// <param name="cancellationToken">Cancels the JavaScript call.</param>
    /// <returns>The window state after the call.</returns>
    Task<WindowState> AddClassAsync(string className, CancellationToken cancellationToken = default);

    /// <summary>Removes a class name from the window element.</summary>
    /// <param name="className">The class name to remove.</param>
    /// <param name="cancellationToken">Cancels the JavaScript call.</param>
    /// <returns>The window state after the call.</returns>
    Task<WindowState> RemoveClassAsync(string className, CancellationToken cancellationToken = default);

    /// <summary>Adds a class name to the window element if absent, removes it otherwise.</summary>
    /// <param name="className">The class name to toggle.</param>
    /// <param name="cancellationToken">Cancels the JavaScript call.</param>
    /// <returns>The window state after the call.</returns>
    Task<WindowState> ToggleClassAsync(string className, CancellationToken cancellationToken = default);

    /// <summary>Tests whether the window element carries a class name.</summary>
    /// <param name="className">The class name to look for.</param>
    /// <param name="cancellationToken">Cancels the JavaScript call.</param>
    /// <returns><see langword="true"/> when the class is present, otherwise <see langword="false"/>.</returns>
    Task<bool> HasClassAsync(string className, CancellationToken cancellationToken = default);

    /// <summary>Adds a custom button to the window's title bar toolbar.</summary>
    /// <param name="control">The control to add.</param>
    /// <param name="cancellationToken">Cancels the JavaScript call.</param>
    /// <returns>The window state after the call.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="control"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><see cref="WindowControl.Class"/> is empty.</exception>
    Task<WindowState> AddControlAsync(WindowControl control, CancellationToken cancellationToken = default);

    /// <summary>Removes a custom toolbar button, identified by its class name.</summary>
    /// <param name="className">The <see cref="WindowControl.Class"/> the control was added with.</param>
    /// <param name="cancellationToken">Cancels the JavaScript call.</param>
    /// <returns>The window state after the call.</returns>
    Task<WindowState> RemoveControlAsync(string className, CancellationToken cancellationToken = default);

    /// <summary>
    /// Re-reads <see cref="State"/> from the browser. Only needed to pick up changes made
    /// outside this handle, for example by JavaScript running on the host page.
    /// </summary>
    /// <param name="cancellationToken">Cancels the JavaScript call.</param>
    /// <returns>The freshly read window state.</returns>
    Task<WindowState> RefreshStateAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Closes the window with a cancelled result, running the configured close guards first.
    /// </summary>
    /// <param name="cancellationToken">Cancels the JavaScript call.</param>
    /// <returns><see langword="true"/> when the window closed, <see langword="false"/> when a guard kept it open.</returns>
    Task<bool> CloseAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Closes the window and completes <see cref="Result"/> with <paramref name="result"/>.
    /// </summary>
    /// <param name="result">The result to hand to whoever awaits <see cref="Result"/>.</param>
    /// <param name="force">
    /// <see langword="true"/> to skip <see cref="WindowOptions.OnClose"/> and
    /// <see cref="WindowOptions.OnCloseAsync"/>.
    /// </param>
    /// <param name="cancellationToken">Cancels the JavaScript call.</param>
    /// <returns><see langword="true"/> when the window closed, <see langword="false"/> when a guard kept it open.</returns>
    /// <example>
    /// <code>
    /// // from inside the hosted component, through the cascaded WindowInstance
    /// await WindowInstance.Window.CloseAsync(WindowResult.Ok(editedDocument));
    /// </code>
    /// </example>
    Task<bool> CloseAsync(WindowResult result, bool force = false, CancellationToken cancellationToken = default);
}
