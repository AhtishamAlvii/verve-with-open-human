using System;
using System.Windows.Controls;
using System.Windows.Threading;

namespace VERVE.Desktop.Controls.Core;

public partial class Waveform : UserControl
{
    private readonly DispatcherTimer _timer = new();
    private readonly Random _random = new();

    public Waveform()
    {
        InitializeComponent();

        _timer.Interval = TimeSpan.FromMilliseconds(120);
        _timer.Tick += Timer_Tick;
        _timer.Start();
    }

    private void Timer_Tick(object? sender, EventArgs e)
    {
        Animate(B1);
        Animate(B2);
        Animate(B3);
        Animate(B4);
        Animate(B5);
        Animate(B6);
        Animate(B7);
    }

    private void Animate(System.Windows.Shapes.Rectangle bar)
    {
        bar.Height = _random.Next(12, 60);
    }
}