using Vault.Core.Services;

namespace Vault.Tests.Services;

// Sistema de archivos real sobre una carpeta temporal: garantías de no sobrescribir y atributo oculto.
public sealed class PhysicalVaultFileSystemTests : IDisposable
{
    private readonly string _directory = Path.Combine(Path.GetTempPath(), "vault-fs-tests-" + Guid.NewGuid().ToString("N"));
    private readonly PhysicalVaultFileSystem _fileSystem = new();

    public PhysicalVaultFileSystemTests()
    {
        Directory.CreateDirectory(_directory);
    }

    public void Dispose()
    {
        foreach (var path in Directory.EnumerateFileSystemEntries(_directory, "*", SearchOption.AllDirectories))
        {
            File.SetAttributes(path, FileAttributes.Normal);
        }

        File.SetAttributes(_directory, FileAttributes.Directory);
        Directory.Delete(_directory, recursive: true);
    }

    [Fact]
    public void CreateNew_ExistingFile_ThrowsAndKeepsContent()
    {
        var path = Path.Combine(_directory, "a.dat");
        File.WriteAllBytes(path, [1, 2]);

        Assert.ThrowsAny<IOException>(() => _fileSystem.CreateNew(path));

        Assert.Equal([1, 2], File.ReadAllBytes(path));
    }

    [Fact]
    public void Move_ExistingDestination_ThrowsAndKeepsBothFiles()
    {
        var source = Path.Combine(_directory, "a.tmp");
        var destination = Path.Combine(_directory, "a.dat");
        File.WriteAllBytes(source, [1]);
        File.WriteAllBytes(destination, [2]);

        Assert.ThrowsAny<IOException>(() => _fileSystem.Move(source, destination));

        Assert.Equal([1], File.ReadAllBytes(source));
        Assert.Equal([2], File.ReadAllBytes(destination));
    }

    [Fact]
    public void EnumerateFiles_Directory_ReturnsDirectChildrenOnly()
    {
        File.WriteAllBytes(Path.Combine(_directory, "a.dat"), [1]);
        Directory.CreateDirectory(Path.Combine(_directory, "sub"));
        File.WriteAllBytes(Path.Combine(_directory, "sub", "b.dat"), [2]);

        var files = _fileSystem.EnumerateFiles(_directory).Select(Path.GetFileName);

        Assert.Equal(["a.dat"], files);
    }

    // RN-03
    [Fact]
    public void SetHidden_OnWindows_MarksDirectoryHidden()
    {
        Assert.SkipUnless(OperatingSystem.IsWindows(), "El atributo oculto solo existe en Windows.");
        var vaultDirectory = Path.Combine(_directory, ".vault");
        Directory.CreateDirectory(vaultDirectory);

        _fileSystem.SetHidden(vaultDirectory);

        Assert.True(_fileSystem.SupportsHiddenAttribute);
        Assert.True(File.GetAttributes(vaultDirectory).HasFlag(FileAttributes.Hidden));
    }
}
