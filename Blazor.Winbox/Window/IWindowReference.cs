using Microsoft.AspNetCore.Components;

namespace BlazorWinbox;

/// <summary>
/// The render-side view of a window: what <see cref="WindowProvider"/> needs in order to render
/// a window's content and drop it again once the window closed.
/// </summary>
/// <remarks>
/// Every <see cref="IWindowHandle"/> returned by <see cref="IWindowManager"/> also implements this
/// interface, so a reference received from
/// <see cref="IWindowManager.OnWindowInstanceAdded"/> can be cast to <see cref="IWindowHandle"/>
/// to control the window it belongs to.
/// </remarks>
public interface IWindowReference
{
    /// <summary>The identifier the window is tracked by.</summary>
    Guid Id { get; }

    /// <summary>Completes when the window is closed, with the result it was closed with.</summary>
    Task<WindowResult> Result { get; }

    /// <summary>The content <see cref="WindowProvider"/> renders for this window.</summary>
    RenderFragment RenderFragment { get; set; }

    /// <summary>Closes the window with a cancelled result, without running the close guards.</summary>
    void Close();

    /// <summary>Closes the window without running the close guards.</summary>
    /// <param name="result">The result to complete the window with.</param>
    void Close(WindowResult result);

    /// <summary>Assigns the content <see cref="WindowProvider"/> renders for this window.</summary>
    /// <param name="rf">The render fragment to render.</param>
    void InjectRenderFragment(RenderFragment rf);
}
