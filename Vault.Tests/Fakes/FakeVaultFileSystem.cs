using Vault.Core.Services;

namespace Vault.Tests.Fakes;

public enum FakeFileOperation
{
    OpenRead,
    CreateNew,
    Write,
    Move,
    Delete,
}

// Sistema de archivos en memoria. Las rutas se comparan tal cual se reciben (el motor las arma con VaultPaths).
public class FakeVaultFileSystem(bool supportsHiddenAttribute = false) : IVaultFileSystem
{
    private readonly Dictionary<string, byte[]> _files = [];
    private readonly HashSet<string> _directories = [];

    public bool SupportsHiddenAttribute { get; } = supportsHiddenAttribute;

    public List<string> HiddenPaths { get; } = [];

    // Operación → excepción que lanza. Para Write, se lanza al escribir en un flujo de CreateNew.
    public Dictionary<FakeFileOperation, Exception> Failures { get; } = [];

    // Si tiene valor, los flujos de CreateNew descartan en silencio todo byte más allá de esa longitud.
    public long? MaximumWrittenLength { get; set; }

    public IReadOnlyCollection<string> FilePaths => _files.Keys;

    public byte[] ReadAllBytes(string path) => _files[path];

    public void AddFile(string path, byte[] content)
    {
        _files[path] = content;
    }

    public bool DirectoryExists(string path) => _directories.Contains(path);

    public void CreateDirectory(string path)
    {
        _directories.Add(path);
    }

    public void SetHidden(string path)
    {
        HiddenPaths.Add(path);
    }

    public bool FileExists(string path) => _files.ContainsKey(path);

    public Stream OpenRead(string path)
    {
        ThrowIfFailing(FakeFileOperation.OpenRead);
        if (!_files.TryGetValue(path, out var content))
        {
            throw new FileNotFoundException("Fake file not found.");
        }

        return new MemoryStream(content, writable: false);
    }

    public Stream CreateNew(string path)
    {
        ThrowIfFailing(FakeFileOperation.CreateNew);
        if (_files.ContainsKey(path))
        {
            throw new IOException("Fake file already exists.");
        }

        _files[path] = [];
        return new FakeWriteStream(this, path);
    }

    public void Move(string sourcePath, string destinationPath)
    {
        ThrowIfFailing(FakeFileOperation.Move);
        if (_files.ContainsKey(destinationPath))
        {
            throw new IOException("Fake destination already exists.");
        }

        _files[destinationPath] = _files[sourcePath];
        _files.Remove(sourcePath);
    }

    public void Delete(string path)
    {
        ThrowIfFailing(FakeFileOperation.Delete);
        _files.Remove(path);
    }

    public long GetLength(string path) => _files[path].LongLength;

    public IEnumerable<string> EnumerateFiles(string directory)
    {
        var prefix = directory + Path.DirectorySeparatorChar;
        return _files.Keys
            .Where(path => path.StartsWith(prefix, StringComparison.Ordinal))
            .Where(path => !path[prefix.Length..].Contains(Path.DirectorySeparatorChar))
            .ToList();
    }

    private void ThrowIfFailing(FakeFileOperation operation)
    {
        if (Failures.TryGetValue(operation, out var exception))
        {
            throw exception;
        }
    }

    private sealed class FakeWriteStream(FakeVaultFileSystem fileSystem, string path) : MemoryStream
    {
        // Única implementación real: base.Write(byte[], ...) de MemoryStream no vuelve a llamar a los overrides.
        // (MemoryStream.Write(span) en un tipo derivado delega en Write(byte[], ...): redirigir al revés recursa.)
        public override void Write(byte[] buffer, int offset, int count)
        {
            fileSystem.ThrowIfFailing(FakeFileOperation.Write);

            var allowed = count;
            if (fileSystem.MaximumWrittenLength is { } maximum)
            {
                allowed = (int)Math.Clamp(maximum - Length, 0, count);
            }

            base.Write(buffer, offset, allowed);
            fileSystem._files[path] = ToArray();
        }

        public override void Write(ReadOnlySpan<byte> buffer)
        {
            Write(buffer.ToArray(), 0, buffer.Length);
        }

        public override Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            Write(buffer, offset, count);
            return Task.CompletedTask;
        }

        public override ValueTask WriteAsync(ReadOnlyMemory<byte> buffer, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            Write(buffer.Span);
            return ValueTask.CompletedTask;
        }

        public override void WriteByte(byte value)
        {
            Write([value], 0, 1);
        }
    }
}
