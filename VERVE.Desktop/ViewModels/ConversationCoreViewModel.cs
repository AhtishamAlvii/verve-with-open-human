using CommunityToolkit.Mvvm.ComponentModel;

namespace VERVE.Desktop.ViewModels;

public partial class ConversationCoreViewModel : ObservableObject
{
    [ObservableProperty]
    private string state = "Idle";

    [ObservableProperty]
    private bool isMuted = false;

    [ObservableProperty]
    private double amplitude = 0.0;
}