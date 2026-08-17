using System.IO;
using Whisper.net;
using Whisper.net.Ggml;

namespace VERVE.Desktop.Services.Voice;

public sealed class WhisperSpeechRecognitionService
    : ISpeechRecognitionService,
      IDisposable
{
    private readonly string _modelPath;

    private WhisperFactory? _factory;
    private WhisperProcessor? _processor;

    private readonly SemaphoreSlim _initializationLock = new(1, 1);

    public WhisperSpeechRecognitionService()
    {
        var modelsDirectory = Path.Combine(
            Environment.GetFolderPath(
                Environment.SpecialFolder.LocalApplicationData),
            "VERVE",
            "Models");

        Directory.CreateDirectory(modelsDirectory);

        _modelPath = Path.Combine(
            modelsDirectory,
            "ggml-base.bin");
    }

    public async Task<string> RecognizeAsync(
        Stream audioStream,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(audioStream);

        await EnsureInitializedAsync(cancellationToken);

        var segments = new List<string>();

        await foreach (var result in
            _processor!.ProcessAsync(
                audioStream,
                cancellationToken))
        {
            var text = result.Text?.Trim();

            if (!string.IsNullOrWhiteSpace(text))
            {
                segments.Add(text);
            }
        }

        return string.Join(
                " ",
                segments)
            .Trim();
    }

    private async Task EnsureInitializedAsync(
        CancellationToken cancellationToken)
    {
        if (_processor != null)
            return;

        await _initializationLock.WaitAsync(
            cancellationToken);

        try
        {
            if (_processor != null)
                return;

            if (!File.Exists(_modelPath))
            {
                using var modelStream =
                    await WhisperGgmlDownloader.Default
                        .GetGgmlModelAsync(
                            GgmlType.Base);

                await using var modelFile =
                    File.Create(_modelPath);

                await modelStream.CopyToAsync(
                    modelFile,
                    cancellationToken);
            }

            _factory =
                WhisperFactory.FromPath(_modelPath);

            _processor =
                _factory
                    .CreateBuilder()
                    .WithLanguage("auto")
                    .Build();
        }
        finally
        {
            _initializationLock.Release();
        }
    }

    public void Dispose()
    {
        _processor?.Dispose();
        _factory?.Dispose();
        _initializationLock.Dispose();
    }
}