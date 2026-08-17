namespace VERVE.Desktop.Services.Voice;

public interface ISpeechSynthesisService
{
    Task SpeakAsync(
        string text,
        CancellationToken cancellationToken = default);

    void Stop();
}