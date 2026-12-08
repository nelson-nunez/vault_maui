using System.Text.RegularExpressions;
using Vault.Core.Services;
using Vault.Tests.Fakes;

namespace Vault.Tests.Services;

// Ocultar: caso correcto (spec 003).
public sealed partial class HiddenStorageServiceHideTests : HiddenStorageServiceTestBase
{
    [GeneratedRegex("^[0-9a-f]{32}$")]
    private static partial Regex FileIdPattern();

    // CA-01
    [Fact]
    public async Task HideAsync_EmptyVault_StoresSameBytesUnderRandomNameAndRegistersAllFields()
    {
        byte[] content = [10, 20, 30];
        var modified = new DateTimeOffset(2025, 5, 6, 7, 8, 9, TimeSpan.FromHours(-3));
        var fileSystem = new FakeVaultFileSystem();
        var service = await CreateInitializedServiceAsync(fileSystem);

        var fileId = await service.HideAsync(
            FakeHideSource.FromBytes("foto.jpg", content, "image/jpeg", declaredSize: 3, modified),
            Token);

        Assert.Matches(FileIdPattern(), fileId);
        Assert.True(fileSystem.FileExists(Paths.NoMediaFile));
        Assert.Equal(content, fileSystem.ReadAllBytes(Paths.DataFile(fileId)));
        Assert.DoesNotContain(fileSystem.FilePaths, path => path.Contains("foto", StringComparison.OrdinalIgnoreCase));

        var record = Assert.Single(ReadAllRecords());
        Assert.Equal(fileId, record.FileId);
        Assert.Equal("foto", record.OriginalName);
        Assert.Equal("foto", record.DisplayName);
        Assert.Equal(".jpg", record.Extension);
        Assert.Equal("image/jpeg", record.MimeType);
        Assert.Equal(3, record.SizeBytes);
        Assert.Equal(modified.UtcDateTime, record.OriginalModifiedUtc!.Value.UtcDateTime);
        Assert.Equal(Time.UtcNow, record.ImportedUtc);
        Assert.Null(record.FolderId);
        Assert.Null(record.DeletedUtc);
    }

    // CA-01: sin MIME ni fecha, valores por defecto de v1
    [Fact]
    public async Task HideAsync_UnknownMimeAndNoExtension_UsesOctetStreamAndEmptyExtension()
    {
        var service = await CreateInitializedServiceAsync(new FakeVaultFileSystem());

        await service.HideAsync(FakeHideSource.FromBytes("notas", [1]), Token);

        var record = Assert.Single(ReadAllRecords());
        Assert.Equal("notas", record.OriginalName);
        Assert.Equal(string.Empty, record.Extension);
        Assert.Equal("application/octet-stream", record.MimeType);
        Assert.Null(record.OriginalModifiedUtc);
    }

    // CA-02
    [Fact]
    public async Task HideAsync_SameSourceTwice_ReturnsDifferentFileIds()
    {
        var fileSystem = new FakeVaultFileSystem();
        var service = await CreateInitializedServiceAsync(fileSystem);

        var first = await service.HideAsync(FakeHideSource.FromBytes("foto.jpg", [1, 2]), Token);
        var second = await service.HideAsync(FakeHideSource.FromBytes("foto.jpg", [1, 2]), Token);

        Assert.NotEqual(first, second);
        Assert.True(fileSystem.FileExists(Paths.DataFile(first)));
        Assert.True(fileSystem.FileExists(Paths.DataFile(second)));
        Assert.Equal(2, ReadAllRecords().Count);
    }

    // CA-07
    [Fact]
    public async Task HideAsync_EmptySource_ReturnsFileId()
    {
        var fileSystem = new FakeVaultFileSystem();
        var service = await CreateInitializedServiceAsync(fileSystem);

        var fileId = await service.HideAsync(FakeHideSource.FromBytes("vacio.txt", [], declaredSize: 0), Token);

        Assert.Empty(fileSystem.ReadAllBytes(Paths.DataFile(fileId)));
        Assert.Equal(0, Assert.Single(ReadAllRecords()).SizeBytes);
    }

    // RN-06: tras ocultar no queda ningún .tmp
    [Fact]
    public async Task HideAsync_Success_LeavesNoTemporaryFile()
    {
        var fileSystem = new FakeVaultFileSystem();
        var service = await CreateInitializedServiceAsync(fileSystem);

        await service.HideAsync(FakeHideSource.FromBytes("foto.jpg", [1]), Token);

        Assert.DoesNotContain(fileSystem.FilePaths, path => path.EndsWith(VaultPaths.TemporaryExtension, StringComparison.Ordinal));
    }

    // RN-05: archivos mayores que el búfer de copia
    [Fact]
    public async Task HideAsync_SourceLargerThanCopyBuffer_StoresAllBytes()
    {
        var content = Enumerable.Range(0, 300_000).Select(index => (byte)index).ToArray();
        var fileSystem = new FakeVaultFileSystem();
        var service = await CreateInitializedServiceAsync(fileSystem);

        var fileId = await service.HideAsync(FakeHideSource.FromBytes("video.mp4", content), Token);

        Assert.Equal(content, fileSystem.ReadAllBytes(Paths.DataFile(fileId)));
    }

    [Fact]
    public async Task HideAsync_NotInitialized_Throws()
    {
        var service = CreateService(new FakeVaultFileSystem());

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.HideAsync(FakeHideSource.FromBytes("foto.jpg", [1]), Token));
    }
}
