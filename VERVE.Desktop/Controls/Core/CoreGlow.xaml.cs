using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using VERVE.Desktop.Services.Animation;

namespace VERVE.Desktop.Controls.Core;

public partial class CoreGlow : UserControl
{
    private CoreAnimationService? _coreAnimation;
    private readonly GlowAnimator _fallbackGlow = new();

    public CoreGlow()
    {
        InitializeComponent();

        Loaded += CoreGlow_Loaded;
        Unloaded += CoreGlow_Unloaded;
    }

    private void CoreGlow_Loaded(object sender, RoutedEventArgs e)
    {
        // Try to obtain the shared animation service from the application's DI container.
        _coreAnimation = App.Host?
            .Services
            .GetService(typeof(CoreAnimationService))
            as CoreAnimationService;

        CompositionTarget.Rendering += OnRendering;
    }

    private void CoreGlow_Unloaded(object sender, RoutedEventArgs e)
    {
        CompositionTarget.Rendering -= OnRendering;
    }

    private void OnRendering(object? sender, EventArgs e)
    {
        GlowAnimator glow;

        if (_coreAnimation != null)
        {
            glow = _coreAnimation.Glow;
        }
        else
        {
            _fallbackGlow.Update();
            glow = _fallbackGlow;
        }

        double scale = glow.Scale;
        double opacity = glow.Opacity;

        OuterGlowScale.ScaleX = scale;
        OuterGlowScale.ScaleY = scale;

        MiddleGlowScale.ScaleX = scale;
        MiddleGlowScale.ScaleY = scale;

        CoreGlowScale.ScaleX = scale;
        CoreGlowScale.ScaleY = scale;

        OuterGlow.Opacity = opacity * 0.45;
        MiddleGlow.Opacity = opacity * 0.75;
        CoreGlowEllipse.Opacity = opacity;
    }
}