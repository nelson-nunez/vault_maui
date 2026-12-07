using System.Globalization;
using Microsoft.Extensions.Logging;
using Vault.Core.Services;
using Vault.Core.ViewModels;
using Vault.Services;
using Vault.Views;

namespace Vault;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        // Antes de aplicar ningún idioma: después, CurrentUICulture ya no refleja el del sistema.
        var systemCulture = CultureInfo.CurrentUICulture;

        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        builder.Services.AddSingleton<INavigationService, ShellNavigationService>();
        builder.Services.AddSingleton<IPreferencesStore, MauiPreferencesStore>();
        builder.Services.AddSingleton<ISettingsService>(services =>
            new SettingsService(services.GetRequiredService<IPreferencesStore>(), systemCulture));
        builder.Services.AddSingleton<Localizer>();
        builder.Services.AddSingleton<AppearanceService>();

        builder.Services.AddTransient<AppShell>();
        builder.Services.AddTransient<PlaceholderViewModel>();
        builder.Services.AddTransient<PlaceholderPage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
