using VERVE.Desktop.Models;

namespace VERVE.Desktop.Services.Animation;

public sealed class CoreAnimationService
{
    public RingAnimator Rings { get; }
    public ParticleEngine Particles { get; }
    public GlowAnimator Glow { get; }

    public CoreAnimationService()
    {
        Rings = new RingAnimator();
        Particles = new ParticleEngine();
        Glow = new GlowAnimator();

        Particles.Initialize(100);
    }

    public void Update()
    {
        Rings.Update();
        Particles.Update();
        Glow.Update();
    }

    public void ApplyState(CoreState state)
    {
        switch (state)
        {
            case CoreState.Idle:
                SetAnimation(
                    ringSpeed: 0.60,
                    particleSpeed: 0.35,
                    glowIntensity: 0.75,
                    glowSpeed: 0.025);
                break;

            case CoreState.Listening:
                SetAnimation(
                    ringSpeed: 1.20,
                    particleSpeed: 0.75,
                    glowIntensity: 1.15,
                    glowSpeed: 0.045);
                break;

            case CoreState.Thinking:
                SetAnimation(
                    ringSpeed: 2.20,
                    particleSpeed: 1.10,
                    glowIntensity: 1.35,
                    glowSpeed: 0.065);
                break;

            case CoreState.Speaking:
                SetAnimation(
                    ringSpeed: 1.50,
                    particleSpeed: 0.90,
                    glowIntensity: 1.50,
                    glowSpeed: 0.080);
                break;

            case CoreState.Working:
                SetAnimation(
                    ringSpeed: 3.00,
                    particleSpeed: 1.40,
                    glowIntensity: 1.70,
                    glowSpeed: 0.090);
                break;

            case CoreState.Error:
                SetAnimation(
                    ringSpeed: 4.00,
                    particleSpeed: 1.80,
                    glowIntensity: 2.00,
                    glowSpeed: 0.120);
                break;

            case CoreState.Muted:
                SetAnimation(
                    ringSpeed: 0.15,
                    particleSpeed: 0.10,
                    glowIntensity: 0.25,
                    glowSpeed: 0.015);
                break;
        }
    }

    private void SetAnimation(
        double ringSpeed,
        double particleSpeed,
        double glowIntensity,
        double glowSpeed)
    {
        Rings.SetSpeed(
            ringSpeed,
            -ringSpeed * 0.58);

        foreach (var particle in Particles.Particles)
        {
            particle.Speed =
                particleSpeed *
                (0.5 + particle.Radius / 300.0);
        }

        Glow.SetIntensity(glowIntensity);
        Glow.SetSpeed(glowSpeed);
    }

    public void Reset()
    {
        Rings.Reset();
        Glow.Reset();

        Particles.Initialize(100);
    }
}