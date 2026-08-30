using System.Speech.Synthesis;

namespace VERVE.Desktop.Services.Voice;

public sealed class WindowsSpeechSynthesisService
    : ISpeechSynthesisService,
      IDisposable
{
    private readonly SpeechSynthesizer _synthesizer;

    private readonly object _lock = new();

    public WindowsSpeechSynthesisService()
    {
        _synthesizer = new SpeechSynthesizer();

        _synthesizer.Rate = 0;
        _synthesizer.Volume = 100;
    }

    public Task SpeakAsync(
        string text,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(text);

        cancellationToken.ThrowIfCancellationRequested();

        return Task.Run(
            () =>
            {
                lock (_lock)
                {
                    cancellationToken.ThrowIfCancellationRequested();

                    _synthesizer.Speak(text);
                }
            },
            cancellationToken);
    }

    public void Stop()
    {
        lock (_lock)
        {
            _synthesizer.SpeakAsyncCancelAll();
        }
    }

    public void Dispose()
    {
        lock (_lock)
        {
            _synthesizer.SpeakAsyncCancelAll();
            _synthesizer.Dispose();
        }
    }
}