using CommunityToolkit.Mvvm.ComponentModel;
using System.Windows.Controls;

namespace VERVE.Desktop.Services.Navigation;

public partial class NavigationService : ObservableObject, INavigationService
{
    [ObservableProperty]
    private UserControl currentPage = null!;

    public void Navigate(UserControl page)
    {
        CurrentPage = page;
    }
}