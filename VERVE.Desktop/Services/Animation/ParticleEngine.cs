using System;
using System.Collections.Generic;

namespace VERVE.Desktop.Services.Animation;

public sealed class ParticleEngine
{
    private readonly Random _random = new();

    public List<Particle> Particles { get; } = new();

    public void Initialize(int count)
    {
        Particles.Clear();

        for (int i = 0; i < count; i++)
        {
            Particles.Add(new Particle
            {
                Angle = _random.NextDouble() * 360.0,

                Radius = 175.0
                         + _random.NextDouble() * 100.0,

                Speed = 0.15
                        + _random.NextDouble() * 0.85,

                Size = 2.0
                        + _random.NextDouble() * 3.5
            });
        }
    }

    public void Update()
    {
        foreach (var particle in Particles)
        {
            particle.Angle += particle.Speed;

            if (particle.Angle >= 360.0)
                particle.Angle -= 360.0;
        }
    }
}

public sealed class Particle
{
    public double Angle { get; set; }

    public double Radius { get; set; }

    public double Speed { get; set; }

    public double Size { get; set; }
}