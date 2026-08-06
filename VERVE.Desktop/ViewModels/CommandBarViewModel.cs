using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using VERVE.Desktop.Services.Core;

namespace VERVE.Desktop.ViewModels;

public partial class CommandBarViewModel : ObservableObject
{
    private readonly ChatStreamViewModel _chat;
    private readonly CoreStateService _core;

    public CommandBarViewModel(
        ChatStreamViewModel chat,
        CoreStateService core)
    {
        _chat = chat;
        _core = core;
    }

    [ObservableProperty]
    private string commandText = string.Empty;

    [RelayCommand]
    private async Task Send()
    {
        if (string.IsNullOrWhiteSpace(CommandText))
            return;

        var message = CommandText.Trim();

        CommandText = string.Empty;

        _chat.AddUserMessage(message);

        _core.SetThinking();

        await Task.Delay(1200);

        _chat.AddAssistantMessage("Hello Sir! I'm ready to help.");

        _core.SetSpeaking();

        await Task.Delay(1200);

        _core.SetIdle();
    }
}