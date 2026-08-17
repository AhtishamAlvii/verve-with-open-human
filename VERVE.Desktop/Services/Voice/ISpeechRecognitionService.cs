using System.IO;

namespace VERVE.Desktop.Services.Voice;

public interface ISpeechRecognitionService
{
    Task<string> RecognizeAsync(
        Stream audioStream,
        CancellationToken cancellationToken = default);
}