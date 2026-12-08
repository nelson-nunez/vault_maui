using Vault.Core.Models;

namespace Vault.Core.Services;

// Motor de almacenamiento oculto (spec 003, ADR-0002). No escribe logs: nombres y rutas no salen de aquí (constitución §3).
public sealed class HiddenStorageService(
    IVaultFileSystem fileSystem,
    VaultPaths paths,
    Func<IVaultIndex> openIndex,
    TimeProvider timeProvider) : IHiddenStorageService, IDisposable
{
    private const int CopyBufferSize = 81920;
    private const string DefaultMimeType = "application/octet-stream";

    private IVaultIndex? _index;

    public Task<StartupReport> InitializeAsync(CancellationToken cancellationToken)
    {
        return Task.Run(() => Initialize(cancellationToken), cancellationToken);
    }

    public Task<string> HideAsync(HideSource source, CancellationToken cancellationToken)
    {
        var index = RequireIndex();
        return Task.Run(() => HideCoreAsync(index, source, cancellationToken), cancellationToken);
    }

    public void Dispose()
    {
        _index?.Dispose();
    }

    private IVaultIndex RequireIndex()
    {
        return _index ?? throw new InvalidOperationException("The hidden storage has not been initialized.");
    }

    // Copia a .tmp → .dat → fila (RN-05, RN-06, RN-08). El FileId no deriva del nombre original (RN-04).
    private async Task<string> HideCoreAsync(IVaultIndex index, HideSource source, CancellationToken cancellationToken)
    {
        var fileId = Guid.NewGuid().ToString("N");
        var temporaryPath = paths.TemporaryFile(fileId);
        var dataPath = paths.DataFile(fileId);

        await using (var input = await source.OpenReadAsync(cancellationToken))
        await using (var output = fileSystem.CreateNew(temporaryPath))
        {
            await input.CopyToAsync(output, CopyBufferSize, cancellationToken);
        }

        fileSystem.Move(temporaryPath, dataPath);
        index.Insert(CreateRecord(fileId, source, fileSystem.GetLength(dataPath)));
        return fileId;
    }

    private VaultFileRecord CreateRecord(string fileId, HideSource source, long sizeBytes)
    {
        var fileName = Path.GetFileName(source.FileName);
        var originalName = Path.GetFileNameWithoutExtension(fileName);
        var mimeType = string.IsNullOrWhiteSpace(source.ContentType) ? DefaultMimeType : source.ContentType;

        return new VaultFileRecord
        {
            FileId = fileId,
            OriginalName = originalName,
            DisplayName = originalName,
            Extension = Path.GetExtension(fileName),
            MimeType = mimeType,
            SizeBytes = sizeBytes,
            OriginalModifiedUtc = source.ModifiedUtc?.ToUniversalTime(),
            ImportedUtc = timeProvider.GetUtcNow(),
        };
    }

    private StartupReport Initialize(CancellationToken cancellationToken)
    {
        PrepareVaultDirectory();

        // Antes de limpiar: con un índice ilegible no se toca nada (RN-19).
        _index ??= openIndex();
        cancellationToken.ThrowIfCancellationRequested();

        var deletedTemporaryFiles = DeleteTemporaryFiles();
        var orphanFiles = CountOrphanFiles(_index);
        return new StartupReport(deletedTemporaryFiles, orphanFiles);
    }

    // RN-01, RN-02, RN-03
    private void PrepareVaultDirectory()
    {
        if (!fileSystem.DirectoryExists(paths.VaultDirectory))
        {
            fileSystem.CreateDirectory(paths.VaultDirectory);
        }

        if (!fileSystem.FileExists(paths.NoMediaFile))
        {
            using var noMedia = fileSystem.CreateNew(paths.NoMediaFile);
        }

        if (fileSystem.SupportsHiddenAttribute)
        {
            fileSystem.SetHidden(paths.VaultDirectory);
        }
    }

    // RN-16
    private int DeleteTemporaryFiles()
    {
        var temporaryFiles = FilesWithExtension(VaultPaths.TemporaryExtension);
        foreach (var temporaryFile in temporaryFiles)
        {
            fileSystem.Delete(temporaryFile);
        }

        return temporaryFiles.Count;
    }

    // RN-17: los .dat sin fila se conservan; solo se cuentan.
    private int CountOrphanFiles(IVaultIndex index)
    {
        var indexedIds = index.GetAllFileIds().ToHashSet(StringComparer.Ordinal);
        return FilesWithExtension(VaultPaths.DataExtension)
            .Count(path => !indexedIds.Contains(Path.GetFileNameWithoutExtension(path)));
    }

    private List<string> FilesWithExtension(string extension)
    {
        return fileSystem.EnumerateFiles(paths.VaultDirectory)
            .Where(path => string.Equals(Path.GetExtension(path), extension, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }
}
