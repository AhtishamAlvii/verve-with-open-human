using System.Windows.Controls;

namespace VERVE.Desktop.Services.Navigation;

public interface INavigationService
{
    UserControl CurrentPage { get; }

    void Navigate(UserControl page);
}