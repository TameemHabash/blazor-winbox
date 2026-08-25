using Microsoft.AspNetCore.Components;

namespace BlazorWinbox;

/// <summary>
/// The window reference implementation used by Blazor.Winbox 0.2.x.
/// </summary>
/// <remarks>
/// Kept for source compatibility only. <see cref="WindowHandle"/> implements both
/// <see cref="IWindowReference"/> and <see cref="IWindowHandle"/> and is what
/// <see cref="WinBoxWindowManager"/> creates now.
/// </remarks>
[Obsolete("Use WindowHandle, which implements both IWindowReference and IWindowHandle.")]
public class WinBoxWindowReference : IWindowReference
{
    private readonly TaskCompletionSource<WindowResult> _resultCompletion = new();

    /// <summary>Creates a reference for a window.</summary>
    /// <param name="elementId">The identifier of the window.</param>
    public WinBoxWindowReference(Guid elementId)
    {
        Id = elementId;
        Result = _resultCompletion.Task;
    }

    /// <inheritdoc />
    public Guid Id { get; }

    /// <inheritdoc />
    public RenderFragment RenderFragment { get; set; }

    /// <inheritdoc />
    public Task<WindowResult> Result { get; }

    /// <inheritdoc />
    public void Close() => Close(WindowResult.Cancel());

    /// <inheritdoc />
    public void Close(WindowResult result) => _resultCompletion.TrySetResult(result);

    /// <inheritdoc />
    public void InjectRenderFragment(RenderFragment rf) => RenderFragment = rf;
}
