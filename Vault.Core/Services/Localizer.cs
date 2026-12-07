using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using Vault.Core.Models;
using Vault.Core.Resources.Strings;

namespace Vault.Core.Services;

// Textos de usuario para enlazar desde XAML: {Binding [Clave], Source={StaticResource Localizer}}.
public class Localizer : ObservableObject
{
    private CultureInfo _culture = CultureInfo.CurrentUICulture;

    public string this[string key] => AppResources.ResourceManager.GetString(key, _culture) ?? key;

    public string Format(string key, params object[] arguments)
    {
        return string.Format(_culture, this[key], arguments);
    }

    public void SetLanguage(AppLanguage language)
    {
        var culture = language == AppLanguage.Spanish
            ? new CultureInfo("es")
            : new CultureInfo("en");

        _culture = culture;
        CultureInfo.CurrentUICulture = culture;
        CultureInfo.DefaultThreadCurrentUICulture = culture;

        // Nombre vacío: refresca todos los enlaces, incluidos los del indexador.
        OnPropertyChanged(string.Empty);
    }
}
