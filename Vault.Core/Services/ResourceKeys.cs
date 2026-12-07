using Vault.Core.Models;

namespace Vault.Core.Services;

public static class ResourceKeys
{
    // Única clave que puede mencionar el cifrado: el aviso de «Acerca de» dice que los archivos no están cifrados
    // (constitución §2, spec 002 RN-11). Su texto llega con la pantalla «Acerca de».
    public const string AboutProtectionNotice = "About_ProtectionNotice";

    public const string PlaceholderCurrentColor = "Placeholder_CurrentColor";

    public static string BackgroundColorName(BackgroundColorOption color) => $"BackgroundColor_{color}";
}
