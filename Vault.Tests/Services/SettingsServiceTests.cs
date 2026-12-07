using System.Globalization;
using Vault.Core.Models;
using Vault.Core.Services;
using Vault.Tests.Fakes;

namespace Vault.Tests.Services;

public class SettingsServiceTests
{
    private static SettingsService CreateService(IPreferencesStore store, string systemCulture)
    {
        return new SettingsService(store, new CultureInfo(systemCulture));
    }

    // CA-01
    [Theory]
    [InlineData("es-AR", AppLanguage.Spanish)]
    [InlineData("es-ES", AppLanguage.Spanish)]
    [InlineData("en-GB", AppLanguage.English)]
    [InlineData("en-US", AppLanguage.English)]
    public void EffectiveLanguage_NoChosenLanguageAndSupportedSystem_IsSystemLanguage(
        string systemCulture,
        AppLanguage expected)
    {
        var service = CreateService(new InMemoryPreferencesStore(), systemCulture);

        Assert.Null(service.Current.ChosenLanguage);
        Assert.Equal(expected, service.Current.EffectiveLanguage);
    }

    // CA-02
    [Theory]
    [InlineData("fr-FR")]
    [InlineData("pt-BR")]
    public void EffectiveLanguage_NoChosenLanguageAndOtherSystem_IsEnglish(string systemCulture)
    {
        var service = CreateService(new InMemoryPreferencesStore(), systemCulture);

        Assert.Equal(AppLanguage.English, service.Current.EffectiveLanguage);
    }

    // CA-03
    [Fact]
    public void EffectiveLanguage_ChosenEnglishOnSpanishSystem_IsEnglish()
    {
        var service = CreateService(new InMemoryPreferencesStore(), "es-ES");

        service.SetLanguage(AppLanguage.English);

        Assert.Equal(AppLanguage.English, service.Current.ChosenLanguage);
        Assert.Equal(AppLanguage.English, service.Current.EffectiveLanguage);
    }

    // CA-04
    [Fact]
    public void Current_EmptyStore_ReturnsDefaults()
    {
        var service = CreateService(new InMemoryPreferencesStore(), "es-ES");

        Assert.Equal(ThemePreference.System, service.Current.Theme);
        Assert.Equal(BackgroundColorOption.Default, service.Current.BackgroundColor);
    }

    // CA-05
    [Fact]
    public void Current_NewServiceOnSameStore_ReturnsSavedValues()
    {
        var store = new InMemoryPreferencesStore();
        var first = CreateService(store, "es-ES");
        first.SetLanguage(AppLanguage.English);
        first.SetTheme(ThemePreference.Dark);
        first.SetBackgroundColor(BackgroundColorOption.Purple);

        var second = CreateService(store, "es-ES");

        Assert.Equal(AppLanguage.English, second.Current.ChosenLanguage);
        Assert.Equal(ThemePreference.Dark, second.Current.Theme);
        Assert.Equal(BackgroundColorOption.Purple, second.Current.BackgroundColor);
    }

    // CA-06
    [Theory]
    [InlineData("xx")]
    [InlineData("")]
    [InlineData("5")]
    [InlineData("dark")]
    public void Current_UnknownSavedValues_ReturnsDefaults(string savedValue)
    {
        var store = new InMemoryPreferencesStore();
        store.Set(SettingsService.LanguageKey, savedValue);
        store.Set(SettingsService.ThemeKey, savedValue);
        store.Set(SettingsService.BackgroundColorKey, savedValue);

        var service = CreateService(store, "es-ES");

        Assert.Null(service.Current.ChosenLanguage);
        Assert.Equal(AppLanguage.Spanish, service.Current.EffectiveLanguage);
        Assert.Equal(ThemePreference.System, service.Current.Theme);
        Assert.Equal(BackgroundColorOption.Default, service.Current.BackgroundColor);
    }

    // CA-06: leer un valor desconocido no lo sobrescribe (constitución §5)
    [Fact]
    public void Current_UnknownSavedValue_LeavesStoredValueUntouched()
    {
        var store = new InMemoryPreferencesStore();
        store.Set(SettingsService.ThemeKey, "xx");

        _ = CreateService(store, "es-ES");

        Assert.Equal("xx", store.Get(SettingsService.ThemeKey));
    }

    // CA-07
    [Fact]
    public void SetLanguage_WithSubscriber_NotifiesNewValue()
    {
        var service = CreateService(new InMemoryPreferencesStore(), "es-ES");
        var received = new List<AppSettings>();
        service.SettingsChanged += (_, settings) => received.Add(settings);

        service.SetLanguage(AppLanguage.English);

        var settings = Assert.Single(received);
        Assert.Equal(AppLanguage.English, settings.ChosenLanguage);
        Assert.Equal(AppLanguage.English, settings.EffectiveLanguage);
    }

    // CA-07
    [Fact]
    public void SetTheme_WithSubscriber_NotifiesNewValue()
    {
        var service = CreateService(new InMemoryPreferencesStore(), "es-ES");
        var received = new List<AppSettings>();
        service.SettingsChanged += (_, settings) => received.Add(settings);

        service.SetTheme(ThemePreference.Light);

        var settings = Assert.Single(received);
        Assert.Equal(ThemePreference.Light, settings.Theme);
    }

    // CA-07
    [Fact]
    public void SetBackgroundColor_WithSubscriber_NotifiesNewValue()
    {
        var service = CreateService(new InMemoryPreferencesStore(), "es-ES");
        var received = new List<AppSettings>();
        service.SettingsChanged += (_, settings) => received.Add(settings);

        service.SetBackgroundColor(BackgroundColorOption.Green);

        var settings = Assert.Single(received);
        Assert.Equal(BackgroundColorOption.Green, settings.BackgroundColor);
    }

    // RN-07: los valores se guardan en el almacén con un formato estable
    [Fact]
    public void Setters_SaveStableValuesInStore()
    {
        var store = new InMemoryPreferencesStore();
        var service = CreateService(store, "es-ES");

        service.SetLanguage(AppLanguage.Spanish);
        service.SetTheme(ThemePreference.Dark);
        service.SetBackgroundColor(BackgroundColorOption.Orange);

        Assert.Equal("es", store.Get(SettingsService.LanguageKey));
        Assert.Equal("Dark", store.Get(SettingsService.ThemeKey));
        Assert.Equal("Orange", store.Get(SettingsService.BackgroundColorKey));
    }
}
