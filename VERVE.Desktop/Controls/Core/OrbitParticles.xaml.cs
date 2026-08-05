using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace VERVE.Desktop.Controls.Core
{
    public partial class OrbitParticles : UserControl
    {
        private readonly DispatcherTimer timer = new();
        private double angle;

        private readonly Ellipse[] particles;

        public OrbitParticles()
        {
            InitializeComponent();

            particles = new[]
            {
                P1, P2, P3, P4, P5, P6
            };

            Loaded += OrbitParticles_Loaded;
        }

        private void OrbitParticles_Loaded(object sender, RoutedEventArgs e)
        {
            timer.Interval = TimeSpan.FromMilliseconds(16);
            timer.Tick += Timer_Tick;
            timer.Start();
        }

        private void Timer_Tick(object? sender, EventArgs e)
        {
            angle += 1;

            double radius = 160;

            for (int i = 0; i < particles.Length; i++)
            {
                double a = (angle + i * 60) * Math.PI / 180;

                Canvas.SetLeft(
                    particles[i],
                    190 + radius * Math.Cos(a));

                Canvas.SetTop(
                    particles[i],
                    190 + radius * Math.Sin(a));
            }
        }
    }
}