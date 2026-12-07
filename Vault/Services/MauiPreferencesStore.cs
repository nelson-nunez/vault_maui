using Vault.Core.Services;

namespace Vault.Services;

public class MauiPreferencesStore : IPreferencesStore
{
    public string? Get(string key) => Preferences.Default.Get<string?>(key, null);

    public void Set(string key, string value) => Preferences.Default.Set(key, value);
}
