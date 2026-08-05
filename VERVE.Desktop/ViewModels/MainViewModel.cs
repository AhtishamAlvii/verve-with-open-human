using CommunityToolkit.Mvvm.ComponentModel;
using System.Windows.Controls;
using VERVE.Desktop.Services.Navigation;
using VERVE.Desktop.Views.Pages;

namespace VERVE.Desktop.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly INavigationService _navigationService;

    public MainViewModel(INavigationService navigationService)
    {
        _navigationService = navigationService;

        if (_navigationService is NavigationService service)
        {
            service.PropertyChanged += (_, e) =>
            {
                if (e.PropertyName == nameof(service.CurrentPage))
                {
                    CurrentPage = service.CurrentPage;
                }
            };
        }

        _navigationService.Navigate(new HomePage());
    }

    [ObservableProperty]
    private string title = "VERVE-AI";

    [ObservableProperty]
    private string status = "Ready";

    [ObservableProperty]
    private string version = "Version 1.0.0";

    [ObservableProperty]
    private UserControl currentPage = null!;
}