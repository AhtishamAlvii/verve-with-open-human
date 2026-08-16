using NAudio.CoreAudioApi;
using NAudio.Wave;

namespace VERVE.Desktop.Services.Audio;

public sealed class AudioService : IAudioService, IDisposable
{
    private WasapiCapture? _capture;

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
        if (!IsListening)
            return;

        IsListening = false;

        if (_capture != null)
        {
            _capture.DataAvailable -= OnDataAvailable;
            _capture.RecordingStopped -= OnRecordingStopped;

            _capture.StopRecording();
            _capture.Dispose();
            _capture = null;
        }

        AmplitudeChanged?.Invoke(this, 0f);
    }

    private void OnDataAvailable(
        object? sender,
        WaveInEventArgs e)
    {
        if (e.BytesRecorded == 0)
            return;

        float amplitude = CalculateAmplitude(
            e.Buffer,
            e.BytesRecorded,
            _capture?.WaveFormat);

        AmplitudeChanged?.Invoke(this, amplitude);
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

        int sampleCount = bytesRecorded / 4;

        if (sampleCount == 0)
            return 0f;

        double sum = 0;

        for (int i = 0; i < sampleCount; i++)
        {
            int offset = i * 4;

            float sample = BitConverter.ToSingle(
                buffer,
                offset);

            sum += sample * sample;
        }

        double rms = Math.Sqrt(sum / sampleCount);

        return (float)Math.Clamp(rms, 0.0, 1.0);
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