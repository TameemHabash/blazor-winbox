using Microsoft.AspNetCore.Components;
using System.ComponentModel;
using IComponent = Microsoft.AspNetCore.Components.IComponent;

namespace BlazorWinbox;

// The members below are the synchronous API of Blazor.Winbox 0.2.x. They are kept so that
// existing applications keep compiling, and they all forward to the asynchronous API without
// awaiting it. Prefer IWindowHandle: it reports failures and lets callers observe completion.
public partial interface IWindowManager
{
    /// <summary>
    /// Opens a window hosting <typeparamref name="TComponent"/> without waiting for it to be
    /// created in the browser.
    /// </summary>
    /// <typeparam name="TComponent">The Blazor component rendered inside the window.</typeparam>
    /// <param name="title">The window title.</param>
    /// <param name="windowParameters">Parameters passed to the component, by parameter name.</param>
    /// <param name="windowOptions">The window options.</param>
    /// <returns>
    /// A reference to the window. It is also the <see cref="IWindowHandle"/> for the window, so
    /// it can be cast once the window exists.
    /// </returns>
    [Obsolete("Use OpenAsync<TComponent>(), which returns an IWindowHandle that is ready to use.")]
    [EditorBrowsable(EditorBrowsableState.Never)]
    IWindowReference Open<TComponent>(string title = null, WindowParameters windowParameters = null, WindowOptions windowOptions = null)
        where TComponent : IComponent;

    /// <summary>
    /// Opens a window hosting <typeparamref name="TComponent"/> and waits for the data it returns.
    /// </summary>
    /// <typeparam name="TComponent">The Blazor component rendered inside the window.</typeparam>
    /// <param name="title">The window title.</param>
    /// <param name="windowParameters">Parameters passed to the component, by parameter name.</param>
    /// <param name="windowOptions">The window options.</param>
    /// <returns>The data of the window result, or <see langword="null"/> when it was cancelled.</returns>
    [Obsolete("Use OpenAndWaitAsync<TComponent>(), which returns the full WindowResult.")]
    [EditorBrowsable(EditorBrowsableState.Never)]
    Task<object> OpenReValAsync<TComponent>(string title = null, WindowParameters windowParameters = null, WindowOptions windowOptions = null)
        where TComponent : IComponent;

    /// <summary>No longer used: the window is created by <see cref="WindowInstance"/> itself.</summary>
    /// <param name="title">Ignored.</param>
    /// <param name="options">Ignored.</param>
    [Obsolete("No longer used. WindowInstance creates the WinBox window once its host element rendered.")]
    [EditorBrowsable(EditorBrowsableState.Never)]
    void InjectComponentIntoWindow(string title, WindowOptions options);

    /// <summary>Whether a window with this id is currently open.</summary>
    /// <param name="id">The window id.</param>
    /// <returns><see langword="true"/> when the window exists in the browser.</returns>
    [Obsolete("Use TryGetWindow(Guid, out IWindowHandle) and check IWindowHandle.IsOpen.")]
    [EditorBrowsable(EditorBrowsableState.Never)]
    bool HasJsWindowReference(Guid id);

    /// <summary>Closes a window.</summary>
    /// <param name="winId">The window id.</param>
    /// <param name="result">The result to complete the window with.</param>
    [Obsolete("Use IWindowHandle.CloseAsync(WindowResult, bool, CancellationToken).")]
    [EditorBrowsable(EditorBrowsableState.Never)]
    void CloseBlzr(Guid winId, WindowResult result);

    /// <summary>Closes a window.</summary>
    /// <param name="winId">The window id.</param>
    /// <param name="result">The result to complete the window with.</param>
    [Obsolete("Use IWindowHandle.CloseAsync(WindowResult, bool, CancellationToken).")]
    [EditorBrowsable(EditorBrowsableState.Never)]
    void Close(Guid winId, WindowResult result);

    /// <summary>Toggles the fullscreen state of a window.</summary>
    /// <param name="winId">The window id.</param>
    /// <param name="state"><see langword="false"/> to restore the window instead.</param>
    [Obsolete("Use IWindowHandle.FullscreenAsync() and IWindowHandle.RestoreAsync().")]
    [EditorBrowsable(EditorBrowsableState.Never)]
    void Fullscreen(Guid winId, bool? state = null);

    /// <summary>Hides a window.</summary>
    /// <param name="winId">The window id.</param>
    /// <param name="state"><see langword="false"/> to show the window instead.</param>
    [Obsolete("Use IWindowHandle.HideAsync() and IWindowHandle.ShowAsync().")]
    [EditorBrowsable(EditorBrowsableState.Never)]
    void Hide(Guid winId, bool? state = null);

    /// <summary>Maximizes a window.</summary>
    /// <param name="winId">The window id.</param>
    /// <param name="state"><see langword="false"/> to restore the window instead.</param>
    [Obsolete("Use IWindowHandle.MaximizeAsync() and IWindowHandle.RestoreAsync().")]
    [EditorBrowsable(EditorBrowsableState.Never)]
    void Maximize(Guid winId, bool? state = null);

