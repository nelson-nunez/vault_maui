namespace Vault.Core.Models;

// Resultado del arranque del motor (spec 003, RN-16 y RN-17).
public sealed record StartupReport(int DeletedTemporaryFiles, int OrphanFiles);
