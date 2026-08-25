using Microsoft.AspNetCore.Components;
using System.Text.Json.Serialization;

namespace BlazorWinbox;

/// <summary>
/// Options that can be applied to every window at once. Pass an instance to
/// <see cref="WindowProvider.GlobalWindowsOptions"/> to define application wide defaults.
/// </summary>
/// <remarks>
/// Per-window values always win: anything left unset on a <see cref="WindowOptions"/> instance
/// falls back to the value configured here, and <see cref="Class"/> is the one exception - the
/// global and the per-window class lists are concatenated rather than replaced.
/// </remarks>
public class GlobalWindowOptions
{
    // configuration:

    /// <summary>
    /// Initial z-index of the window. WinBox increases the z-index automatically whenever a
    /// window is focused, so this only defines the starting point.
    /// </summary>
    [JsonPropertyName("index")]
    public int? Index { get; set; }

    /// <summary>
    /// The element the window is appended to. Defaults to <c>document.body</c>.
    /// </summary>
    /// <remarks>
    /// Multiple roots are only partially supported by WinBox: all windows share a single
    /// viewport calculation regardless of which root they were appended to.
    /// </remarks>
    [JsonPropertyName("root")]
    public ElementReference? Root { get; set; }

    /// <summary>
    /// One or more class names added to the window element, separated by whitespace.
    /// Used for custom styling, for the bundled themes and for WinBox's built-in control classes.
    /// <para>WinBox ships these control classes, which can also be toggled at runtime through
    /// <see cref="IWindowHandle.AddClassAsync(string, System.Threading.CancellationToken)"/> and
    /// <see cref="IWindowHandle.RemoveClassAsync(string, System.Threading.CancellationToken)"/>:</para>
    /// <list type="table">
    ///    <item><term>no-animation</term><description>Disables the window's transition animation</description></item>
    ///    <item><term>no-shadow</term><description>Disables the window's drop shadow</description></item>
    ///    <item><term>no-header</term><description>Hides the window header including title and toolbar</description></item>
    ///    <item><term>no-min</term><description>Hides the minimize icon</description></item>
    ///    <item><term>no-max</term><description>Hides the maximize icon</description></item>
    ///    <item><term>no-full</term><description>Hides the fullscreen icon</description></item>
    ///    <item><term>no-close</term><description>Hides the close icon</description></item>
    ///    <item><term>no-resize</term><description>Disables resizing</description></item>
    ///    <item><term>no-move</term><description>Disables moving</description></item>
    ///    <item><term>modern</term><description>Bundled theme, requires css/themes/modern.min.css</description></item>
    ///    <item><term>white</term><description>Bundled theme, requires css/themes/white.min.css</description></item>
    ///</list>
    /// </summary>
    [JsonPropertyName("class")]
    public string Class { get; set; }

    // appearance:

    /// <summary>
    /// Background of the window frame. Accepts anything the CSS <c>background</c> shorthand
    /// accepts: colors, transparent colors, hsl, gradients and background images.
    /// </summary>
    [JsonPropertyName("background")]
    public string Background { get; set; }

    /// <summary>
    /// Width of the border drawn around the window body. Plain numbers are treated as pixels;
    /// any CSS length unit is also accepted.
    /// </summary>
    [JsonPropertyName("border")]
    public string Border { get; set; }

    /// <summary>
    /// Height of the title bar in pixels. Defaults to <c>35</c>.
    /// </summary>
    [JsonPropertyName("header")]
    public double? Header { get; set; }

    // initial state:

    /// <summary>
    /// Shows the window as a modal: it is centered and the rest of the page is dimmed and
    /// cannot be interacted with. Defaults to <see langword="false"/>.
    /// </summary>
    [JsonPropertyName("modal")]
    public bool? Modal { get; set; }

    // dimension:

    /// <summary>Initial width of the window. Supports the units <c>px</c> and <c>%</c>.</summary>
    [JsonPropertyName("width")]
    public string Width { get; set; }

    /// <summary>Initial height of the window. Supports the units <c>px</c> and <c>%</c>.</summary>
    [JsonPropertyName("height")]
    public string Height { get; set; }

    /// <summary>
    /// Minimal width of the window. Supports the units <c>px</c> and <c>%</c>, where the
    /// percentage is relative to <see cref="MaxWidth"/>. Defaults to <c>150</c>.
    /// </summary>
    [JsonPropertyName("minwidth")]
    public string MinWidth { get; set; }

    /// <summary>
    /// Minimal height of the window. Supports the units <c>px</c> and <c>%</c>, where the
    /// percentage is relative to <see cref="MaxHeight"/>. Defaults to the title bar height.
    /// </summary>
    [JsonPropertyName("minheight")]
    public string MinHeight { get; set; }

