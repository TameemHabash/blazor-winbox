using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using System.ComponentModel;

namespace BlazorWinbox;

/// <summary>
/// Hosts the content of one window. <see cref="WindowProvider"/> renders these; application code
/// receives one through a cascading parameter and uses it to control the window it lives in.
/// </summary>
/// <remarks>
/// The component owns the element that is mounted into the WinBox body, and creates the WinBox
/// instance once that element has rendered. That is what makes
/// <see cref="IWindowManager.OpenAsync{TComponent}(string, WindowParameters, WindowOptions, CancellationToken)"/>
/// able to hand back a window that is ready to use.
/// </remarks>
/// <example>
/// <code>
/// @* inside a component rendered in a window *@
/// [CascadingParameter] public WindowInstance WindowInstance { get; set; }
///
/// private Task SaveAsync() =&gt; WindowInstance.Window.CloseAsync(WindowResult.Ok(_document));
/// </code>
/// </example>
public partial class WindowInstance : ComponentBase
{
    private ElementReference _hostElement;

    /// <summary>The handle of the window this instance renders into.</summary>
    [Parameter]
    [EditorRequired]
    public WindowHandle Handle { get; set; }

    /// <summary>The content rendered inside the window body.</summary>
    [Parameter]
    public RenderFragment Content { get; set; }

    /// <summary>
    /// The application wide defaults cascaded by <see cref="WindowProvider"/>. They are already
    /// merged into <see cref="Options"/> by the time the window is created.
    /// </summary>
    [CascadingParameter]
    public GlobalWindowOptions GlobalWindowOptions { get; set; }

    /// <summary>
    /// The window this instance is rendered in. Use it to control the window from the hosted
    /// component: resize it, rename it, or close it with a result.
    /// </summary>
    public IWindowHandle Window => Handle;

    /// <summary>The identifier of the window.</summary>
    public Guid Id => Handle?.Id ?? Guid.Empty;

    /// <summary>The effective options the window was created with.</summary>
    public WindowOptions Options => Handle?.Options;

    /// <summary>
    /// Creates the WinBox window as soon as the element that gets mounted into it exists.
    /// </summary>
    /// <param name="firstRender">Whether this is the component's first render.</param>
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (!firstRender || Handle is null)
        {
            return;
        }

