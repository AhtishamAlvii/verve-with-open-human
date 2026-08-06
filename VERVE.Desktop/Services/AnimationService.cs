using System;
using System.Windows.Threading;

namespace VERVE.Desktop.Services.Animation;

public class AnimationService
{
    private readonly DispatcherTimer _timer;

    public event Action<double>? Tick;

    private double _angle;

    public AnimationService()
    {
        _timer = new DispatcherTimer
        {
            Interval = TimeSpan.FromMilliseconds(16) // ~60 FPS
        };

        _timer.Tick += (_, _) =>
        {
            _angle += 0.6;

            if (_angle >= 360)
                _angle = 0;

            Tick?.Invoke(_angle);
        };
    }

    public void Start()
    {
        if (!_timer.IsEnabled)
            _timer.Start();
    }

    public void Stop()
    {
        if (_timer.IsEnabled)
            _timer.Stop();
    }
}