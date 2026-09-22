using System.Text.Json.Serialization;

namespace BlazorWinbox;

/// <summary>
/// An immutable snapshot of a WinBox window as it exists in the browser.
/// </summary>
/// <remarks>
/// A snapshot is produced every time the wrapper calls into JavaScript, which is why
/// <see cref="IWindowHandle.State"/> stays current without extra round trips. Call
/// <see cref="IWindowHandle.RefreshStateAsync(System.Threading.CancellationToken)"/> to
/// re-read the state after the window was changed by the user through the toolbar or by
/// dragging.
/// </remarks>
public sealed record WindowState
{
    /// <summary>The DOM id of the window element, as passed to WinBox.</summary>
    [JsonPropertyName("id")]
    public string Id { get; init; }

    /// <summary>The current window title.</summary>
    [JsonPropertyName("title")]
    public string Title { get; init; }

    /// <summary>Distance in pixels between the left viewport edge and the window.</summary>
    [JsonPropertyName("x")]
    public double X { get; init; }

    /// <summary>Distance in pixels between the top viewport edge and the window.</summary>
    [JsonPropertyName("y")]
    public double Y { get; init; }

    /// <summary>The window width in pixels.</summary>
    [JsonPropertyName("width")]
    public double Width { get; init; }

    /// <summary>The window height in pixels.</summary>
    [JsonPropertyName("height")]
    public double Height { get; init; }

    /// <summary>Top boundary of the area the window is confined to, in pixels.</summary>
    [JsonPropertyName("top")]
    public double Top { get; init; }

    /// <summary>Right boundary of the area the window is confined to, in pixels.</summary>
    [JsonPropertyName("right")]
    public double Right { get; init; }

    /// <summary>Bottom boundary of the area the window is confined to, in pixels.</summary>
    [JsonPropertyName("bottom")]
    public double Bottom { get; init; }

    /// <summary>Left boundary of the area the window is confined to, in pixels.</summary>
    [JsonPropertyName("left")]
    public double Left { get; init; }

    /// <summary>The current z-index. WinBox raises it every time the window is focused.</summary>
    [JsonPropertyName("index")]
    public int Index { get; init; }

    /// <summary>Whether the window is currently minimized.</summary>
    [JsonPropertyName("min")]
    public bool IsMinimized { get; init; }

    /// <summary>Whether the window is currently maximized.</summary>
    [JsonPropertyName("max")]
    public bool IsMaximized { get; init; }

    /// <summary>Whether the window body is currently displayed fullscreen.</summary>
    [JsonPropertyName("full")]
    public bool IsFullscreen { get; init; }

    /// <summary>Whether the window is currently hidden.</summary>
    [JsonPropertyName("hidden")]
    public bool IsHidden { get; init; }

    /// <summary>Whether the window currently holds the focus.</summary>
    [JsonPropertyName("focused")]
    public bool IsFocused { get; init; }

    /// <summary>Whether the window is neither minimized, maximized nor fullscreen.</summary>
    [JsonIgnore]
    public bool IsRestored => !IsMinimized && !IsMaximized && !IsFullscreen;

    /// <summary>Returns a short, human readable description, useful when logging.</summary>
    public override string ToString() =>
        $"{Id} ({Width}x{Height} @ {X},{Y}{(IsMinimized ? ", minimized" : string.Empty)}{(IsMaximized ? ", maximized" : string.Empty)}{(IsFullscreen ? ", fullscreen" : string.Empty)}{(IsHidden ? ", hidden" : string.Empty)})";

    internal static readonly WindowState Empty = new() { Id = string.Empty, Title = string.Empty };
}
