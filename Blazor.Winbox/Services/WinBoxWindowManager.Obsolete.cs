using Microsoft.AspNetCore.Components;
using System.ComponentModel;
using IComponent = Microsoft.AspNetCore.Components.IComponent;

namespace BlazorWinbox;

#pragma warning disable CS0618 // this file exists to implement the obsolete members

// Implementation of the synchronous API of Blazor.Winbox 0.2.x. Every member forwards to the
// asynchronous API. Because nothing here can be awaited, failures are swallowed rather than
// surfaced - which is exactly why IWindowHandle should be preferred.
public partial class WinBoxWindowManager
{
    /// <inheritdoc />
    [Obsolete("Use OpenAsync<TComponent>(), which returns an IWindowHandle that is ready to use.")]
    [EditorBrowsable(EditorBrowsableState.Never)]
    public IWindowReference Open<TComponent>(
        string title = null,
        WindowParameters windowParameters = null,
        WindowOptions windowOptions = null) where TComponent : IComponent =>
        AddComponentWindow(typeof(TComponent), title, windowParameters, windowOptions);

    /// <inheritdoc />
    [Obsolete("Use OpenAndWaitAsync<TComponent>(), which returns the full WindowResult.")]
    [EditorBrowsable(EditorBrowsableState.Never)]
    public async Task<object> OpenReValAsync<TComponent>(
        string title = null,
        WindowParameters windowParameters = null,
        WindowOptions windowOptions = null) where TComponent : IComponent
    {
        WindowResult xResult = await OpenAndWaitAsync<TComponent>(title, windowParameters, windowOptions)
            .ConfigureAwait(false);

        return xResult?.Cancelled is not false ? null : xResult.Data;
    }

    /// <inheritdoc />
    [Obsolete("No longer used. WindowInstance creates the WinBox window once its host element rendered.")]
    [EditorBrowsable(EditorBrowsableState.Never)]
    public void InjectComponentIntoWindow(string title, WindowOptions options)
    {
        // Intentionally empty: WindowInstance owns window creation now.
    }

    /// <inheritdoc />
    [Obsolete("Use TryGetWindow(Guid, out IWindowHandle) and check IWindowHandle.IsOpen.")]
    [EditorBrowsable(EditorBrowsableState.Never)]
    public bool HasJsWindowReference(Guid id) =>
        _windows.TryGetValue(id, out WindowHandle xHandle) && xHandle.IsOpen;

    /// <inheritdoc />
    [Obsolete("Use IWindowHandle.CloseAsync(WindowResult, bool, CancellationToken).")]
    [EditorBrowsable(EditorBrowsableState.Never)]
    public void CloseBlzr(Guid winId, WindowResult result) => Close(winId, result);

    /// <inheritdoc />
    [Obsolete("Use IWindowHandle.CloseAsync(WindowResult, bool, CancellationToken).")]
    [EditorBrowsable(EditorBrowsableState.Never)]
    public void Close(Guid winId, WindowResult result) =>
        Forget(winId, window => window.CloseAsync(result, force: true));

    /// <inheritdoc />
    [Obsolete("Use IWindowHandle.FullscreenAsync() and IWindowHandle.RestoreAsync().")]
    [EditorBrowsable(EditorBrowsableState.Never)]
    public void Fullscreen(Guid winId, bool? state = null) =>
        Forget(winId, window => state is false ? window.RestoreAsync() : window.FullscreenAsync());

    /// <inheritdoc />
    [Obsolete("Use IWindowHandle.HideAsync() and IWindowHandle.ShowAsync().")]
    [EditorBrowsable(EditorBrowsableState.Never)]
    public void Hide(Guid winId, bool? state = null) =>
        Forget(winId, window => state is false ? window.ShowAsync() : window.HideAsync());

    /// <inheritdoc />
    [Obsolete("Use IWindowHandle.MaximizeAsync() and IWindowHandle.RestoreAsync().")]
    [EditorBrowsable(EditorBrowsableState.Never)]
    public void Maximize(Guid winId, bool? state = null) =>
        Forget(winId, window => state is false ? window.RestoreAsync() : window.MaximizeAsync());

    /// <inheritdoc />
    [Obsolete("Use IWindowHandle.MinimizeAsync() and IWindowHandle.RestoreAsync().")]
    [EditorBrowsable(EditorBrowsableState.Never)]
    public void Minimize(Guid winId, bool? state = null) =>
        Forget(winId, window => state is false ? window.RestoreAsync() : window.MinimizeAsync());

