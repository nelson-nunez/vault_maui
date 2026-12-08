using SQLite;
using Vault.Core.Models;
using Vault.Core.Services;

namespace Vault.Tests.Services;

// SQLite real sobre archivos temporales (convenciones: índice y migraciones).
public sealed class VaultIndexTests : IDisposable
{
    private readonly string _directory = Path.Combine(Path.GetTempPath(), "vault-index-tests-" + Guid.NewGuid().ToString("N"));
    private readonly string _path;

    public VaultIndexTests()
    {
        Directory.CreateDirectory(_directory);
        _path = Path.Combine(_directory, "index.db");
    }

    public void Dispose()
    {
        Directory.Delete(_directory, recursive: true);
    }

    private static int ReadUserVersion(string path)
    {
        using var connection = new SQLiteConnection(new SQLiteConnectionString(path, SQLiteOpenFlags.ReadOnly, true));
        return connection.ExecuteScalar<int>("PRAGMA user_version");
    }

    private static void CreateDatabaseWithVersion(string path, int version)
    {
        using var connection = new SQLiteConnection(path);
        connection.Execute("CREATE TABLE Other (Id INTEGER)");
        connection.Execute($"PRAGMA user_version = {version}");
    }

    private static VaultFileRecord CreateRecord(string fileId) => new()
    {
        FileId = fileId,
        OriginalName = "foto",
        DisplayName = "foto",
        Extension = ".jpg",
        MimeType = "image/jpeg",
        SizeBytes = 3,
        OriginalModifiedUtc = new DateTimeOffset(2026, 1, 2, 3, 4, 5, TimeSpan.Zero),
        ImportedUtc = new DateTimeOffset(2026, 12, 7, 10, 0, 0, TimeSpan.Zero),
    };

    // CA-13
    [Fact]
    public void Open_NewDatabase_SetsUserVersionToOne()
    {
        using (VaultIndex.Open(_path))
        {
        }

        Assert.Equal(1, ReadUserVersion(_path));
    }

    // CA-13 y esquema v1 de la spec 003
    [Fact]
    public void Open_NewDatabase_CreatesTableWithAllVersionOneColumns()
    {
        using (VaultIndex.Open(_path))
        {
        }

        using var connection = new SQLiteConnection(_path);
        var columns = connection.GetTableInfo("VaultFiles").Select(column => column.Name);

        string[] expected =
        [
            "FileId", "OriginalName", "DisplayName", "Extension", "MimeType", "SizeBytes",
            "OriginalModifiedUtc", "ImportedUtc", "FolderId", "DeletedUtc",
        ];
        Assert.Equal(expected.Order(), columns.Order());
    }

    // CA-14
    [Fact]
    public void Open_NewerVersion_ThrowsAndLeavesFileIdentical()
    {
        CreateDatabaseWithVersion(_path, 99);
        var before = File.ReadAllBytes(_path);

        var exception = Assert.Throws<VaultIndexException>(() => VaultIndex.Open(_path));

        Assert.Equal(VaultIndexError.NewerVersion, exception.Error);
        Assert.Equal(before, File.ReadAllBytes(_path));
        Assert.Equal(["index.db"], Directory.GetFiles(_directory).Select(Path.GetFileName));
    }

    // CA-14
    [Fact]
    public void Open_CorruptBytes_ThrowsAndLeavesFileIdentical()
    {
        var corrupt = Enumerable.Range(0, 4096).Select(index => (byte)(index * 37)).ToArray();
        File.WriteAllBytes(_path, corrupt);

        var exception = Assert.Throws<VaultIndexException>(() => VaultIndex.Open(_path));

        Assert.Equal(VaultIndexError.Unreadable, exception.Error);
        Assert.Equal(corrupt, File.ReadAllBytes(_path));
        Assert.Equal(["index.db"], Directory.GetFiles(_directory).Select(Path.GetFileName));
    }

    // CA-14: el mensaje no revela la ruta (constitución §3)
    [Fact]
    public void Open_CorruptBytes_MessageDoesNotContainPath()
    {
        File.WriteAllBytes(_path, [1, 2, 3, 4]);

        var exception = Assert.Throws<VaultIndexException>(() => VaultIndex.Open(_path));

        Assert.DoesNotContain(_directory, exception.ToString(), StringComparison.OrdinalIgnoreCase);
    }

    // Migración 0 → 1 sobre una base existente: copia previa que se borra al terminar bien (architecture.md)
    [Fact]
    public void Open_ExistingVersionZero_MigratesAndRemovesBackup()
    {
        CreateDatabaseWithVersion(_path, 0);

        using (VaultIndex.Open(_path))
        {
        }

        Assert.Equal(1, ReadUserVersion(_path));
        Assert.Equal(["index.db"], Directory.GetFiles(_directory).Select(Path.GetFileName));
    }

    [Fact]
    public void Insert_ThenReopen_FindReturnsSameRecord()
    {
        var record = CreateRecord("0123456789abcdef0123456789abcdef");
        using (var index = VaultIndex.Open(_path))
        {
            index.Insert(record);
        }

        using var reopened = VaultIndex.Open(_path);
        var found = reopened.Find(record.FileId);

        Assert.NotNull(found);
        Assert.Equivalent(record, found, strict: true);
        Assert.Equal(TimeSpan.Zero, found.ImportedUtc.Offset);
    }

    [Fact]
    public void Delete_ExistingRecord_RemovesIt()
    {
        var record = CreateRecord("0123456789abcdef0123456789abcdef");
        using var index = VaultIndex.Open(_path);
        index.Insert(record);

        index.Delete(record.FileId);

        Assert.Null(index.Find(record.FileId));
        Assert.Empty(index.GetAllFileIds());
    }

    [Fact]
    public void GetAllFileIds_TwoRecords_ReturnsBoth()
    {
        using var index = VaultIndex.Open(_path);
        index.Insert(CreateRecord("aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa"));
        index.Insert(CreateRecord("bbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbb"));

        Assert.Equal(
            ["aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa", "bbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbb"],
            index.GetAllFileIds().Order());
    }
}
