using CommunityToolkit.Mvvm.ComponentModel;
using System.Windows.Controls;
using VERVE.Desktop.Services.Core;
using VERVE.Desktop.Services.Navigation;
using VERVE.Desktop.Views.Pages;

namespace VERVE.Desktop.ViewModels;

public partial class MainViewModel : BaseViewModel
{
    private readonly INavigationService _navigationService;
    private readonly CoreStateService _coreStateService;

    public MainViewModel(
        INavigationService navigationService,
        CoreStateService coreStateService,
        ConversationCoreViewModel conversationCoreViewModel,
        ChatStreamViewModel chatStreamViewModel,
        CommandBarViewModel commandBarViewModel)
    {
        _navigationService = navigationService;
        _coreStateService = coreStateService;

        ConversationCore = conversationCoreViewModel;
        Chat = chatStreamViewModel;
        CommandBar = commandBarViewModel;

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

    public CoreStateService CoreState => _coreStateService;

    // Child ViewModels
    public ConversationCoreViewModel ConversationCore { get; }

    public ChatStreamViewModel Chat { get; }

    public CommandBarViewModel CommandBar { get; }
}