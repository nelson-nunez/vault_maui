using Vault.Core.Models;

namespace Vault.Core.Services;

public interface IVaultIndex : IDisposable
{
    void Insert(VaultFileRecord record);

    VaultFileRecord? Find(string fileId);

    void Delete(string fileId);

    IReadOnlyCollection<string> GetAllFileIds();
}
