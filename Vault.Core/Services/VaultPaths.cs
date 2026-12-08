namespace Vault.Core.Services;

// Rutas del vault bajo la carpeta de datos de la app (ADR-0002).
public sealed class VaultPaths(string dataRoot)
{
    public const string DataExtension = ".dat";
    public const string TemporaryExtension = ".tmp";

    public string VaultDirectory { get; } = Path.Combine(dataRoot, ".vault");

    public string NoMediaFile => Path.Combine(VaultDirectory, ".nomedia");

    public string IndexFile => Path.Combine(VaultDirectory, "index.db");

    public string DataFile(string fileId) => Path.Combine(VaultDirectory, fileId + DataExtension);

    public string TemporaryFile(string fileId) => Path.Combine(VaultDirectory, fileId + TemporaryExtension);
}
