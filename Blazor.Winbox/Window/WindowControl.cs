using System.Text.Json.Serialization;

namespace BlazorWinbox;

/// <summary>
/// Describes a custom button that is added to a window's title bar toolbar.
/// </summary>
/// <example>
/// <code>
/// await window.AddControlAsync(new WindowControl
/// {
///     Class = "wb-help",
///     Image = "img/help.svg",
///     OnClick = () =&gt; Console.WriteLine("help clicked")
/// });
/// </code>
/// </example>
public sealed class WindowControl
{
    /// <summary>
    /// The CSS class applied to the control element. It doubles as the control's name:
    /// <see cref="IWindowHandle.RemoveControlAsync(string, System.Threading.CancellationToken)"/>
    /// looks the control up by this class, so it must be unique within the window.
    /// </summary>
    [JsonPropertyName("class")]
    public string Class { get; set; }

    /// <summary>
    /// Url of the image used as the control's background image. Relative urls are resolved
    /// against the host page.
    /// </summary>
    [JsonPropertyName("image")]
    public string Image { get; set; }

    /// <summary>
    /// Position of the control within the toolbar. <c>0</c> (the default) puts it in front of
    /// the built-in minimize, maximize, fullscreen and close buttons.
    /// </summary>
    [JsonPropertyName("index")]
    public int? Index { get; set; }

    /// <summary>
    /// Invoked when the control is clicked. The callback runs on the Blazor synchronization
    /// context, so it may update component state directly.
    /// </summary>
    [JsonIgnore]
    public Action OnClick { get; set; }
}
