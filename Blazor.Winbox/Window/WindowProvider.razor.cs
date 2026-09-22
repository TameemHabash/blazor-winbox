using Microsoft.AspNetCore.Components;
using System.Collections.ObjectModel;

namespace BlazorWinbox;

/// <summary>
/// Renders the content of every open window. Place it once in the application layout - windows
/// that host a Blazor component cannot be opened without it.
/// </summary>
/// <example>
/// <code>
/// @* MainLayout.razor *@
/// &lt;WindowProvider GlobalWindowsOptions="@(new GlobalWindowOptions { Class = "modern", Border = "4" })" /&gt;
/// </code>
/// </example>
public partial class WindowProvider : ComponentBase, IDisposable
{
    private readonly Collection<IWindowReference> _windows = new();
    private readonly NotAllowToUse _notAllowToUse = new();

    /// <summary>The window manager whose windows this provider renders.</summary>
    [Inject]
    public IWindowManager WindowManager { get; set; }

    /// <summary>
    /// Defaults applied to every window. Per-window options win over these, except for
    /// <see cref="GlobalWindowOptions.Class"/>, where both class lists are combined.
    /// </summary>
    [Parameter]
    public GlobalWindowOptions GlobalWindowsOptions { get; set; } = new();

    /// <summary>Subscribes to the manager so that new windows get rendered.</summary>
    protected override void OnInitialized()
    {
        WindowManager.OnWindowInstanceAdded += AddInstance;
        WindowManager.OnWindowCloseRequested += RemoveInstance;
    }

    /// <summary>Publishes the global defaults to the manager.</summary>
    protected override void OnParametersSet()
    {
        WindowManager.GlobalOptions = GlobalWindowsOptions;
    }

    /// <summary>
    /// Loads the WinBox assets once the layout is up, so that the first window opens without
    /// waiting for a script download.
    /// </summary>
    /// <param name="firstRender">Whether this is the component's first render.</param>
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (!firstRender)
        {
            return;
        }

        try
        {
            await WindowManager.PreloadAsync();
        }
        catch (Exception xException) when (WinBoxInterop.IsTeardown(xException))
        {
            // Navigated away or the circuit ended before the assets finished loading.
        }
    }

    private void AddInstance(IWindowReference window)
    {
        _windows.Add(window);
        _ = InvokeAsync(StateHasChanged);
    }

    private void RemoveInstance(IWindowReference window, WindowResult result)
    {
        if (_windows.Remove(window))
        {
            _ = InvokeAsync(StateHasChanged);
        }
    }

    /// <summary>Stops rendering windows and releases the manager subscriptions.</summary>
    public void Dispose()
    {
        if (WindowManager is not null)
        {
            WindowManager.OnWindowInstanceAdded -= AddInstance;
            WindowManager.OnWindowCloseRequested -= RemoveInstance;
        }

        _windows.Clear();
    }

    /// <summary>
    /// Cascaded as a fixed value next to every window so that the <c>@key</c> directive can keep
    /// unchanged windows from re-rendering when the window list changes.
    /// </summary>
    private sealed class NotAllowToUse
    {
    }
}
