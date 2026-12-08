namespace Vault.Core.Models;

// Archivo a ocultar. El motor solo lo lee: nunca lo escribe ni lo borra (spec 003, RN-09).
public sealed record HideSource(
    string FileName,
    string? ContentType,
    long? DeclaredSize,
    DateTimeOffset? ModifiedUtc,
    Func<CancellationToken, Task<Stream>> OpenReadAsync);
