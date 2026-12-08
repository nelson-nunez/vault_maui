using SQLite;

namespace Vault.Core.Models;

// Fila del índice, esquema v1 (spec 003). La tabla la crea la migración de VaultIndex, no sqlite-net.
[Table("VaultFiles")]
public class VaultFileRecord
{
    // GUID en 32 hex minúsculas; también es el nombre del .dat.
    [PrimaryKey]
    public string FileId { get; set; } = string.Empty;

    // Sin extensión.
    public string OriginalName { get; set; } = string.Empty;

    public string DisplayName { get; set; } = string.Empty;

    // Con punto (".jpg"); vacía si el original no tenía.
    public string Extension { get; set; } = string.Empty;

    public string MimeType { get; set; } = string.Empty;

    public long SizeBytes { get; set; }

    public DateTimeOffset? OriginalModifiedUtc { get; set; }

    public DateTimeOffset ImportedUtc { get; set; }

    public string? FolderId { get; set; }

    public DateTimeOffset? DeletedUtc { get; set; }
}
