using System.Text.Json.Serialization;

namespace BlazorWinbox;

/// <summary>
/// The complete set of options for a single window: everything <see cref="BasicWindowOptions"/>
/// carries, plus the lifecycle callbacks.
/// </summary>
/// <remarks>
/// <para>
/// Every callback here is also available as a .NET event on <see cref="IWindowHandle"/>. Use the
/// callbacks when the behaviour belongs to the window definition, and the events when a caller
/// wants to observe a window it did not open.
/// </para>
/// <para>
/// Callbacks are raised on the Blazor synchronization context, so they may touch component state
/// directly. They are not raised for the state a window is created in - read
/// <see cref="IWindowHandle.State"/> instead once <c>OpenAsync</c> returns.
/// </para>
/// </remarks>
/// <example>
/// <code>
/// var options = new WindowOptions
/// {
///     Width = "640",
///     Height = "480",
///     Class = "modern no-full",
///     OnClose = () =&gt; confirmed,           // return false to keep the window open
///     OnResize = (w, h) =&gt; Log(w, h)
/// };
/// </code>
/// </example>
public class WindowOptions : BasicWindowOptions
{
    /// <summary>
    /// Raised once the window exists in the browser, immediately before
    /// <c>OpenAsync</c> returns its handle.
    /// </summary>
    [JsonIgnore]
    public Action OnCreate { get; set; }

    /// <summary>
    /// Raised when the window moved, with the new x and y position in pixels.
    /// </summary>
    /// <remarks>
    /// Fires continuously while the user drags the window. Use
    /// <see cref="IWindowHandle.Moved"/> for the same event with numeric arguments.
    /// </remarks>
    [JsonIgnore]
    public Action<string, string> OnMove { get; set; }

    /// <summary>
    /// Raised when the window was resized, with the new width and height in pixels.
    /// </summary>
    /// <remarks>
    /// Fires continuously while the user drags a resize handle. Use
    /// <see cref="IWindowHandle.Resized"/> for the same event with numeric arguments.
    /// </remarks>
    [JsonIgnore]
    public Action<string, string> OnResize { get; set; }

    /// <summary>
    /// Raised when the window entered fullscreen. The argument is always
    /// <see langword="true"/>; leaving fullscreen raises <see cref="OnRestore"/>.
    /// </summary>
    [JsonIgnore]
    public Action<bool?> OnFullScreen { get; set; }

    /// <summary>
    /// Raised when the window was minimized. The argument is always
    /// <see langword="true"/>; leaving the minimized state raises <see cref="OnRestore"/>.
    /// </summary>
    [JsonIgnore]
    public Action<bool?> OnMinimize { get; set; }

    /// <summary>
    /// Raised when the window was maximized. The argument is always
    /// <see langword="true"/>; leaving the maximized state raises <see cref="OnRestore"/>.
    /// </summary>
    [JsonIgnore]
    public Action<bool?> OnMaximize { get; set; }

    /// <summary>
    /// Raised when the window returned to its windowed state from fullscreen, minimized or
    /// maximized.
    /// </summary>
    [JsonIgnore]
    public Action OnRestore { get; set; }

    /// <summary>
    /// Raised when the window was hidden. The argument is always <see langword="true"/>.
    /// </summary>
    [JsonIgnore]
    public Action<bool?> OnHide { get; set; }

    /// <summary>
    /// Raised when a hidden window was shown again. The argument is always <see langword="true"/>.
    /// </summary>
    [JsonIgnore]
    public Action<bool?> OnShow { get; set; }

    /// <summary>
    /// Raised when the iframe created from <see cref="BasicWindowOptions.Url"/> finished loading.
    /// </summary>
    [JsonIgnore]
    public Action OnLoad { get; set; }

    /// <summary>
    /// Close guard. Return <see langword="false"/> to keep the window open, anything else to let
    /// the close proceed.
    /// </summary>
    /// <remarks>
    /// Skipped when the window is closed with <c>force: true</c>. When both this and
    /// <see cref="OnCloseAsync"/> are set, both run and either one can veto the close.
    /// </remarks>
    [JsonIgnore]
    public Func<bool> OnClose { get; set; }

    /// <summary>
    /// Asynchronous close guard. Return <see langword="false"/> to keep the window open, anything
    /// else to let the close proceed.
    /// </summary>
    /// <remarks>
    /// Use this to await a confirmation before the window disappears. Skipped when the window is
    /// closed with <c>force: true</c>.
    /// </remarks>
    /// <example>
    /// <code>
    /// OnCloseAsync = async () =&gt; await confirmService.AskAsync("Discard changes?")
    /// </code>
    /// </example>
    [JsonIgnore]
    public Func<Task<bool>> OnCloseAsync { get; set; }

    /// <summary>
    /// Raised when the window gained focus. The argument is always <see langword="true"/>.
    /// </summary>
    [JsonIgnore]
    public Action<bool?> OnFocus { get; set; }

    /// <summary>
    /// Raised when the window lost focus. The argument is always <see langword="true"/>.
    /// </summary>
    [JsonIgnore]
    public Action<bool?> OnBlur { get; set; }

    /// <summary>
    /// Raised after the window was closed and removed from the DOM, with the result it produced.
    /// </summary>
    [JsonIgnore]
    public Action<WindowResult> OnClosed { get; set; }
}
