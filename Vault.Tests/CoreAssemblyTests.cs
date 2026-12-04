using Vault.Core.Services;

namespace Vault.Tests;

public class CoreAssemblyTests
{
    // CA-01
    [Fact]
    public void CoreAssembly_References_DoNotIncludeMaui()
    {
        var references = typeof(INavigationService).Assembly.GetReferencedAssemblies();

        Assert.DoesNotContain(
            references,
            reference => reference.Name!.StartsWith("Microsoft.Maui", StringComparison.OrdinalIgnoreCase));
    }
}