    /// <summary>Minimizes a window.</summary>
    /// <param name="winId">The window id.</param>
    /// <param name="state"><see langword="false"/> to restore the window instead.</param>
    [Obsolete("Use IWindowHandle.MinimizeAsync() and IWindowHandle.RestoreAsync().")]
    [EditorBrowsable(EditorBrowsableState.Never)]
    void Minimize(Guid winId, bool? state = null);

    /// <summary>Moves a window.</summary>
    /// <param name="winId">The window id.</param>
    /// <param name="x">Supports <c>"right"</c>, <c>"center"</c> and the units <c>px</c> and <c>%</c>.</param>
    /// <param name="y">Supports <c>"bottom"</c>, <c>"center"</c> and the units <c>px</c> and <c>%</c>.</param>
    [Obsolete("Use IWindowHandle.MoveAsync(string, string, CancellationToken).")]
    [EditorBrowsable(EditorBrowsableState.Never)]
    void Move(Guid winId, string x, string y);

    /// <summary>Removes a class name from a window.</summary>
    /// <param name="winId">The window id.</param>
    /// <param name="cssClass">The class name.</param>
    [Obsolete("Use IWindowHandle.RemoveClassAsync(string, CancellationToken).")]
    [EditorBrowsable(EditorBrowsableState.Never)]
    void RemoveClass(Guid winId, string cssClass);

    /// <summary>Resizes a window.</summary>
    /// <param name="winId">The window id.</param>
    /// <param name="width">Supports the units <c>px</c> and <c>%</c>.</param>
    /// <param name="height">Supports the units <c>px</c> and <c>%</c>.</param>
    [Obsolete("Use IWindowHandle.ResizeAsync(double, double, CancellationToken).")]
    [EditorBrowsable(EditorBrowsableState.Never)]
    void Resize(Guid winId, string width, string height);

    /// <summary>Restores a window from minimized, maximized or fullscreen.</summary>
    /// <param name="winId">The window id.</param>
    [Obsolete("Use IWindowHandle.RestoreAsync(CancellationToken).")]
    [EditorBrowsable(EditorBrowsableState.Never)]
    void Restore(Guid winId);

    /// <summary>Sets the background of a window.</summary>
    /// <param name="winId">The window id.</param>
    /// <param name="backgroundColor">Anything the CSS <c>background</c> shorthand accepts.</param>
    [Obsolete("Use IWindowHandle.SetBackgroundAsync(string, CancellationToken).")]
    [EditorBrowsable(EditorBrowsableState.Never)]
    void SetBackground(Guid winId, string backgroundColor);

    /// <summary>Sets the title of a window.</summary>
    /// <param name="winId">The window id.</param>
    /// <param name="title">The new title.</param>
    [Obsolete("Use IWindowHandle.SetTitleAsync(string, CancellationToken).")]
    [EditorBrowsable(EditorBrowsableState.Never)]
    void SetTitle(Guid winId, string title);

    /// <summary>Shows a hidden window.</summary>
    /// <param name="winId">The window id.</param>
    /// <param name="state"><see langword="false"/> to hide the window instead.</param>
    [Obsolete("Use IWindowHandle.ShowAsync() and IWindowHandle.HideAsync().")]
    [EditorBrowsable(EditorBrowsableState.Never)]
    void Show(Guid winId, bool? state = null);

    /// <summary>Toggles a class name on a window.</summary>
    /// <param name="winId">The window id.</param>
    /// <param name="cssClass">The class name.</param>
    [Obsolete("Use IWindowHandle.ToggleClassAsync(string, CancellationToken).")]
    [EditorBrowsable(EditorBrowsableState.Never)]
    void ToggleClass(Guid winId, string cssClass);

    /// <summary>Focuses a window.</summary>
    /// <param name="winId">The window id.</param>
    /// <param name="state"><see langword="false"/> to blur the window instead.</param>
    [Obsolete("Use IWindowHandle.FocusAsync() and IWindowHandle.BlurAsync().")]
    [EditorBrowsable(EditorBrowsableState.Never)]
    void Focus(Guid winId, bool? state = null);

    /// <summary>Removes the focus from a window.</summary>
    /// <param name="winId">The window id.</param>
    /// <param name="state"><see langword="false"/> to focus the window instead.</param>
    [Obsolete("Use IWindowHandle.BlurAsync() and IWindowHandle.FocusAsync().")]
    [EditorBrowsable(EditorBrowsableState.Never)]
    void Blur(Guid winId, bool? state = null);

    /// <summary>Mounts an element into a window body.</summary>
    /// <param name="winId">The window id.</param>
    /// <param name="windowContent">The element to mount.</param>
    [Obsolete("Use IWindowHandle.MountAsync(ElementReference, CancellationToken).")]
    [EditorBrowsable(EditorBrowsableState.Never)]
    void Mount(Guid winId, ElementReference windowContent);

    /// <summary>Adds a class name to a window.</summary>
    /// <param name="id">The window id.</param>
    /// <param name="cssClass">The class name.</param>
    [Obsolete("Use IWindowHandle.AddClassAsync(string, CancellationToken).")]
    [EditorBrowsable(EditorBrowsableState.Never)]
    void AddClass(Guid id, string cssClass);
}
