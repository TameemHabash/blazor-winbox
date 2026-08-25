using Blazor.Winbox.Wasm.Windows;
using BlazorWinbox;
using Microsoft.AspNetCore.Components;

namespace Blazor.Winbox.Wasm.Pages;

public partial class AsyncWindowApi : ComponentBase
{
    [Inject] public IWindowManager WindowManager { get; set; }

    private readonly List<string> _log = new();
    private IWindowHandle _lastWindow;
    private ElementReference _container;

    /// <summary>
    /// The pattern the async API exists for: open, then drive the window immediately.
    /// </summary>
    private async Task OpenAndDriveAsync()
    {
        IWindowHandle xWindow = await WindowManager.OpenAsync(new WindowOptions
        {
            Class = "modern",
            Html = "<p class='p-3'>Opened, renamed, resized and focused without a single delay.</p>"
        });

        await xWindow.SetTitleAsync("Test");
        await xWindow.ResizeAsync(800, 600);
        await xWindow.FocusAsync();

        Track(xWindow, "html window");
    }

    private async Task OpenComponentAndDriveAsync()
    {
        WindowParameters xParameters = new()
        {
            { nameof(ReturnValueWindow.CurrentCount), 7 }
        };

        IWindowHandle xWindow = await WindowManager.OpenAsync<ReturnValueWindow>(
            "Component window",
            xParameters,
            new WindowOptions { Width = "420", Height = "320", Icon = "./HITIcon.png" });

        // The component is already mounted, so these all take effect right away.
        await xWindow.MoveAsync("right", "bottom");
        await xWindow.AddClassAsync("no-full");
        await xWindow.AddControlAsync(new WindowControl
        {
            Class = "wb-sample-control",
            Image = "./HITIcon.png",
            OnClick = () => Log("custom toolbar control clicked")
        });

        Track(xWindow, "component window");

        _ = ReportResultAsync(xWindow);
    }

    private async Task OpenUrlWindowAsync()
    {
        IWindowHandle xWindow = await WindowManager.OpenAsync(new WindowOptions
        {
            Title = "Url window",
            Url = "https://nextapps-de.github.io/winbox/",
            Width = "70%",
            Height = "70%",
            OnLoad = () => Log("iframe finished loading")
        });

        Track(xWindow, "url window");
    }

    private async Task OpenHtmlWindowAsync()
    {
        IWindowHandle xWindow = await WindowManager.OpenAsync(new WindowOptions
        {
            Title = "Autosized",
            Html = "<div class='p-4'><h3>Autosize</h3><p>This window measured its own content.</p></div>",
            AutoSize = true,
            Class = "white"
        });

        Track(xWindow, "autosized window");
    }

    private async Task OpenModalAsync()
    {
        IWindowHandle xWindow = await WindowManager.OpenAsync(new WindowOptions
        {
            Title = "Modal",
            Modal = true,
            Width = "360",
            Height = "200",
            Html = "<p class='p-3'>The rest of the page is blocked while this is open.</p>"
        });

        Track(xWindow, "modal");
    }

    private async Task OpenGuardedAsync()
    {
        int xAttempts = 0;

        IWindowHandle xWindow = await WindowManager.OpenAsync(new WindowOptions
        {
            Title = "Closes on the second try",
            Width = "420",
            Height = "220",
            Html = "<p class='p-3'>The first close is vetoed by the guard, the second one goes through.</p>",
            OnCloseAsync = () =>
            {
                xAttempts++;
                Log($"close guard, attempt {xAttempts}");
                return Task.FromResult(xAttempts > 1);
            }
        });

        Track(xWindow, "guarded window");
    }

    /// <summary>Opens a window into a custom root element instead of document.body.</summary>
    private async Task OpenInContainerAsync()
    {
        IWindowHandle xWindow = await WindowManager.OpenAsync(new WindowOptions
        {
            Title = "In a container",
            Root = _container,
            Width = "80%",
            Height = "70%",
            Class = "no-full",
            Header = 28,
            Border = "2",
            Html = "<p class='p-3'>Appended to the bordered container, not to document.body.</p>"
        });

        Track(xWindow, "container window");
    }

    private async Task ShowStackAsync()
    {
        IReadOnlyList<IWindowHandle> xStack = await WindowManager.GetStackAsync();
        Log($"stack ({xStack.Count}): {string.Join(", ", xStack.Select(w => w.State.Title))}");

        // The last entry is the window on top, so it is guaranteed to still be open.
        IWindowHandle xTopMost = xStack.LastOrDefault();

        if (xTopMost is not null)
        {
            Log($"topmost '{xTopMost.State.Title}': " +
                $"HasClassAsync(\"winbox\") = {await xTopMost.HasClassAsync("winbox")}, " +
                $"HasClassAsync(\"no-close\") = {await xTopMost.HasClassAsync("no-close")}");
        }
    }

    private async Task RefreshStateAsync()
    {
        if (_lastWindow is null)
        {
            return;
        }

        WindowState xState = await _lastWindow.RefreshStateAsync();
        Log($"refreshed: {xState}");
    }

    private async Task CloseAllAsync()
    {
        int xClosed = await WindowManager.CloseAllAsync();
        Log($"closed {xClosed} window(s)");
    }

    private async Task ReportResultAsync(IWindowHandle window)
    {
        WindowResult xResult = await window.Result;
        Log(xResult.Cancelled
            ? "component window was cancelled"
            : $"component window returned {xResult.GetData<int>()}");
    }

    /// <summary>Subscribes to every event a window raises, so the log shows the full lifecycle.</summary>
    private void Track(IWindowHandle window, string label)
    {
        _lastWindow = window;

        window.Moved += (_, e) => Log($"{label}: moved to {e.X},{e.Y}");
        window.Resized += (_, e) => Log($"{label}: resized to {e.Width}x{e.Height}");
        window.Focused += (_, _) => Log($"{label}: focused");
        window.Blurred += (_, _) => Log($"{label}: blurred");
        window.Minimized += (_, _) => Log($"{label}: minimized");
        window.Maximized += (_, _) => Log($"{label}: maximized");
        window.EnteredFullscreen += (_, _) => Log($"{label}: fullscreen");
        window.Restored += (_, _) => Log($"{label}: restored");
        window.Hidden += (_, _) => Log($"{label}: hidden");
        window.Shown += (_, _) => Log($"{label}: shown");
        window.Closed += (_, e) => Log($"{label}: closed (cancelled: {e.Result.Cancelled})");

        Log($"{label}: opened as {window.WindowId}");
    }

    private void Log(string message)
    {
        _log.Insert(0, $"{DateTime.Now:HH:mm:ss.fff}  {message}");

        if (_log.Count > 200)
        {
            _log.RemoveAt(_log.Count - 1);
        }

        StateHasChanged();
    }
}
