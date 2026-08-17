using NAudio.CoreAudioApi;
using NAudio.Wave;
using NAudio.Wave.SampleProviders;
using System.IO;

namespace VERVE.Desktop.Services.Audio;

public sealed class AudioService : IAudioService, IDisposable
{
    private WasapiCapture? _capture;
    private MemoryStream? _captureStream;
    private WaveFileWriter? _waveWriter;

    private readonly object _captureLock = new();

    public bool IsListening { get; private set; }

    public event EventHandler<float>? AmplitudeChanged;

    public void StartListening()
    {
        if (IsListening)
            return;

        _capture = new WasapiCapture();

        _capture.DataAvailable += OnDataAvailable;
        _capture.RecordingStopped += OnRecordingStopped;

        _capture.StartRecording();

        IsListening = true;
    }

    public void StopListening()
    {
        if (!IsListening && _capture == null)
            return;

        IsListening = false;

        if (_capture != null)
        {
            _capture.DataAvailable -= OnDataAvailable;
            _capture.RecordingStopped -= OnRecordingStopped;

            try
            {
                _capture.StopRecording();
            }
            catch
            {
                // Ignore shutdown errors.
            }

            _capture.Dispose();
            _capture = null;
        }

        lock (_captureLock)
        {
            _waveWriter?.Dispose();
            _waveWriter = null;
        }

        AmplitudeChanged?.Invoke(this, 0f);
    }

    public async Task<Stream> CaptureUtteranceAsync(
    TimeSpan maximumDuration,
    CancellationToken cancellationToken = default)
    {
        if (maximumDuration <= TimeSpan.Zero)
            throw new ArgumentOutOfRangeException(
                nameof(maximumDuration));

        if (IsListening)
            throw new InvalidOperationException(
                "Audio capture is already active.");

        var tempInput = Path.Combine(
            Path.GetTempPath(),
            $"verve-capture-{Guid.NewGuid():N}.wav");

        var completed = new TaskCompletionSource(
            TaskCreationOptions.RunContinuationsAsynchronously);

        WasapiCapture? capture = null;

        try
        {
            capture = new WasapiCapture();

            var waveFormat = capture.WaveFormat;

            using (var fileStream =
                new FileStream(
                    tempInput,
                    FileMode.Create,
                    FileAccess.Write,
                    FileShare.Read))
            using (var writer =
                new WaveFileWriter(
                    fileStream,
                    waveFormat))
            {
                capture.DataAvailable += OnSpeechDataAvailable;
                capture.RecordingStopped += OnSpeechRecordingStopped;

                void OnSpeechDataAvailable(
                    object? sender,
                    WaveInEventArgs e)
                {
                    if (e.BytesRecorded == 0)
                        return;

                    writer.Write(
                        e.Buffer,
                        0,
                        e.BytesRecorded);

                    writer.Flush();

                    var amplitude =
                        CalculateAmplitude(
                            e.Buffer,
                            e.BytesRecorded,
                            waveFormat);

                    AmplitudeChanged?.Invoke(
                        this,
                        amplitude);
                }

                void OnSpeechRecordingStopped(
                    object? sender,
                    StoppedEventArgs e)
                {
                    completed.TrySetResult();
                }

                IsListening = true;

                capture.StartRecording();

                try
                {
                    await Task.Delay(
                        maximumDuration,
                        cancellationToken);
                }
                catch (OperationCanceledException)
                {
                    // Cancellation ends the current utterance.
                }

                IsListening = false;

                try
                {
                    capture.StopRecording();
                }
                catch
                {
                    // Ignore shutdown errors.
                }

                capture.DataAvailable -=
                    OnSpeechDataAvailable;

                capture.RecordingStopped -=
                    OnSpeechRecordingStopped;
            }

            return await ConvertToWhisperFormatFromFileAsync(
                tempInput,
                cancellationToken);
        }
        finally
        {
            IsListening = false;

            try
            {
                capture?.Dispose();
            }
            catch
            {
                // Ignore cleanup failures.
            }

            AmplitudeChanged?.Invoke(
                this,
                0f);

            try
            {
                if (File.Exists(tempInput))
                    File.Delete(tempInput);
            }
            catch
            {
                // Ignore cleanup failures.
            }
        }
    }

    private void CaptureForSpeech(
        byte[] buffer,
        int bytesRecorded)
    {
        if (bytesRecorded == 0)
            return;

        var format = _capture?.WaveFormat;

        if (format == null)
            return;

        lock (_captureLock)
        {
            if (_captureStream == null)
                return;

            _waveWriter ??= new WaveFileWriter(
                _captureStream,
                format);

            _waveWriter.Write(
                buffer,
                0,
                bytesRecorded);

            _waveWriter.Flush();
        }

        var amplitude = CalculateAmplitude(
            buffer,
            bytesRecorded,
            format);

        AmplitudeChanged?.Invoke(
            this,
            amplitude);
    }

    private void OnDataAvailable(
        object? sender,
        WaveInEventArgs e)
    {
        if (e.BytesRecorded == 0)
            return;

        var amplitude = CalculateAmplitude(
            e.Buffer,
            e.BytesRecorded,
            _capture?.WaveFormat);

        AmplitudeChanged?.Invoke(
            this,
            amplitude);
    }

    private static float CalculateAmplitude(
        byte[] buffer,
        int bytesRecorded,
        WaveFormat? format)
    {
        if (format == null)
            return 0f;

        if (format.BitsPerSample != 32)
            return 0f;

        if (format.Encoding != WaveFormatEncoding.IeeeFloat)
            return 0f;

        var sampleCount = bytesRecorded / 4;

        if (sampleCount == 0)
            return 0f;

        double sum = 0;

        for (var i = 0; i < sampleCount; i++)
        {
            var offset = i * 4;

            var sample = BitConverter.ToSingle(
                buffer,
                offset);

            sum += sample * sample;
        }

        var rms = Math.Sqrt(
            sum / sampleCount);

        return (float)Math.Clamp(
            rms,
            0.0,
            1.0);
    }

    private static async Task<Stream> ConvertToWhisperFormatFromFileAsync(
    string inputFile,
    CancellationToken cancellationToken)
    {
        var outputFile = Path.Combine(
            Path.GetTempPath(),
            $"verve-whisper-{Guid.NewGuid():N}.wav");

        try
        {
            using (var reader =
                new AudioFileReader(inputFile))
            {
                var sampleProvider =
                    reader.ToSampleProvider();

                var monoProvider =
                    reader.WaveFormat.Channels == 1
                        ? sampleProvider
                        : sampleProvider.ToMono();

                var resampler =
                    new WdlResamplingSampleProvider(
                        monoProvider,
                        16000);

                WaveFileWriter.CreateWaveFile(
                    outputFile,
                    resampler.ToWaveProvider16());
            }

            var result = new MemoryStream();

            await using (var outputStream =
                new FileStream(
                    outputFile,
                    FileMode.Open,
                    FileAccess.Read,
                    FileShare.Read))
            {
                await outputStream.CopyToAsync(
                    result,
                    cancellationToken);
            }

            result.Position = 0;

            return result;
        }
        finally
        {
            try
            {
                if (File.Exists(outputFile))
                    File.Delete(outputFile);
            }
            catch
            {
                // Ignore cleanup failures.
            }
        }
    }

    private void OnRecordingStopped(
        object? sender,
        StoppedEventArgs e)
    {
        IsListening = false;
    }

    public void Dispose()
    {
        StopListening();
    }
}