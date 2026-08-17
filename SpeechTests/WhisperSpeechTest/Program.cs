using Whisper.net;
using Whisper.net.Ggml;

const string modelFileName = "ggml-base.bin";
const string inputFileName = "test.wav";

Console.WriteLine("========================================");
Console.WriteLine(" VERVE WHISPER TRANSCRIPTION TEST");
Console.WriteLine("========================================");
Console.WriteLine();

if (!File.Exists(modelFileName))
{
    Console.WriteLine("Whisper model not found.");
    Console.WriteLine("Downloading...");
    Console.WriteLine();

    using var modelStream =
        await WhisperGgmlDownloader.Default
            .GetGgmlModelAsync(GgmlType.Base);

    using var modelWriter =
        File.OpenWrite(modelFileName);

    await modelStream.CopyToAsync(modelWriter);
}

if (!File.Exists(inputFileName))
{
    Console.WriteLine($"Missing {inputFileName}");
    return;
}

var fileInfo = new FileInfo(inputFileName);

Console.WriteLine($"Audio file: {inputFileName}");
Console.WriteLine($"Size: {fileInfo.Length:N0} bytes");
Console.WriteLine();

Console.WriteLine("Loading Whisper...");

using var factory =
    WhisperFactory.FromPath(modelFileName);

using var processor =
    factory
        .CreateBuilder()
        .WithLanguage("auto")
        .Build();

Console.WriteLine("Whisper ready.");
Console.WriteLine();
Console.WriteLine("Transcribing...");
Console.WriteLine();

using var audioStream =
    File.OpenRead(inputFileName);

await foreach (var result in processor.ProcessAsync(audioStream))
{
    Console.WriteLine(
        $"[{result.Start} -> {result.End}] {result.Text}");
}

Console.WriteLine();
Console.WriteLine("========================================");
Console.WriteLine(" COMPLETE");
Console.WriteLine("========================================");