    /// <inheritdoc />
    [Obsolete("Use IWindowHandle.MoveAsync(string, string, CancellationToken).")]
    [EditorBrowsable(EditorBrowsableState.Never)]
    public void Move(Guid winId, string x, string y) => Forget(winId, window => window.MoveAsync(x, y));

    /// <inheritdoc />
    [Obsolete("Use IWindowHandle.RemoveClassAsync(string, CancellationToken).")]
    [EditorBrowsable(EditorBrowsableState.Never)]
    public void RemoveClass(Guid winId, string cssClass) => Forget(winId, window => window.RemoveClassAsync(cssClass));

    /// <inheritdoc />
    [Obsolete("Use IWindowHandle.AddClassAsync(string, CancellationToken).")]
    [EditorBrowsable(EditorBrowsableState.Never)]
    public void AddClass(Guid id, string cssClass) => Forget(id, window => window.AddClassAsync(cssClass));

    /// <inheritdoc />
    [Obsolete("Use IWindowHandle.ResizeAsync(double, double, CancellationToken).")]
    [EditorBrowsable(EditorBrowsableState.Never)]
    public void Resize(Guid winId, string width, string height) =>
        Forget(winId, window => window.ResizeAsync(width, height));

    /// <inheritdoc />
    [Obsolete("Use IWindowHandle.RestoreAsync(CancellationToken).")]
    [EditorBrowsable(EditorBrowsableState.Never)]
    public void Restore(Guid winId) => Forget(winId, window => window.RestoreAsync());

    /// <inheritdoc />
    [Obsolete("Use IWindowHandle.SetBackgroundAsync(string, CancellationToken).")]
    [EditorBrowsable(EditorBrowsableState.Never)]
    public void SetBackground(Guid winId, string backgroundColor) =>
        Forget(winId, window => window.SetBackgroundAsync(backgroundColor));

    /// <inheritdoc />
    [Obsolete("Use IWindowHandle.SetTitleAsync(string, CancellationToken).")]
    [EditorBrowsable(EditorBrowsableState.Never)]
    public void SetTitle(Guid winId, string title) => Forget(winId, window => window.SetTitleAsync(title));

    /// <inheritdoc />
    [Obsolete("Use IWindowHandle.ShowAsync() and IWindowHandle.HideAsync().")]
    [EditorBrowsable(EditorBrowsableState.Never)]
    public void Show(Guid winId, bool? state = null) =>
        Forget(winId, window => state is false ? window.HideAsync() : window.ShowAsync());

    /// <inheritdoc />
    [Obsolete("Use IWindowHandle.ToggleClassAsync(string, CancellationToken).")]
    [EditorBrowsable(EditorBrowsableState.Never)]
    public void ToggleClass(Guid winId, string cssClass) => Forget(winId, window => window.ToggleClassAsync(cssClass));

    /// <inheritdoc />
    [Obsolete("Use IWindowHandle.FocusAsync() and IWindowHandle.BlurAsync().")]
    [EditorBrowsable(EditorBrowsableState.Never)]
    public void Focus(Guid winId, bool? state = null) =>
        Forget(winId, window => state is false ? window.BlurAsync() : window.FocusAsync());

    /// <inheritdoc />
    [Obsolete("Use IWindowHandle.BlurAsync() and IWindowHandle.FocusAsync().")]
    [EditorBrowsable(EditorBrowsableState.Never)]
    public void Blur(Guid winId, bool? state = null) =>
        Forget(winId, window => state is false ? window.FocusAsync() : window.BlurAsync());

    /// <inheritdoc />
    [Obsolete("Use IWindowHandle.MountAsync(ElementReference, CancellationToken).")]
    [EditorBrowsable(EditorBrowsableState.Never)]
    public void Mount(Guid winId, ElementReference windowContent) =>
        Forget(winId, window => window.MountAsync(windowContent));

    /// <summary>Creates the reference object used to track a window.</summary>
    /// <returns>A new window reference.</returns>
    [Obsolete("No longer used. Window references are created together with their IWindowHandle.")]
    [EditorBrowsable(EditorBrowsableState.Never)]
    public virtual IWindowReference CreateReference() => new WinBoxWindowReference(Guid.NewGuid());

    /// <summary>
    /// Starts an operation on a window and drops the resulting task. Only used by the obsolete
    /// synchronous members, which have no way of reporting completion or failure.
    /// </summary>
    private void Forget(Guid id, Func<IWindowHandle, Task> operation)
    {
        if (_windows.TryGetValue(id, out WindowHandle xHandle))
        {
            _ = RunDetachedAsync(xHandle, operation);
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

#pragma warning restore CS0618
