using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using System.ComponentModel;
using System.Text.Json.Serialization;

namespace BlazorWinbox;

/// <summary>
/// The per-window options that carry data only, so that the whole object can be serialized and
/// handed to WinBox.js. <see cref="WindowOptions"/> adds the callbacks on top.
/// </summary>
public class BasicWindowOptions : GlobalWindowOptions
{
    // configuration:

    /// <summary>
    /// The DOM id of the window element. Leave it unset to let the wrapper derive a unique id
    /// from <see cref="IWindowHandle.Id"/>. Set it only when an external stylesheet or test
    /// needs to address the window by a stable id.
    /// </summary>
    [JsonPropertyName("id")]
    public string Id { get; set; }

    /// <summary>
    /// A custom window layout to clone instead of WinBox's default template. The element must
    /// contain the <c>wb-body</c>, <c>wb-title</c>, <c>wb-control</c> and resize handle elements
    /// that WinBox queries by class name.
    /// </summary>
    [JsonPropertyName("template")]
    public ElementReference? Template { get; set; }

    /// <summary>
    /// The element mounted into the window body. The wrapper sets this automatically for
    /// component windows, so it only needs to be assigned when a plain DOM element is hosted.
    /// </summary>
    [JsonPropertyName("mount")]
    [EditorBrowsable(EditorBrowsableState.Never)]
    public ElementReference? MountElement { get; set; }

    // appearance:

    /// <summary>
    /// The window title. A <c>Title</c> set on the <see cref="Window"/> component takes precedence
    /// over this value.
    /// </summary>
    [JsonPropertyName("title")]
    public string Title { get; set; }

    /// <summary>
    /// Url of the image shown in front of the title. Setting it makes the title bar icon visible.
    /// </summary>
    [JsonPropertyName("icon")]
    public string Icon { get; set; }

    // content:

    /// <summary>
    /// Raw HTML rendered into the window body. Ignored when the window hosts a Blazor component,
    /// because the mounted component element replaces the body content.
    /// </summary>
    /// <remarks>
    /// The value is assigned to <c>innerHTML</c> by WinBox and is not sanitized. Never pass
    /// untrusted input here.
    /// </remarks>
    [JsonPropertyName("html")]
    public string Html { get; set; }

    /// <summary>
    /// Url loaded into an iframe inside the window body. Ignored when the window hosts a Blazor
    /// component. Use <see cref="WindowOptions.OnLoad"/> to be notified once the iframe finished
    /// loading.
    /// </summary>
    [JsonPropertyName("url")]
    public string Url { get; set; }

    // initial state:

    /// <summary>
    /// Creates the window in maximized state. Defaults to <see langword="false"/>.
    /// </summary>
    [JsonPropertyName("max")]
    public bool? Max { get; set; }

    /// <summary>
    /// Creates the window in minimized state. Defaults to <see langword="false"/>.
    /// </summary>
    [JsonPropertyName("min")]
    public bool? Min { get; set; }

    /// <summary>
    /// Creates the window in hidden state. Defaults to <see langword="false"/>.
    /// </summary>
    [JsonPropertyName("hidden")]
    public bool? Hidden { get; set; }

    /// <summary>
    /// The element mounted into the window body.
    /// </summary>
    [Obsolete("Use MountElement, or let the library mount the component content for you. This property is kept for source compatibility only.")]
    [EditorBrowsable(EditorBrowsableState.Never)]
    [JsonIgnore]
    public ElementReference Mount
    {
        get => MountElement ?? default;
        set => MountElement = value;
    }

    /// <summary>
    /// No longer used. Close callbacks are routed through <see cref="IWindowHandle"/>.
    /// </summary>
    [Obsolete("No longer used. Close callbacks are routed through IWindowHandle and WindowOptions.OnClose.")]
    [EditorBrowsable(EditorBrowsableState.Never)]
    [JsonIgnore]
    public string XCloseHandlerName { get; set; }

    /// <summary>
    /// No longer used. Close callbacks are routed through <see cref="IWindowHandle"/>.
    /// </summary>
    [Obsolete("No longer used. Close callbacks are routed through IWindowHandle and WindowOptions.OnClose.")]
    [EditorBrowsable(EditorBrowsableState.Never)]
    [JsonIgnore]
    public string OnCloseHandlerName { get; set; }

    /// <summary>
    /// No longer used. The library owns the .NET object reference passed to JavaScript and
    /// disposes it when the window closes.
    /// </summary>
    [Obsolete("No longer used. The library owns and disposes the .NET object reference passed to JavaScript.")]
    [EditorBrowsable(EditorBrowsableState.Never)]
    [JsonIgnore]
    public DotNetObjectReference<WindowInstance> BlazorWindowInstanceReference { get; set; }

    /// <summary>
    /// Creates a shallow copy that contains the serializable options only.
    /// </summary>
    /// <param name="basicWindowOptions">The options to copy.</param>
    /// <returns>A new instance carrying the same values.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="basicWindowOptions"/> is <see langword="null"/>.</exception>
    [Obsolete("The options object is serialized directly, so copying is no longer necessary.")]
    [EditorBrowsable(EditorBrowsableState.Never)]
    public static BasicWindowOptions CreateCopy(BasicWindowOptions basicWindowOptions)
    {
        ArgumentNullException.ThrowIfNull(basicWindowOptions);

        BasicWindowOptions xReVal = new()
        {
            Id = basicWindowOptions.Id,
            Template = basicWindowOptions.Template,
            MountElement = basicWindowOptions.MountElement,
            Title = basicWindowOptions.Title,
            Icon = basicWindowOptions.Icon,
            Html = basicWindowOptions.Html,
            Url = basicWindowOptions.Url,
            Max = basicWindowOptions.Max,
            Min = basicWindowOptions.Min,
            Hidden = basicWindowOptions.Hidden
        };

        xReVal.ApplyDefaults(basicWindowOptions);
        return xReVal;
    }
}
