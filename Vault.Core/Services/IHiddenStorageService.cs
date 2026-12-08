using Vault.Core.Models;

namespace Vault.Core.Services;

public interface IHiddenStorageService
{
    // Prepara .vault/, abre el índice y limpia restos de operaciones anteriores.
    Task<StartupReport> InitializeAsync(CancellationToken cancellationToken);

    // Copia el origen al vault y lo registra. Devuelve el FileId (32 hex) solo si todo terminó bien.
    Task<string> HideAsync(HideSource source, CancellationToken cancellationToken);
}
