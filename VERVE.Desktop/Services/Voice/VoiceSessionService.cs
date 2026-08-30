using VERVE.Desktop.Services.AI;
using VERVE.Desktop.Services.Voice;
using VERVE.Desktop.Services.Audio;
using VERVE.Desktop.Services.Core;
using VERVE.Desktop.ViewModels;

namespace VERVE.Desktop.Services.Voice;

public sealed class VoiceSessionService : IVoiceSessionService
{
    private readonly IAudioService _audio;
    private readonly ISpeechRecognitionService _speech;
    private readonly IAIService _ai;
    private readonly CoreStateService _core;
    private readonly ChatStreamViewModel _chat;
    private readonly ISpeechSynthesisService _speechSynthesis;

    private bool _isActive;

    public bool IsActive => _isActive;

    public event EventHandler<bool>? ActiveStateChanged;

    public VoiceSessionService(
        IAudioService audio,
        ISpeechRecognitionService speech,
        IAIService ai,
        ISpeechSynthesisService speechSynthesis,
        CoreStateService core,
        ChatStreamViewModel chat)
    {
        _audio = audio;
        _speech = speech;
        _ai = ai;
        _speechSynthesis = speechSynthesis;
        _core = core;
        _chat = chat;
    }

    public async Task StartAsync(
        TimeSpan maximumUtteranceDuration,
        CancellationToken cancellationToken = default)
    {
        if (_isActive)
            return;

        if (maximumUtteranceDuration <= TimeSpan.Zero)
            throw new ArgumentOutOfRangeException(
                nameof(maximumUtteranceDuration));

        _isActive = true;
        ActiveStateChanged?.Invoke(this, true);

        try
        {
            _core.SetListening();

            using var audioStream =
                await _audio.CaptureUtteranceAsync(
                    maximumUtteranceDuration,
                    cancellationToken);

            _core.SetThinking();

            var recognizedText =
                await _speech.RecognizeAsync(
                    audioStream,
                    cancellationToken);

            if (string.IsNullOrWhiteSpace(recognizedText))
            {
                _core.SetIdle();
                return;
            }

            _chat.AddUserMessage(recognizedText);

            var response =
                await _ai.ProcessAsync(
                    recognizedText);

            if (!string.IsNullOrWhiteSpace(response))
            {
                _core.SetSpeaking();

                _chat.AddAssistantMessage(response);

                await _speechSynthesis.SpeakAsync(
                    response,
                    cancellationToken);
            }

            _core.SetIdle();
        }
        catch (OperationCanceledException)
        {
            _core.SetIdle();
        }
        catch (Exception ex)
        {
            _core.SetError();

            System.Diagnostics.Debug.WriteLine(
                $"Voice session error: {ex}");

            System.Windows.MessageBox.Show(
                ex.ToString(),
                "VERVE Voice Error",
                System.Windows.MessageBoxButton.OK,
                System.Windows.MessageBoxImage.Error);
        }
        finally
        {
            _isActive = false;
            ActiveStateChanged?.Invoke(this, false);
        }
    }

    public void Stop()
    {
        if (!_isActive)
            return;

        _audio.StopListening();

        _isActive = false;

        ActiveStateChanged?.Invoke(this, false);

        _core.SetMuted();
    }
}