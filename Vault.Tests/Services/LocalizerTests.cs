using System.ComponentModel;
using Vault.Core.Models;
using Vault.Core.Services;

namespace Vault.Tests.Services;

public class LocalizerTests
{
    [Theory]
    [InlineData(AppLanguage.Spanish, "Azul")]
    [InlineData(AppLanguage.English, "Blue")]
    public void Indexer_AfterSetLanguage_ReturnsTextInThatLanguage(AppLanguage language, string expected)
    {
        var localizer = new Localizer();

        localizer.SetLanguage(language);

        Assert.Equal(expected, localizer["BackgroundColor_Blue"]);
    }

    [Fact]
    public void Indexer_UnknownKey_ReturnsKey()
    {
        var localizer = new Localizer();

        Assert.Equal("Missing_Key", localizer["Missing_Key"]);
    }

    // RN-09: los enlaces se refrescan al cambiar el idioma
    [Fact]
    public void SetLanguage_WithSubscriber_RaisesPropertyChangedForAllBindings()
    {
        var localizer = new Localizer();
        var received = new List<string?>();
        localizer.PropertyChanged += (_, args) => received.Add(args.PropertyName);

        localizer.SetLanguage(AppLanguage.English);

        Assert.Equal([string.Empty], received);
    }
}
