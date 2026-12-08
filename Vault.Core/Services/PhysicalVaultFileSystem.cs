namespace Vault.Core.Services;

public class PhysicalVaultFileSystem : IVaultFileSystem
{
    private const int BufferSize = 81920;

    public bool SupportsHiddenAttribute => OperatingSystem.IsWindows();

    public bool DirectoryExists(string path) => Directory.Exists(path);

    public void CreateDirectory(string path)
    {
        Directory.CreateDirectory(path);
    }

    public void SetHidden(string path)
    {
        var attributes = File.GetAttributes(path);
        File.SetAttributes(path, attributes | FileAttributes.Hidden);
    }

    public bool FileExists(string path) => File.Exists(path);

    public Stream OpenRead(string path)
    {
        return new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read, BufferSize, useAsync: true);
    }

    public Stream CreateNew(string path)
    {
        return new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None, BufferSize, useAsync: true);
    }

    public void Move(string sourcePath, string destinationPath)
    {
        File.Move(sourcePath, destinationPath, overwrite: false);
    }

    public void Delete(string path)
    {
        File.Delete(path);
    }

    public long GetLength(string path) => new FileInfo(path).Length;

    public IEnumerable<string> EnumerateFiles(string directory) => Directory.EnumerateFiles(directory);
}
