using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Animation;
using System.Windows.Shapes;

namespace VERVE.Desktop.Controls.Core
{
    public partial class Waveform : UserControl
    {
        private readonly Random random = new();

        public Waveform()
        {
            InitializeComponent();

            Loaded += Waveform_Loaded;
        }

        private void Waveform_Loaded(object sender, RoutedEventArgs e)
        {
            Animate(B1);
            Animate(B2);
            Animate(B3);
            Animate(B4);
            Animate(B5);
            Animate(B6);
            Animate(B7);
        }

        private void Animate(Rectangle bar)
        {
            DoubleAnimation animation = new()
            {
                From = 10,
                To = random.Next(20, 60),
                Duration = TimeSpan.FromMilliseconds(random.Next(250, 550)),
                AutoReverse = true,
                RepeatBehavior = RepeatBehavior.Forever
            };

            bar.BeginAnimation(HeightProperty, animation);
        }
    }
}