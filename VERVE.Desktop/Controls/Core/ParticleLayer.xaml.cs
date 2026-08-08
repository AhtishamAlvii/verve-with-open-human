using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using VERVE.Desktop.Services.Animation;

namespace VERVE.Desktop.Controls.Core;

public partial class ParticleLayer : UserControl
{
    private readonly ParticleEngine _particleEngine;
    private readonly Random _random = new();

    private const double CenterX = 280;
    private const double CenterY = 280;

    public ParticleLayer()
    {
        InitializeComponent();

        _particleEngine = new ParticleEngine();

        Loaded += ParticleLayer_Loaded;
        Unloaded += ParticleLayer_Unloaded;
    }

    private void ParticleLayer_Loaded(object sender, RoutedEventArgs e)
    {
        _particleEngine.Initialize(100);

        CreateParticles();

        CompositionTarget.Rendering += OnRendering;
    }

    private void ParticleLayer_Unloaded(object sender, RoutedEventArgs e)
    {
        CompositionTarget.Rendering -= OnRendering;
    }

    private void CreateParticles()
    {
        ParticleCanvas.Children.Clear();

        foreach (var particle in _particleEngine.Particles)
        {
            var ellipse = new Ellipse
            {
                Width = particle.Size,
                Height = particle.Size,
                Fill = CreateParticleBrush(particle.Size),
                Opacity = 0.45 + (_random.NextDouble() * 0.55)
            };

            ParticleCanvas.Children.Add(ellipse);
        }
    }

    private Brush CreateParticleBrush(double size)
    {
        if (size >= 4)
            return new SolidColorBrush(Color.FromRgb(127, 228, 255));

        if (size >= 3)
            return new SolidColorBrush(Color.FromRgb(111, 215, 255));

        return new SolidColorBrush(Color.FromRgb(159, 239, 255));
    }

    private void OnRendering(object? sender, EventArgs e)
    {
        _particleEngine.Update();

        for (int i = 0; i < _particleEngine.Particles.Count; i++)
        {
            var particle = _particleEngine.Particles[i];

            double radians = particle.Angle * Math.PI / 180.0;

            double x = CenterX
                       + Math.Cos(radians) * particle.Radius
                       - particle.Size / 2;

            double y = CenterY
                       + Math.Sin(radians) * particle.Radius
                       - particle.Size / 2;

            Canvas.SetLeft(
                ParticleCanvas.Children[i],
                x);

            Canvas.SetTop(
                ParticleCanvas.Children[i],
                y);
        }
    }
}