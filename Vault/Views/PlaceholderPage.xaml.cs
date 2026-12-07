using Vault.Core.ViewModels;

namespace Vault.Views;

public partial class PlaceholderPage : ContentPage
{
    public PlaceholderPage(PlaceholderViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
