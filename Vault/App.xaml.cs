using Vault.Core.Services;
using Vault.Services;

namespace Vault;

public partial class App : Application
{
    public const string LocalizerResourceKey = "Localizer";

    private readonly IServiceProvider _services;

    public App(IServiceProvider services)
    {
        InitializeComponent();
        _services = services;

        Resources[LocalizerResourceKey] = services.GetRequiredService<Localizer>();
        services.GetRequiredService<AppearanceService>().Start(this);
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(_services.GetRequiredService<AppShell>());
    }
}
