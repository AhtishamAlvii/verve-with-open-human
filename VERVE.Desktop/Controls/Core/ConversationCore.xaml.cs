using System.ComponentModel;
using System.Windows.Controls;
using System.Windows.Media;
using VERVE.Desktop.Models;
using VERVE.Desktop.Services.Core;
using VERVE.Desktop.Services.Animation;

namespace VERVE.Desktop.Controls.Core;

public partial class ConversationCore : UserControl
{
    private CoreStateService? _state;
    private readonly AnimationService? _animation;

    private double _outerAngle;
    private double _innerAngle;

    // Constructor used by XAML Designer and WPF
    public ConversationCore()
    {
        InitializeComponent();
    }

    // Constructor used by Dependency Injection
    public ConversationCore(
    CoreStateService state,
    AnimationService animation) : this()
    {
        _state = state;
        _animation = animation;

        _state.PropertyChanged += StateChanged;

        _animation.Tick += OnAnimationTick;
        _animation.Start();

        UpdateState(_state.CurrentState);
    }

    private void StateChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (_state == null)
            return;

        if (e.PropertyName == nameof(CoreStateService.CurrentState))
        {
            Dispatcher.Invoke(() =>
            {
                UpdateState(_state.CurrentState);
            });
        }
    }

    private void UpdateState(CoreState state)
    {
        switch (state)
        {
            case CoreState.Idle:
                OuterRing.Stroke = Brushes.DeepSkyBlue;
                InnerRing.Stroke = Brushes.Cyan;
                break;

            case CoreState.Listening:
                OuterRing.Stroke = Brushes.Cyan;
                InnerRing.Stroke = Brushes.White;
                break;

            case CoreState.Thinking:
                OuterRing.Stroke = Brushes.MediumPurple;
                InnerRing.Stroke = Brushes.Violet;
                break;

            case CoreState.Speaking:
                OuterRing.Stroke = Brushes.LimeGreen;
                InnerRing.Stroke = Brushes.SpringGreen;
                break;

            case CoreState.Working:
                OuterRing.Stroke = Brushes.Gold;
                InnerRing.Stroke = Brushes.Khaki;
                break;

            case CoreState.Error:
                OuterRing.Stroke = Brushes.Red;
                InnerRing.Stroke = Brushes.OrangeRed;
                break;

            case CoreState.Muted:
                OuterRing.Stroke = Brushes.Gray;
                InnerRing.Stroke = Brushes.DarkGray;
                break;
        }
    }
    private void OnAnimationTick(double angle)
    {
        Dispatcher.Invoke(() =>
        {
            _outerAngle += 0.6;
            _innerAngle -= 0.35;

            if (_outerAngle >= 360)
                _outerAngle = 0;

            if (_innerAngle <= -360)
                _innerAngle = 0;

            OuterRingRotate.Angle = _outerAngle;
            InnerRingRotate.Angle = _innerAngle;
        });
    }
}