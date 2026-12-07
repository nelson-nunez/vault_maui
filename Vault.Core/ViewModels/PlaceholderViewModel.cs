using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Vault.Core.Models;
using Vault.Core.Services;

namespace Vault.Core.ViewModels;

// Pantalla provisional: muestra el color vigente y permite alternar idioma, tema y color
// para verificar la spec 002 (CA-11) hasta que exista la pantalla Usuario (017).
public partial class PlaceholderViewModel : ObservableObject
{
    private readonly ISettingsService _settings;
    private readonly Localizer _localizer;

    public PlaceholderViewModel(ISettingsService settings, Localizer localizer)
    {
        _settings = settings;
        _localizer = localizer;

        _settings.SettingsChanged += (_, _) => OnPropertyChanged(nameof(CurrentColorText));
        _localizer.PropertyChanged += (_, _) => OnPropertyChanged(nameof(CurrentColorText));
    }

    public string CurrentColorText
    {
        get
        {
            var colorKey = ResourceKeys.BackgroundColorName(_settings.Current.BackgroundColor);
            return _localizer.Format(ResourceKeys.PlaceholderCurrentColor, _localizer[colorKey]);
        }
    }

    [RelayCommand]
    private void CycleLanguage()
    {
        var next = _settings.Current.EffectiveLanguage == AppLanguage.Spanish
            ? AppLanguage.English
            : AppLanguage.Spanish;
        _settings.SetLanguage(next);
    }

    [RelayCommand]
    private void CycleTheme()
    {
        _settings.SetTheme(Next(_settings.Current.Theme));
    }

    [RelayCommand]
    private void CycleColor()
    {
        _settings.SetBackgroundColor(Next(_settings.Current.BackgroundColor));
    }

    private static TEnum Next<TEnum>(TEnum current)
        where TEnum : struct, Enum
    {
        var values = Enum.GetValues<TEnum>();
        var index = Array.IndexOf(values, current);
        return values[(index + 1) % values.Length];
    }
}
