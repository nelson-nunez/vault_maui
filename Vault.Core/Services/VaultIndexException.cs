namespace Vault.Core.Services;

// El índice no se puede abrir; el archivo queda sin cambios. El mensaje no incluye rutas (constitución §3).
public class VaultIndexException : Exception
{
    public VaultIndexException(VaultIndexError error)
        : base($"The vault index cannot be opened: {error}.")
    {
        Error = error;
    }

    public VaultIndexError Error { get; }
}
