using Vault.Core.Services;
using Vault.Tests.Fakes;

namespace Vault.Tests.ViewModels;

public class NavigationTests
{
    // CA-03
    [Fact]
    public async Task OpenCommand_WithRoute_AsksNavigationServiceForThatRoute()
    {
        var navigation = new FakeNavigationService();
        var viewModel = new ProbeViewModel(navigation);

        await viewModel.OpenCommand.ExecuteAsync(AppRoutes.Placeholder);

        Assert.Equal([AppRoutes.Placeholder], navigation.RequestedRoutes);
    }
}
