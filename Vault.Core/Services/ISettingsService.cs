using Vault.Core.Models;

namespace Vault.Core.Services;

public interface ISettingsService
{
    AppSettings Current { get; }

    event EventHandler<AppSettings>? SettingsChanged;

    void SetLanguage(AppLanguage language);

    void SetTheme(ThemePreference theme);

    void SetBackgroundColor(BackgroundColorOption backgroundColor);
}
