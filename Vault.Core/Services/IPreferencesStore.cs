namespace Vault.Core.Services;

public interface IPreferencesStore
{
    string? Get(string key);

    void Set(string key, string value);
}
