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
    private readonly CoreAnimationService _coreAnimation;

    public ConversationCoreViewModel(
        CoreStateService core,
        AnimationService animation,
        CoreAnimationService coreAnimation)
    {
        _core = core;
        _animation = animation;
        _coreAnimation = coreAnimation;

        Status = "Ready";

        OuterBrush = Brushes.DeepSkyBlue;
        InnerBrush = Brushes.Cyan;

        _core.PropertyChanged += OnCoreStateChanged;

        _animation.Tick += OnAnimationTick;
        _animation.Start();

        UpdateState(_core.CurrentState);
        _coreAnimation.ApplyState(_core.CurrentState);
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

    // ------------------------
    // State
    // ------------------------

    private void OnCoreStateChanged(
        object? sender,
        System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName != nameof(CoreStateService.CurrentState))
            return;

        UpdateState(_core.CurrentState);
        _coreAnimation.ApplyState(_core.CurrentState);
    }

    // ------------------------
    // Animation
    // ------------------------

    private void OnAnimationTick(double _)
    {
        _coreAnimation.Update();

        OuterRotation = _coreAnimation.Rings.OuterAngle;
        InnerRotation = _coreAnimation.Rings.InnerAngle;
    }

    // ------------------------
    // Visual State
    // ------------------------

    private void UpdateState(CoreState state)
    {
        switch (state)
        {
            case CoreState.Idle:
                Status = "Ready";
                OuterBrush = Brushes.DeepSkyBlue;
                InnerBrush = Brushes.Cyan;
                break;

            case CoreState.Listening:
                Status = "Listening...";
                OuterBrush = Brushes.Cyan;
                InnerBrush = Brushes.White;
                break;

            case CoreState.Thinking:
                Status = "Thinking...";
                OuterBrush = Brushes.MediumPurple;
                InnerBrush = Brushes.Violet;
                break;

            case CoreState.Speaking:
                Status = "Speaking...";
                OuterBrush = Brushes.LimeGreen;
                InnerBrush = Brushes.SpringGreen;
                break;

            case CoreState.Working:
                Status = "Working...";
                OuterBrush = Brushes.Gold;
                InnerBrush = Brushes.Khaki;
                break;

            case CoreState.Error:
                Status = "Error";
                OuterBrush = Brushes.Red;
                InnerBrush = Brushes.OrangeRed;
                break;

            case CoreState.Muted:
                Status = "Muted";
                OuterBrush = Brushes.Gray;
                InnerBrush = Brushes.DarkGray;
                break;
        }
    }
}