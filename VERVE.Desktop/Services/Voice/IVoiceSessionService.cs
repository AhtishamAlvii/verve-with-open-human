namespace VERVE.Desktop.Services.Voice;

public interface IVoiceSessionService
{
    bool IsActive { get; }

    event EventHandler<bool>? ActiveStateChanged;

    Task StartAsync(
        TimeSpan maximumUtteranceDuration,
        CancellationToken cancellationToken = default);

    void Stop();
}