using CommunityToolkit.Mvvm.ComponentModel;
using System.Windows.Media;
using VERVE.Desktop.Models;
using VERVE.Desktop.Services.Animation;
using VERVE.Desktop.Services.Core;

namespace VERVE.Desktop.ViewModels;

public partial class ConversationCoreViewModel : BaseViewModel
{
    private readonly CoreStateService _core;
    private readonly AnimationService _animation;
    private readonly RingAnimator _ringAnimator = new();

    public ConversationCoreViewModel(
        CoreStateService core,
        AnimationService animation)
    {
        _core = core;
        _animation = animation;

        Status = "Ready";

        OuterBrush = Brushes.DeepSkyBlue;
        InnerBrush = Brushes.Cyan;

        _core.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(CoreStateService.CurrentState))
            {
                UpdateState(_core.CurrentState);
            }
        };

        _animation.Tick += OnAnimationTick;
        _animation.Start();

        UpdateState(_core.CurrentState);
    }

    // ------------------------
    // Rotation
    // ------------------------

    [ObservableProperty]
    private double outerRotation;

    [ObservableProperty]
    private double innerRotation;

    // ------------------------
    // Appearance
    // ------------------------

    [ObservableProperty]
    private Brush outerBrush = Brushes.DeepSkyBlue;

    [ObservableProperty]
    private Brush innerBrush = Brushes.Cyan;

    [ObservableProperty]
    private string status = "Ready";

    [ObservableProperty]
    private bool isMuted;

    [ObservableProperty]
    private double amplitude;

    private void OnAnimationTick(double _)
    {
        _ringAnimator.Update();

        OuterRotation = _ringAnimator.OuterAngle;
        InnerRotation = _ringAnimator.InnerAngle;
    }

    private void UpdateState(CoreState state)
    {
        switch (state)
        {
            case CoreState.Idle:
                Status = "Ready";
                OuterBrush = Brushes.DeepSkyBlue;
                InnerBrush = Brushes.Cyan;
                _ringAnimator.SetSpeed(0.60, -0.35);
                break;

            case CoreState.Listening:
                Status = "Listening...";
                OuterBrush = Brushes.Cyan;
                InnerBrush = Brushes.White;
                _ringAnimator.SetSpeed(1.20, -0.80);
                break;

            case CoreState.Thinking:
                Status = "Thinking...";
                OuterBrush = Brushes.MediumPurple;
                InnerBrush = Brushes.Violet;
                _ringAnimator.SetSpeed(2.20, -1.60);
                break;

            case CoreState.Speaking:
                Status = "Speaking...";
                OuterBrush = Brushes.LimeGreen;
                InnerBrush = Brushes.SpringGreen;
                _ringAnimator.SetSpeed(1.50, -1.00);
                break;

            case CoreState.Working:
                Status = "Working...";
                OuterBrush = Brushes.Gold;
                InnerBrush = Brushes.Khaki;
                _ringAnimator.SetSpeed(3.00, -2.20);
                break;

            case CoreState.Error:
                Status = "Error";
                OuterBrush = Brushes.Red;
                InnerBrush = Brushes.OrangeRed;
                _ringAnimator.SetSpeed(4.00, -3.00);
                break;

            case CoreState.Muted:
                Status = "Muted";
                OuterBrush = Brushes.Gray;
                InnerBrush = Brushes.DarkGray;
                _ringAnimator.SetSpeed(0.15, -0.10);
                break;
        }
    }
}