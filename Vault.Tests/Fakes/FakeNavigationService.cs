using Vault.Core.Services;

namespace Vault.Tests.Fakes;

public class FakeNavigationService : INavigationService
{
    public List<string> RequestedRoutes { get; } = [];

    public Task GoToAsync(string route)
    {
        RequestedRoutes.Add(route);
        return Task.CompletedTask;
    }

    public Task GoBackAsync() => Task.CompletedTask;
}
