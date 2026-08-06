using CommunityToolkit.Mvvm.ComponentModel;
using VERVE.Desktop.Models;

namespace VERVE.Desktop.Services.Core;

public partial class CoreStateService : ObservableObject
{
    [ObservableProperty]
    private CoreState currentState = CoreState.Idle;

    public void SetIdle()
    {
        CurrentState = CoreState.Idle;
    }

    public void SetListening()
    {
        CurrentState = CoreState.Listening;
    }

    public void SetThinking()
    {
        CurrentState = CoreState.Thinking;
    }

    public void SetSpeaking()
    {
        CurrentState = CoreState.Speaking;
    }

    public void SetWorking()
    {
        CurrentState = CoreState.Working;
    }

    public void SetMuted()
    {
        CurrentState = CoreState.Muted;
    }

    public void SetError()
    {
        CurrentState = CoreState.Error;
    }
}