namespace Vault.Core.Models;

public sealed record AppSettings(
    AppLanguage? ChosenLanguage,
    AppLanguage EffectiveLanguage,
    ThemePreference Theme,
    BackgroundColorOption BackgroundColor);
