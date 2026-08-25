using Blazor.Winbox.Wasm.Windows;
using BlazorWinbox;
using Microsoft.AspNetCore.Components;

namespace Blazor.Winbox.Wasm.Pages
{
    public partial class MultiWindowsUsage : ComponentBase
    {
        [Inject] public IWindowManager WindowManager { get; set; }

        private int _InitialCount = 0;
        private string _LastResult;

        private async Task OpenWindowWithResultAsync()
        {
            //You can create parameters like this
            //WindowParameters xWindowParameters = new()
            //{
            //    { nameof(ReturnValueWindow.CurrentCount), _InitialCount }
            //};
            //Or like this
            WindowParameters xWindowParameters = new();
            xWindowParameters.Add(nameof(ReturnValueWindow.CurrentCount), _InitialCount);

            WindowOptions xWindowOptions = new() { Height = "400px", Width = "350px", Icon = "./HITIcon.png" };

            WindowResult xResult = await WindowManager.OpenAndWaitAsync<ReturnValueWindow>(
                "ReVal Window", xWindowParameters, xWindowOptions);

            _LastResult = xResult.Cancelled
                ? "cancelled"
                : xResult.GetData<int>().ToString();

            Console.WriteLine($"currentCounter: {_LastResult}");
            StateHasChanged();
        }

        private async Task OpenOptionsWindowAsync()
        {
            // OpenAsync returns only once the window exists, so it can be driven immediately.
            IWindowHandle xWindow = await WindowManager.OpenAsync<OptionsWindow>(
                "Options window",
                windowOptions: new WindowOptions { Width = "560", Height = "360" });

            await xWindow.FocusAsync();
        }
    }
}
