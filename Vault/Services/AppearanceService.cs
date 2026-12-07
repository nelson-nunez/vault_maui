using Vault.Core.Models;
using Vault.Core.Services;

namespace Vault.Services;

// Aplica idioma, tema y color de fondo sin reiniciar (spec 002, RN-06 y RN-09).
public class AppearanceService(ISettingsService settings, Localizer localizer)
{
    public const string PageBackgroundColorKey = "PageBackgroundColor";

    private Application? _application;

    public void Start(Application application)
    {
        _application = application;

        Apply(settings.Current);

        settings.SettingsChanged += (_, current) => Apply(current);
        application.RequestedThemeChanged += (_, _) => ApplyBackgroundColor(settings.Current.BackgroundColor);
    }

    private void Apply(AppSettings current)
    {
        localizer.SetLanguage(current.EffectiveLanguage);
        ApplyTheme(current.Theme);
        ApplyBackgroundColor(current.BackgroundColor);
    }

    private void ApplyTheme(ThemePreference theme)
    {
        _application!.UserAppTheme = theme switch
        {
            ThemePreference.Light => AppTheme.Light,
            ThemePreference.Dark => AppTheme.Dark,
            _ => AppTheme.Unspecified,
        };
    }

    // RequestedTheme ya tiene en cuenta UserAppTheme: es el tema efectivo.
    private void ApplyBackgroundColor(BackgroundColorOption color)
    {
        var variant = _application!.RequestedTheme == AppTheme.Dark ? "Dark" : "Light";
        var colorKey = $"Background{color}{variant}";

        if (_application.Resources.TryGetValue(colorKey, out var value))
        {
            _application.Resources[PageBackgroundColorKey] = value;
        }
    }
}
