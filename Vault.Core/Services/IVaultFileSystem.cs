namespace Vault.Core.Services;

// Acceso a disco del motor de almacenamiento, sustituible en tests (architecture.md).
public interface IVaultFileSystem
{
    bool SupportsHiddenAttribute { get; }

    bool DirectoryExists(string path);

    void CreateDirectory(string path);

    void SetHidden(string path);

    bool FileExists(string path);

    Stream OpenRead(string path);

    // Falla si el archivo ya existe: nunca sobrescribe.
    Stream CreateNew(string path);

    // Falla si el destino ya existe: nunca sobrescribe.
    void Move(string sourcePath, string destinationPath);

    void Delete(string path);

    long GetLength(string path);

    // Solo los archivos directamente dentro de la carpeta.
    IEnumerable<string> EnumerateFiles(string directory);
}
