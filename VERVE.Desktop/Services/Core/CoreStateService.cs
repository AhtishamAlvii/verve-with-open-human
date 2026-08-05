using CommunityToolkit.Mvvm.ComponentModel;
using VERVE.Desktop.Models;

namespace VERVE.Desktop.Services.Core;

public partial class CoreStateService : ObservableObject
{
    [ObservableProperty]
    private CoreState currentState = CoreState.Idle;

    public void SetState(CoreState state)
    {
        CurrentState = state;
    }
}