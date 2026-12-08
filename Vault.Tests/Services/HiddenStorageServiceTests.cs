using Vault.Core.Models;
using Vault.Core.Services;
using Vault.Tests.Fakes;

namespace Vault.Tests.Services;

// Arranque del motor.
public sealed class HiddenStorageServiceTests : HiddenStorageServiceTestBase
{
    // RN-01, RN-02
    [Fact]
    public async Task InitializeAsync_EmptyDataRoot_CreatesVaultDirectoryAndNoMedia()
    {
        var fileSystem = new FakeVaultFileSystem();
        var service = CreateService(fileSystem);

        await service.InitializeAsync(Token);

        Assert.True(fileSystem.DirectoryExists(Paths.VaultDirectory));
        Assert.True(fileSystem.FileExists(Paths.NoMediaFile));
    }

    // RN-02: si ya existe, no se reescribe
    [Fact]
    public async Task InitializeAsync_ExistingNoMedia_KeepsIt()
    {
        var fileSystem = new FakeVaultFileSystem();
        fileSystem.CreateDirectory(Paths.VaultDirectory);
        fileSystem.AddFile(Paths.NoMediaFile, [7]);
        var service = CreateService(fileSystem);

        await service.InitializeAsync(Token);

        Assert.Equal([7], fileSystem.ReadAllBytes(Paths.NoMediaFile));
    }

    // CA-03
    [Fact]
    public async Task InitializeAsync_WindowsFileSystem_RequestsHiddenAttributeForVaultDirectory()
    {
        var fileSystem = new FakeVaultFileSystem(supportsHiddenAttribute: true);
        var service = CreateService(fileSystem);

        await service.InitializeAsync(Token);

        Assert.Equal([Paths.VaultDirectory], fileSystem.HiddenPaths);
    }

    // CA-03: sin atributo oculto en la plataforma, no se pide
    [Fact]
    public async Task InitializeAsync_AndroidFileSystem_DoesNotRequestHiddenAttribute()
    {
        var fileSystem = new FakeVaultFileSystem(supportsHiddenAttribute: false);
        var service = CreateService(fileSystem);

        await service.InitializeAsync(Token);

        Assert.Empty(fileSystem.HiddenPaths);
    }

    // CA-12
    [Fact]
    public async Task InitializeAsync_TemporaryOrphanAndIndexedFiles_DeletesOnlyTemporaryAndReportsOneOrphan()
    {
        const string indexedId = "aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa";
        const string orphanId = "bbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbb";
        const string temporaryId = "cccccccccccccccccccccccccccccccc";
        var fileSystem = new FakeVaultFileSystem();
        fileSystem.CreateDirectory(Paths.VaultDirectory);
        fileSystem.AddFile(Paths.DataFile(indexedId), [1]);
        fileSystem.AddFile(Paths.DataFile(orphanId), [2]);
        fileSystem.AddFile(Paths.TemporaryFile(temporaryId), [3]);
        using (var index = VaultIndex.Open(IndexPath))
        {
            index.Insert(CreateRecord(indexedId));
        }

        var service = CreateService(fileSystem);

        var report = await service.InitializeAsync(Token);

        Assert.Equal(new StartupReport(DeletedTemporaryFiles: 1, OrphanFiles: 1), report);
        Assert.False(fileSystem.FileExists(Paths.TemporaryFile(temporaryId)));
        Assert.Equal([1], fileSystem.ReadAllBytes(Paths.DataFile(indexedId)));
        Assert.Equal([2], fileSystem.ReadAllBytes(Paths.DataFile(orphanId)));
    }

    // RN-19: un índice ilegible detiene el arranque sin tocar los archivos del vault
    [Fact]
    public async Task InitializeAsync_UnreadableIndex_ThrowsAndKeepsTemporaryFiles()
    {
        File.WriteAllBytes(IndexPath, [1, 2, 3, 4]);
        var fileSystem = new FakeVaultFileSystem();
        fileSystem.CreateDirectory(Paths.VaultDirectory);
        fileSystem.AddFile(Paths.TemporaryFile("cccccccccccccccccccccccccccccccc"), [3]);
        var service = CreateService(fileSystem);

        var exception = await Assert.ThrowsAsync<VaultIndexException>(() => service.InitializeAsync(Token));

        Assert.Equal(VaultIndexError.Unreadable, exception.Error);
        Assert.True(fileSystem.FileExists(Paths.TemporaryFile("cccccccccccccccccccccccccccccccc")));
    }
}
