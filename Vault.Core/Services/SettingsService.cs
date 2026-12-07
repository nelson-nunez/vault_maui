using System.Globalization;
using Vault.Core.Models;

namespace Vault.Core.Services;

public class SettingsService : ISettingsService
{
    public const string LanguageKey = "settings.language";
    public const string ThemeKey = "settings.theme";
    public const string BackgroundColorKey = "settings.background";

    private const string SpanishCode = "es";
    private const string EnglishCode = "en";

    private readonly IPreferencesStore _store;
    private readonly AppLanguage _systemLanguage;

    public SettingsService(IPreferencesStore store, CultureInfo systemCulture)
    {
        _store = store;
        _systemLanguage = ResolveSystemLanguage(systemCulture);

        var chosenLanguage = ParseLanguage(store.Get(LanguageKey));
        var theme = ParseEnum(store.Get(ThemeKey), ThemePreference.System);
        var backgroundColor = ParseEnum(store.Get(BackgroundColorKey), BackgroundColorOption.Default);
        Current = CreateSettings(chosenLanguage, theme, backgroundColor);
    }

    public AppSettings Current { get; private set; }

    public event EventHandler<AppSettings>? SettingsChanged;

    public void SetLanguage(AppLanguage language)
    {
        _store.Set(LanguageKey, ToCode(language));
        Update(CreateSettings(language, Current.Theme, Current.BackgroundColor));
    }

    public void SetTheme(ThemePreference theme)
    {
        _store.Set(ThemeKey, theme.ToString());
        Update(Current with { Theme = theme });
    }

    public void SetBackgroundColor(BackgroundColorOption backgroundColor)
    {
        _store.Set(BackgroundColorKey, backgroundColor.ToString());
        Update(Current with { BackgroundColor = backgroundColor });
    }

    private void Update(AppSettings settings)
    {
        Current = settings;
        SettingsChanged?.Invoke(this, settings);
    }

    private AppSettings CreateSettings(
        AppLanguage? chosenLanguage,
        ThemePreference theme,
        BackgroundColorOption backgroundColor)
    {
        var effectiveLanguage = chosenLanguage ?? _systemLanguage;
        return new AppSettings(chosenLanguage, effectiveLanguage, theme, backgroundColor);
    }

    private static AppLanguage ResolveSystemLanguage(CultureInfo systemCulture)
    {
        if (systemCulture.TwoLetterISOLanguageName == SpanishCode)
        {
            return AppLanguage.Spanish;
        }

        return AppLanguage.English;
    }

    private static AppLanguage? ParseLanguage(string? value)
    {
        return value switch
        {
            SpanishCode => AppLanguage.Spanish,
            EnglishCode => AppLanguage.English,
            _ => null,
        };
    }

    private static string ToCode(AppLanguage language)
    {
        return language switch
        {
            AppLanguage.Spanish => SpanishCode,
            AppLanguage.English => EnglishCode,
            _ => throw new ArgumentOutOfRangeException(nameof(language)),
        };
    }

    // Solo nombres exactos del enum: números, mayúsculas distintas o texto desconocido dan el valor por defecto (RN-08).
    private static TEnum ParseEnum<TEnum>(string? value, TEnum defaultValue)
        where TEnum : struct, Enum
    {
        foreach (var candidate in Enum.GetValues<TEnum>())
        {
            if (candidate.ToString() == value)
            {
                return candidate;
            }
        }

        return defaultValue;
    }
}
