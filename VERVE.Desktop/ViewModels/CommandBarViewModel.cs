using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using VERVE.Desktop.Services.Audio;
using VERVE.Desktop.Services.Core;

namespace VERVE.Desktop.ViewModels;

public partial class CommandBarViewModel : ObservableObject
{
    private readonly ChatStreamViewModel _chat;
    private readonly CoreStateService _core;
    private readonly IAudioService _audio;

    public CommandBarViewModel(
        ChatStreamViewModel chat,
        CoreStateService core,
        IAudioService audio)
    {
        _chat = chat;
        _core = core;
        _audio = audio;

        _audio.AmplitudeChanged += OnAmplitudeChanged;
    }

    // ------------------------
    // Command Text
    // ------------------------

    [ObservableProperty]
    private string commandText = string.Empty;

    // ------------------------
    // Microphone
    // ------------------------

    [ObservableProperty]
    private bool isMuted = true;

    [ObservableProperty]
    private double amplitude;

    [RelayCommand]
    private void ToggleMicrophone()
    {
        if (_audio.IsListening)
        {
            _audio.StopListening();

            IsMuted = true;
            Amplitude = 0;

            _core.SetMuted();

            return;
        }

        try
        {
            _audio.StartListening();

            IsMuted = false;

            _core.SetListening();
        }
        catch (Exception ex)
        {
            IsMuted = true;
            Amplitude = 0;

            _core.SetError();

            System.Diagnostics.Debug.WriteLine(
                $"Microphone error: {ex}");
        }
    }

    private void OnAmplitudeChanged(
        object? sender,
        float value)
    {
        Amplitude = value;
    }

    // ------------------------
    // Send Message
    // ------------------------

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

        _chat.AddAssistantMessage(
            "Hello Sir! I'm ready to help.");

        _core.SetSpeaking();

        await Task.Delay(1200);

        _core.SetIdle();
    }
}