using Vault.Core.Models;
using Vault.Core.Services;
using Vault.Tests.Fakes;

namespace Vault.Tests.Services;

// Sistema de archivos falso para el vault y SQLite real en un archivo temporal para el índice.
public abstract class HiddenStorageServiceTestBase : IDisposable
{
    protected const string DataRoot = "/data";

    private readonly string _indexDirectory = Path.Combine(Path.GetTempPath(), "vault-storage-tests-" + Guid.NewGuid().ToString("N"));
    private readonly List<HiddenStorageService> _services = [];

    protected HiddenStorageServiceTestBase()
    {
        Directory.CreateDirectory(_indexDirectory);
        IndexPath = Path.Combine(_indexDirectory, "index.db");
    }

    protected string IndexPath { get; }

    protected VaultPaths Paths { get; } = new(DataRoot);

    protected FakeTimeProvider Time { get; } = new(new DateTimeOffset(2026, 12, 7, 12, 0, 0, TimeSpan.Zero));

    protected static CancellationToken Token => TestContext.Current.CancellationToken;

    public void Dispose()
    {
        foreach (var service in _services)
        {
            service.Dispose();
        }

        Directory.Delete(_indexDirectory, recursive: true);
        GC.SuppressFinalize(this);
    }

    protected HiddenStorageService CreateService(FakeVaultFileSystem fileSystem, Func<IVaultIndex>? openIndex = null)
    {
        var service = new HiddenStorageService(fileSystem, Paths, openIndex ?? (() => VaultIndex.Open(IndexPath)), Time);
        _services.Add(service);
        return service;
    }

    protected async Task<HiddenStorageService> CreateInitializedServiceAsync(FakeVaultFileSystem fileSystem)
    {
        var service = CreateService(fileSystem);
        await service.InitializeAsync(Token);
        return service;
    }

    // Lee el índice con una conexión propia, como lo vería otro proceso.
    protected IReadOnlyCollection<VaultFileRecord> ReadAllRecords()
    {
        using var index = VaultIndex.Open(IndexPath);
        return index.GetAllFileIds().Select(fileId => index.Find(fileId)!).ToList();
    }

    protected static VaultFileRecord CreateRecord(string fileId) => new()
    {
        FileId = fileId,
        OriginalName = "foto",
        DisplayName = "foto",
        Extension = ".jpg",
        MimeType = "image/jpeg",
        SizeBytes = 1,
        ImportedUtc = DateTimeOffset.UnixEpoch,
    };
}
