namespace VERVE.Desktop.Services.Animation;

public sealed class GlowAnimator
{
    private double _phase;

    public double Opacity { get; private set; } = 0.35;

    public double Scale { get; private set; } = 1.0;

    public double Speed { get; set; } = 0.04;

    public double Intensity { get; set; } = 1.0;

    public void Update()
    {
        _phase += Speed;

        if (_phase >= Math.PI * 2)
            _phase -= Math.PI * 2;

        // Smooth breathing wave between 0 and 1
        double wave = (Math.Sin(_phase) + 1.0) / 2.0;

        Opacity = 0.20 + (wave * 0.35 * Intensity);

        Scale = 0.96 + (wave * 0.08 * Intensity);
    }

    public void SetIntensity(double intensity)
    {
        Intensity = Math.Clamp(intensity, 0.0, 2.0);
    }

    public void SetSpeed(double speed)
    {
        Speed = Math.Max(0.001, speed);
    }

    public void Reset()
    {
        _phase = 0;
        Opacity = 0.35;
        Scale = 1.0;
    }
}