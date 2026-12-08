namespace Vault.Core.Services;

public enum VaultIndexError
{
    // user_version mayor que la conocida (RN-18).
    NewerVersion,

    // SQLite no puede leer la base (RN-19).
    Unreadable,
}
