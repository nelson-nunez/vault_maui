using Vault.Core.Models;

namespace Vault.Tests.Fakes;

public static class FakeHideSource
{
    // Origen en memoria de solo lectura: el motor no puede escribirlo.
    public static HideSource FromBytes(
        string fileName,
        byte[] content,
        string? contentType = null,
        long? declaredSize = null,
        DateTimeOffset? modifiedUtc = null)
    {
        return new HideSource(
            fileName,
            contentType,
            declaredSize,
            modifiedUtc,
            _ => Task.FromResult<Stream>(new MemoryStream(content, writable: false)));
    }
}
