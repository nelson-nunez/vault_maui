using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Vault.Core.Services;

namespace Vault.Tests.ViewModels;

public partial class ProbeViewModel(INavigationService navigationService) : ObservableObject
{
    [RelayCommand]
    private Task OpenAsync(string route) => navigationService.GoToAsync(route);
}
