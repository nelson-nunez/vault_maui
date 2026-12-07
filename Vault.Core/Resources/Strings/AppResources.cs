using System.Resources;

namespace Vault.Core.Resources.Strings;

// Acceso a AppResources.resx (español, recurso neutro) y AppResources.en.resx.
public static class AppResources
{
    public static ResourceManager ResourceManager { get; } =
        new("Vault.Core.Resources.Strings.AppResources", typeof(AppResources).Assembly);
}
