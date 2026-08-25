using Microsoft.AspNetCore.Components;

namespace BlazorWinbox;

/// <summary>
/// An optional wrapper for the content of a window. It renders a full size element inside the
/// window body and keeps the window's title in sync with its <see cref="Title"/> parameter.
/// </summary>
/// <remarks>
/// Since v1.0 the window body is mounted by <see cref="WindowInstance"/>, so wrapping a component
/// in <c>&lt;Window&gt;</c> is no longer required - use it when you want a title bound to component
/// state, or a class and attributes on the body element.
/// </remarks>
/// <example>
/// <code>
/// &lt;Window Title="@($"Order {OrderId}")" Class="p-3"&gt;
///     &lt;h1&gt;Order @OrderId&lt;/h1&gt;
/// &lt;/Window&gt;
/// </code>
/// </example>
public partial class Window : ComponentBase
{
    private string _appliedTitle;
    private bool _titleApplied;

    /// <summary>
    /// The window title. Overrides <see cref="BasicWindowOptions.Title"/>, and updates the title
    /// bar whenever it changes.
    /// </summary>
    [Parameter]
    public string Title { get; set; }

    /// <summary>Class names applied to the element that wraps the window content.</summary>
    [Parameter]
    public string Class { get; set; }

    /// <summary>The window content.</summary>
    [Parameter]
    public RenderFragment ChildContent { get; set; }

    /// <summary>Any other attribute is applied to the element that wraps the window content.</summary>
    [Parameter(CaptureUnmatchedValues = true)]
    public Dictionary<string, object> UserAttributes { get; set; } = new();

    /// <summary>The window this content is rendered in.</summary>
    [CascadingParameter]
    public WindowInstance WindowInstance { get; set; }

    /// <summary>The window manager of the current scope.</summary>
    [Inject]
    public IWindowManager WindowManager { get; set; }

    /// <summary>
    /// Applies <see cref="Title"/>. Before the window exists it goes into the options, so the
    /// window is created with the right title; afterwards the title bar is updated directly.
    /// </summary>
    protected override async Task OnParametersSetAsync()
    {
        if (WindowInstance?.Window is null)
        {
            return;
        }

        if (_titleApplied && string.Equals(Title, _appliedTitle, StringComparison.Ordinal))
        {
            return;
        }

        _appliedTitle = Title;
        _titleApplied = true;

        if (Title is null)
        {
            return;
        }

        IWindowHandle xWindow = WindowInstance.Window;

        if (xWindow.IsOpen)
        {
            await xWindow.SetTitleAsync(Title);
        }
        else
        {
            xWindow.Options.Title = Title;
        }
    }
}