    /// <summary>
    /// Maximum width of the window. Supports the units <c>px</c> and <c>%</c>.
    /// Defaults to the width of the available viewport.
    /// </summary>
    [JsonPropertyName("maxwidth")]
    public string MaxWidth { get; set; }

    /// <summary>
    /// Maximum height of the window. Supports the units <c>px</c> and <c>%</c>.
    /// Defaults to the height of the available viewport.
    /// </summary>
    [JsonPropertyName("maxheight")]
    public string MaxHeight { get; set; }

    /// <summary>
    /// Sizes the window to fit its contents when it is created. The measurement happens once,
    /// during creation, and is clamped by the min/max dimensions.
    /// </summary>
    [JsonPropertyName("autosize")]
    public bool? AutoSize { get; set; }

    /// <summary>
    /// Allows the window to be dragged past the border of its viewport. WinBox always keeps a
    /// 30 pixel strip of the window reachable so it can be dragged back.
    /// </summary>
    [JsonPropertyName("overflow")]
    public bool? Overflow { get; set; }

    // position:

    /// <summary>
    /// Initial horizontal position. Supports the keywords <c>"right"</c> and <c>"center"</c>
    /// as well as the units <c>px</c> and <c>%</c>.
    /// </summary>
    [JsonPropertyName("x")]
    public string X { get; set; }

    /// <summary>
    /// Initial vertical position. Supports the keywords <c>"bottom"</c> and <c>"center"</c>
    /// as well as the units <c>px</c> and <c>%</c>.
    /// </summary>
    [JsonPropertyName("y")]
    public string Y { get; set; }

    /// <summary>
    /// Top boundary of the area the window may occupy. Supports the units <c>px</c> and <c>%</c>.
    /// Also used to build custom split screen layouts.
    /// </summary>
    [JsonPropertyName("top")]
    public string Top { get; set; }

    /// <summary>
    /// Bottom boundary of the area the window may occupy. Supports the units <c>px</c> and <c>%</c>.
    /// Also used to build custom split screen layouts.
    /// </summary>
    [JsonPropertyName("bottom")]
    public string Bottom { get; set; }

    /// <summary>
    /// Right boundary of the area the window may occupy. Supports the units <c>px</c> and <c>%</c>.
    /// Also used to build custom split screen layouts.
    /// </summary>
    [JsonPropertyName("right")]
    public string Right { get; set; }

    /// <summary>
    /// Left boundary of the area the window may occupy. Supports the units <c>px</c> and <c>%</c>.
    /// Also used to build custom split screen layouts.
    /// </summary>
    [JsonPropertyName("left")]
    public string Left { get; set; }

    /// <summary>
    /// Copies every value that is still unset on this instance from <paramref name="defaults"/>.
    /// Class names are concatenated instead of replaced.
    /// </summary>
    internal void ApplyDefaults(GlobalWindowOptions defaults)
    {
        if (defaults is null)
        {
            return;
        }

        Class = JoinClasses(defaults.Class, Class);

        Index ??= defaults.Index;
        Root ??= defaults.Root;
        Header ??= defaults.Header;
        Modal ??= defaults.Modal;
        AutoSize ??= defaults.AutoSize;
        Overflow ??= defaults.Overflow;

        Background = Fallback(Background, defaults.Background);
        Border = Fallback(Border, defaults.Border);
        Width = Fallback(Width, defaults.Width);
        Height = Fallback(Height, defaults.Height);
        MinWidth = Fallback(MinWidth, defaults.MinWidth);
        MinHeight = Fallback(MinHeight, defaults.MinHeight);
        MaxWidth = Fallback(MaxWidth, defaults.MaxWidth);
        MaxHeight = Fallback(MaxHeight, defaults.MaxHeight);
        X = Fallback(X, defaults.X);
        Y = Fallback(Y, defaults.Y);
        Top = Fallback(Top, defaults.Top);
        Bottom = Fallback(Bottom, defaults.Bottom);
        Right = Fallback(Right, defaults.Right);
        Left = Fallback(Left, defaults.Left);
    }

    /// <summary>
    /// Creates a shallow copy, preserving the runtime type so that derived option classes survive.
    /// The wrapper copies the caller's options before applying defaults, so that an options
    /// instance can safely be reused to open several windows.
    /// </summary>
    internal GlobalWindowOptions ShallowCopy() => (GlobalWindowOptions)MemberwiseClone();

    private static string Fallback(string value, string fallback) =>
        string.IsNullOrEmpty(value) ? fallback : value;

    private static string JoinClasses(string first, string second)
    {
        if (string.IsNullOrWhiteSpace(first))
        {
            return second;
        }

        if (string.IsNullOrWhiteSpace(second))
        {
            return first;
        }

        return first.Trim() + " " + second.Trim();
    }
}
