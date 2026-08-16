namespace VERVE.Desktop.Services.Voice;

public interface IVoiceSessionService
{
    bool IsActive { get; }

    void Start();

    void Stop();

    event EventHandler<bool>? ActiveStateChanged;
}