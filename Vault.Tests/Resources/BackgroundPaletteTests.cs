using System.Xml.Linq;
using Vault.Core.Models;

namespace Vault.Tests.Resources;

public class BackgroundPaletteTests
{
    private static readonly XNamespace XamlNamespace = "http://schemas.microsoft.com/winfx/2009/xaml";

    // Tabla de la spec 002: clave, claro, oscuro.
    public static TheoryData<BackgroundColorOption, string, string> SpecTable => new()
    {
        { BackgroundColorOption.Default, "#FFFFFF", "#121212" },
        { BackgroundColorOption.Gray, "#ECEFF1", "#263238" },
        { BackgroundColorOption.Blue, "#E3F2FD", "#0D1B2A" },
        { BackgroundColorOption.Green, "#E8F5E9", "#10231A" },
        { BackgroundColorOption.Yellow, "#FFFDE7", "#26220D" },
        { BackgroundColorOption.Orange, "#FFF3E0", "#2A1A0B" },
        { BackgroundColorOption.Pink, "#FCE4EC", "#2A0F1A" },
        { BackgroundColorOption.Purple, "#F3E5F5", "#1E1028" },
    };

    private static Dictionary<string, string> ReadColors()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "Styles", "Colors.xaml");
        var document = XDocument.Load(path);

        return document.Root!
            .Elements()
            .Where(element => element.Name.LocalName == "Color")
            .ToDictionary(
                element => (string)element.Attribute(XamlNamespace + "Key")!,
                element => element.Value.Trim());
    }

    // CA-10
    [Fact]
    public void Palette_Options_AreTheEightColorsOfTheSpec()
    {
        BackgroundColorOption[] expected =
        [
            BackgroundColorOption.Default,
            BackgroundColorOption.Gray,
            BackgroundColorOption.Blue,
            BackgroundColorOption.Green,
            BackgroundColorOption.Yellow,
            BackgroundColorOption.Orange,
            BackgroundColorOption.Pink,
            BackgroundColorOption.Purple,
        ];

        Assert.Equal(expected, Enum.GetValues<BackgroundColorOption>());
    }

    // CA-10
    [Theory]
    [MemberData(nameof(SpecTable))]
    public void Palette_EachColor_HasLightAndDarkVariantsWithSpecValues(
        BackgroundColorOption color,
        string light,
        string dark)
    {
        var colors = ReadColors();

        Assert.Equal(light, colors[$"Background{color}Light"], ignoreCase: true);
        Assert.Equal(dark, colors[$"Background{color}Dark"], ignoreCase: true);
    }
}
