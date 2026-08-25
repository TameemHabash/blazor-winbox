using Microsoft.Extensions.DependencyInjection;
using Microsoft.JSInterop;

namespace BlazorWinbox;

/// <summary>
/// Registration helpers for Blazor.Winbox.
/// </summary>
public static class WebAssemblyHostBuilderExtensions
{
    /// <summary>
    /// Registers <see cref="IWindowManager"/> as a scoped service.
    /// </summary>
    /// <param name="services">The service collection to add to.</param>
    /// <returns>The same service collection, so calls can be chained.</returns>
    /// <remarks>
    /// Works for Blazor WebAssembly and for Blazor Server or the interactive render modes: the
    /// wrapper only uses asynchronous JavaScript interop. Add <c>&lt;WindowProvider /&gt;</c> to
    /// the application layout as well when windows should host Blazor components.
    /// </remarks>
    /// <example>
    /// <code>
    /// builder.Services.AddBlazorWinbox();
    /// </code>
    /// </example>
    public static IServiceCollection AddBlazorWinbox(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        return services.AddScoped<IWindowManager, WinBoxWindowManager>();
    }

    /// <summary>
    /// Registers <see cref="IWindowManager"/> as a scoped service and configures the defaults
    /// applied to every window.
    /// </summary>
    /// <param name="services">The service collection to add to.</param>
    /// <param name="configure">Configures the global window options.</param>
    /// <returns>The same service collection, so calls can be chained.</returns>
    /// <remarks>
    /// A <see cref="WindowProvider"/> that carries its own
    /// <see cref="WindowProvider.GlobalWindowsOptions"/> replaces what is configured here.
    /// </remarks>
    /// <example>
    /// <code>
    /// builder.Services.AddBlazorWinbox(options =&gt;
    /// {
    ///     options.Class = "modern";
    ///     options.Border = "4";
    /// });
    /// </code>
    /// </example>
    public static IServiceCollection AddBlazorWinbox(this IServiceCollection services, Action<GlobalWindowOptions> configure)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configure);

        return services.AddScoped<IWindowManager>(serviceProvider =>
        {
            WinBoxWindowManager xManager = new(serviceProvider.GetRequiredService<IJSRuntime>());
            GlobalWindowOptions xOptions = new();
            configure(xOptions);
            xManager.GlobalOptions = xOptions;

            return xManager;
        });
    }
}
