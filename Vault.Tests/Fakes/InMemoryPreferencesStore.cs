using Vault.Core.Services;

namespace Vault.Tests.Fakes;

public class InMemoryPreferencesStore : IPreferencesStore
{
    public Dictionary<string, string> Values { get; } = [];

    public string? Get(string key) => Values.GetValueOrDefault(key);

    public void Set(string key, string value) => Values[key] = value;
}
