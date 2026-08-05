using System.ComponentModel;
using System.Windows.Controls;
using System.Windows.Media;
using VERVE.Desktop.Models;
using VERVE.Desktop.Services.Core;

namespace VERVE.Desktop.Controls.Core;

public partial class ConversationCore : UserControl
{
    private CoreStateService? _state;

    // Constructor used by XAML Designer and WPF
    public ConversationCore()
    {
        InitializeComponent();
    }

    // Constructor used by Dependency Injection
    public ConversationCore(CoreStateService state) : this()
    {
        _state = state;

        _state.PropertyChanged += StateChanged;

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
}