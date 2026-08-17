using VERVE.Desktop.Services.Voice;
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
    private readonly IVoiceSessionService _voiceSession;

    public CommandBarViewModel(
    ChatStreamViewModel chat,
    CoreStateService core,
    IAudioService audio,
    IVoiceSessionService voiceSession)
    {

        _chat = chat;
        _core = core;
        _audio = audio;
        _voiceSession = voiceSession;

        _voiceSession.ActiveStateChanged += OnVoiceSessionStateChanged;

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
    private async Task ToggleMicrophone()
    {
        if (_voiceSession.IsActive)
        {
            _voiceSession.Stop();
            return;
        }

        try
        {
            IsMuted = false;

            await _voiceSession.StartAsync(
                TimeSpan.FromSeconds(8));
        }
        catch (Exception ex)
        {
            IsMuted = true;
            Amplitude = 0;

            _core.SetError();

            System.Diagnostics.Debug.WriteLine(
                $"Voice session error: {ex}");
        }
    }

    private void OnAmplitudeChanged(
        object? sender,
        float value)
    {
        Amplitude = value;
    }
    private void OnVoiceSessionStateChanged(
    object? sender,
    bool isActive)
    {
        IsMuted = !isActive;

        if (!isActive)
        {
            Amplitude = 0;
        }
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