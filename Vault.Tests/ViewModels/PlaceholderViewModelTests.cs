using System.Globalization;
using Vault.Core.Models;
using Vault.Core.Services;
using Vault.Core.ViewModels;
using Vault.Tests.Fakes;

namespace Vault.Tests.ViewModels;

public class PlaceholderViewModelTests
{
    private readonly SettingsService _settings = new(new InMemoryPreferencesStore(), new CultureInfo("es-AR"));
    private readonly Localizer _localizer = new();

    public PlaceholderViewModelTests()
    {
        _localizer.SetLanguage(AppLanguage.Spanish);
    }

    private PlaceholderViewModel CreateViewModel() => new(_settings, _localizer);

    [Fact]
    public void CycleLanguageCommand_FromEffectiveSpanish_ChoosesEnglishThenSpanish()
    {
        var viewModel = CreateViewModel();

        viewModel.CycleLanguageCommand.Execute(null);
        Assert.Equal(AppLanguage.English, _settings.Current.ChosenLanguage);

        viewModel.CycleLanguageCommand.Execute(null);
        Assert.Equal(AppLanguage.Spanish, _settings.Current.ChosenLanguage);
    }

    [Fact]
    public void CycleThemeCommand_FromSystem_GoesLightDarkSystem()
    {
        var viewModel = CreateViewModel();
        var seen = new List<ThemePreference>();

        for (var step = 0; step < 3; step++)
        {
            viewModel.CycleThemeCommand.Execute(null);
            seen.Add(_settings.Current.Theme);
        }

        Assert.Equal([ThemePreference.Light, ThemePreference.Dark, ThemePreference.System], seen);
    }

    [Fact]
    public void CycleColorCommand_FromPurple_WrapsToDefault()
    {
        _settings.SetBackgroundColor(BackgroundColorOption.Purple);
        var viewModel = CreateViewModel();

        viewModel.CycleColorCommand.Execute(null);

        Assert.Equal(BackgroundColorOption.Default, _settings.Current.BackgroundColor);
    }

    // CA-07, RN-09: la pantalla provisional muestra el color vigente
    [Fact]
    public void CurrentColorText_WhenColorChanges_ShowsNewColorName()
    {
        var viewModel = CreateViewModel();
        var changed = new List<string?>();
        viewModel.PropertyChanged += (_, args) => changed.Add(args.PropertyName);

        _settings.SetBackgroundColor(BackgroundColorOption.Blue);

        Assert.Equal("Color de fondo: Azul", viewModel.CurrentColorText);
        Assert.Contains(nameof(PlaceholderViewModel.CurrentColorText), changed);
    }

    // RN-09: el texto cambia de idioma sin reiniciar
    [Fact]
    public void CurrentColorText_WhenLanguageChanges_ShowsTextInNewLanguage()
    {
        var viewModel = CreateViewModel();

        _localizer.SetLanguage(AppLanguage.English);

        Assert.Equal("Background color: Default", viewModel.CurrentColorText);
    }
}
