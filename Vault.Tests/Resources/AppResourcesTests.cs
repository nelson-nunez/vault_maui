using System.Collections;
using System.Globalization;
using Vault.Core.Resources.Strings;
using Vault.Core.Services;

namespace Vault.Tests.Resources;

public class AppResourcesTests
{
    private static readonly string[] ForbiddenTerms = ["cifrad", "encriptad", "segur", "encrypt", "secur"];

    private static Dictionary<string, string> ReadStrings(string cultureName)
    {
        var resourceSet = AppResources.ResourceManager.GetResourceSet(
            new CultureInfo(cultureName),
            createIfNotExists: true,
            tryParents: false);
        Assert.NotNull(resourceSet);

        var strings = new Dictionary<string, string>();
        foreach (DictionaryEntry entry in resourceSet)
        {
            strings.Add((string)entry.Key, (string)entry.Value!);
        }

        return strings;
    }

    // CA-08
    [Fact]
    public void ResourceFiles_SpanishAndEnglish_HaveSameKeysAndNoEmptyValues()
    {
        var spanish = ReadStrings("es");
        var english = ReadStrings("en");

        Assert.NotEmpty(spanish);
        Assert.Equal(spanish.Keys.Order(), english.Keys.Order());
        Assert.All(spanish.Values, value => Assert.False(string.IsNullOrWhiteSpace(value)));
        Assert.All(english.Values, value => Assert.False(string.IsNullOrWhiteSpace(value)));
    }

    // CA-09
    [Theory]
    [InlineData("es")]
    [InlineData("en")]
    public void ResourceFiles_Values_ContainNoForbiddenTermsOutsideException(string cultureName)
    {
        var strings = ReadStrings(cultureName);

        var offending = strings
            .Where(entry => entry.Key != ResourceKeys.AboutProtectionNotice)
            .Where(entry => ForbiddenTerms.Any(term => entry.Value.Contains(term, StringComparison.OrdinalIgnoreCase)))
            .Select(entry => entry.Key)
            .ToList();

        Assert.Empty(offending);
    }

    // RN-05: cada color de la paleta tiene nombre en los dos idiomas
    [Fact]
    public void ResourceFiles_BackgroundColorNames_MatchSpecTable()
    {
        var spanish = ReadStrings("es");
        var english = ReadStrings("en");

        Assert.Equal("Predeterminado", spanish["BackgroundColor_Default"]);
        Assert.Equal("Violeta", spanish["BackgroundColor_Purple"]);
        Assert.Equal("Default", english["BackgroundColor_Default"]);
        Assert.Equal("Purple", english["BackgroundColor_Purple"]);
    }
}
