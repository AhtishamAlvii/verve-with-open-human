using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using VERVE.Desktop.Services.AI;
using VERVE.Desktop.Services.Core;
using VERVE.Desktop.Services.Memory;

namespace VERVE.Desktop.ViewModels;

public partial class CommandBarViewModel : ObservableObject
{
    private readonly ChatStreamViewModel _chat;
    private readonly CoreStateService _core;
    private readonly IAIService _ai;
    private readonly IMemoryService _memory;

    public CommandBarViewModel(
        ChatStreamViewModel chat,
        CoreStateService core,
        IAIService ai,
        IMemoryService memory)
    {
        _chat = chat;
        _core = core;
        _ai = ai;
        _memory = memory;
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

        // Show user's message
        _chat.AddUserMessage(message);

        // Save user's message
        _memory.Remember($"USER: {message}");

        // AI starts thinking
        _core.SetThinking();

        // Ask AI
        var reply = await _ai.ProcessAsync(message);

        // Save AI reply
        _memory.Remember($"VERVE: {reply}");

        // Show AI reply
        _chat.AddAssistantMessage(reply);

        // Speaking animation
        _core.SetSpeaking();

        await Task.Delay(800);

        // Back to idle
        _core.SetIdle();
    }
}