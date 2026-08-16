namespace VERVE.Desktop.Services.Audio;

public interface IAudioService
{
    bool IsListening { get; }

    event EventHandler<float>? AmplitudeChanged;

    void StartListening();

    void StopListening();
}