        try
        {
            await Handle.CreateAsync(_hostElement, CancellationToken.None);
        }
        catch (Exception)
        {
            // The failure is already carried by the handle's creation task, which is what
            // IWindowManager.OpenAsync awaits. Rethrowing here would only report it twice.
        }
    }

    #region window control

    /// <summary>
    /// Closes the window, running the configured close guards first.
    /// </summary>
    /// <param name="result">The result to complete the window with.</param>
    public Task CloseAsync(WindowResult result) =>
        Handle is null ? Task.CompletedTask : Handle.CloseAsync(result, force: false);

    /// <summary>
    /// Closes the window with a cancelled result, running the configured close guards first.
    /// </summary>
    [JSInvokable]
    public Task CloseAsync() => CloseAsync(WindowResult.Cancel());

    /// <summary>Closes the window without running any close guard.</summary>
    public void ForceClose() => ForceClose(WindowResult.Cancel());

    /// <summary>Closes the window without running any close guard.</summary>
    /// <param name="result">The result to complete the window with.</param>
    public void ForceClose(WindowResult result) => Forget(window => window.CloseAsync(result, force: true));

    /// <summary>Closes the window without running any close guard.</summary>
    /// <param name="result">The result to complete the window with.</param>
    public Task ForceCloseAsync(WindowResult result) =>
        Handle is null ? Task.CompletedTask : Handle.CloseAsync(result, force: true);

    /// <summary>Displays the window body fullscreen.</summary>
    /// <param name="state"><see langword="false"/> to restore the window instead.</param>
    public void Fullscreen(bool? state = null) =>
        Forget(window => state is false ? window.RestoreAsync() : window.FullscreenAsync());

    /// <summary>Hides the window without destroying it.</summary>
    /// <param name="state"><see langword="false"/> to show the window instead.</param>
    public void Hide(bool? state = null) =>
        Forget(window => state is false ? window.ShowAsync() : window.HideAsync());

    /// <summary>Shows a hidden window again.</summary>
    /// <param name="state"><see langword="false"/> to hide the window instead.</param>
    public void Show(bool? state = null) =>
        Forget(window => state is false ? window.HideAsync() : window.ShowAsync());

    /// <summary>Maximizes the window to fill its viewport.</summary>
    /// <param name="state"><see langword="false"/> to restore the window instead.</param>
    public void Maximize(bool? state = null) =>
        Forget(window => state is false ? window.RestoreAsync() : window.MaximizeAsync());

    /// <summary>Minimizes the window.</summary>
    /// <param name="state"><see langword="false"/> to restore the window instead.</param>
    public void Minimize(bool? state = null) =>
        Forget(window => state is false ? window.RestoreAsync() : window.MinimizeAsync());

    /// <summary>Returns the window to its windowed state.</summary>
    public void Restore() => Forget(window => window.RestoreAsync());

    /// <summary>Brings the window to the front and gives it the focus.</summary>
    /// <param name="state"><see langword="false"/> to blur the window instead.</param>
    public void Focus(bool? state = null) =>
        Forget(window => state is false ? window.BlurAsync() : window.FocusAsync());

    /// <summary>Removes the focus from the window.</summary>
    /// <param name="state"><see langword="false"/> to focus the window instead.</param>
    public void Blur(bool? state = null) =>
        Forget(window => state is false ? window.FocusAsync() : window.BlurAsync());

    /// <summary>Moves the window.</summary>
    /// <param name="x">Supports <c>"right"</c>, <c>"center"</c> and the units <c>px</c> and <c>%</c>.</param>
    /// <param name="y">Supports <c>"bottom"</c>, <c>"center"</c> and the units <c>px</c> and <c>%</c>.</param>
    public void Move(string x, string y) => Forget(window => window.MoveAsync(x, y));

    /// <summary>Resizes the window.</summary>
    /// <param name="width">Supports the units <c>px</c> and <c>%</c>.</param>
    /// <param name="height">Supports the units <c>px</c> and <c>%</c>.</param>
    public void Resize(string width, string height) => Forget(window => window.ResizeAsync(width, height));

    /// <summary>Sets the text shown in the title bar.</summary>
    /// <param name="title">The new title.</param>
    public void SetTitle(string title) => Forget(window => window.SetTitleAsync(title));

    /// <summary>Sets the background of the window frame.</summary>
    /// <param name="backgroundColor">Anything the CSS <c>background</c> shorthand accepts.</param>
    public void SetBackground(string backgroundColor) => Forget(window => window.SetBackgroundAsync(backgroundColor));

    /// <summary>Adds a class name to the window element.</summary>
    /// <param name="cssClass">The class name to add.</param>
    public void AddClass(string cssClass) => Forget(window => window.AddClassAsync(cssClass));

    /// <summary>Removes a class name from the window element.</summary>
    /// <param name="cssClass">The class name to remove.</param>
    public void RemoveClass(string cssClass) => Forget(window => window.RemoveClassAsync(cssClass));

    /// <summary>Toggles a class name on the window element.</summary>
    /// <param name="cssClass">The class name to toggle.</param>
    public void ToggleClass(string cssClass) => Forget(window => window.ToggleClassAsync(cssClass));

    /// <summary>Mounts a DOM element into the window body, replacing its content.</summary>
    /// <param name="windowContent">The element to mount.</param>
    public void Mount(ElementReference windowContent) => Forget(window => window.MountAsync(windowContent));

    #endregion

    /// <summary>
    /// Closes the window in response to the WinBox toolbar's close button.
    /// </summary>
    [Obsolete("No longer invoked from JavaScript. The close button is handled by IWindowHandle.")]
    [EditorBrowsable(EditorBrowsableState.Never)]
    [JSInvokable]
    public void OnXClose() => ForceClose(WindowResult.Cancel());

    /// <summary>
    /// Runs a window operation without awaiting it, for the synchronous helpers above.
    /// </summary>
    private void Forget(Func<IWindowHandle, Task> operation)
    {
        if (Handle is not null)
        {
            _ = RunDetachedAsync(Handle, operation);
        }
    }

    private static async Task RunDetachedAsync(IWindowHandle window, Func<IWindowHandle, Task> operation)
    {
        try
        {
            await operation(window).ConfigureAwait(false);
        }
        catch (Exception xException) when (WinBoxInterop.IsTeardown(xException))
        {
            // The browser is gone; nothing to report from a fire-and-forget call.
        }
    }
}
