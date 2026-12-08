using SQLite;
using Vault.Core.Models;

namespace Vault.Core.Services;

// Índice SQLite en claro (ADR-0002). Esquema versionado con PRAGMA user_version y migraciones N → N+1.
public sealed class VaultIndex : IVaultIndex
{
    public const int CurrentVersion = 1;

    private const string BackupSuffix = ".bak";

    // Posición i: migración de la versión i a la i + 1.
    private static readonly Action<SQLiteConnection>[] Migrations =
    [
        MigrateToVersion1,
    ];

    private readonly SQLiteConnection _connection;

    private VaultIndex(SQLiteConnection connection)
    {
        _connection = connection;
    }

    // Una base existente se lee primero en solo lectura: si es más nueva o ilegible, no se abre en escritura (RN-18, 19).
    public static VaultIndex Open(string path)
    {
        var databaseExists = File.Exists(path);
        if (databaseExists)
        {
            var existingVersion = ReadVersionReadOnly(path);
            if (existingVersion > CurrentVersion)
            {
                throw new VaultIndexException(VaultIndexError.NewerVersion);
            }
        }

        var connection = OpenReadWrite(path);
        try
        {
            var version = ReadVersion(connection);
            if (version < CurrentVersion)
            {
                Migrate(connection, path, version, databaseExists);
            }
        }
        catch (SQLiteException)
        {
            connection.Dispose();
            throw new VaultIndexException(VaultIndexError.Unreadable);
        }

        return new VaultIndex(connection);
    }

    public void Insert(VaultFileRecord record)
    {
        _connection.Insert(record);
    }

    public VaultFileRecord? Find(string fileId)
    {
        return _connection.Find<VaultFileRecord>(fileId);
    }

    public void Delete(string fileId)
    {
        _connection.Delete<VaultFileRecord>(fileId);
    }

    public IReadOnlyCollection<string> GetAllFileIds()
    {
        return _connection.QueryScalars<string>("SELECT FileId FROM VaultFiles");
    }

    public void Dispose()
    {
        _connection.Dispose();
    }

    private static int ReadVersionReadOnly(string path)
    {
        try
        {
            var connectionString = new SQLiteConnectionString(path, SQLiteOpenFlags.ReadOnly, storeDateTimeAsTicks: true);
            using var connection = new SQLiteConnection(connectionString);
            return ReadVersion(connection);
        }
        catch (SQLiteException)
        {
            throw new VaultIndexException(VaultIndexError.Unreadable);
        }
    }

    private static SQLiteConnection OpenReadWrite(string path)
    {
        var flags = SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.Create | SQLiteOpenFlags.FullMutex;
        try
        {
            return new SQLiteConnection(new SQLiteConnectionString(path, flags, storeDateTimeAsTicks: true));
        }
        catch (SQLiteException)
        {
            throw new VaultIndexException(VaultIndexError.Unreadable);
        }
    }

    private static int ReadVersion(SQLiteConnection connection)
    {
        return connection.ExecuteScalar<int>("PRAGMA user_version");
    }

    // Copia previa de una base existente; se borra solo si todas las migraciones terminan bien.
    // Si ya hay una copia de un intento anterior, se conserva tal cual.
    private static void Migrate(SQLiteConnection connection, string path, int fromVersion, bool databaseExisted)
    {
        var backupPath = path + BackupSuffix;
        var createdBackup = false;
        if (databaseExisted && !File.Exists(backupPath))
        {
            File.Copy(path, backupPath);
            createdBackup = true;
        }

        for (var version = fromVersion; version < CurrentVersion; version++)
        {
            var migration = Migrations[version];
            var targetVersion = version + 1;
            connection.RunInTransaction(() =>
            {
                migration(connection);
                connection.Execute($"PRAGMA user_version = {targetVersion}");
            });
        }

        if (createdBackup)
        {
            File.Delete(backupPath);
        }
    }

    private static void MigrateToVersion1(SQLiteConnection connection)
    {
        connection.Execute(
            """
            CREATE TABLE VaultFiles (
                FileId TEXT NOT NULL PRIMARY KEY,
                OriginalName TEXT NOT NULL,
                DisplayName TEXT NOT NULL,
                Extension TEXT NOT NULL,
                MimeType TEXT NOT NULL,
                SizeBytes INTEGER NOT NULL,
                OriginalModifiedUtc INTEGER NULL,
                ImportedUtc INTEGER NOT NULL,
                FolderId TEXT NULL,
                DeletedUtc INTEGER NULL
            )
            """);
    }
}
