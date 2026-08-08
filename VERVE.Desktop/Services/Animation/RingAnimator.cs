namespace VERVE.Desktop.Services.Animation;

public sealed class RingAnimator
{
    public double OuterAngle { get; private set; }

    public double InnerAngle { get; private set; }

    public double OuterSpeed { get; set; } = 0.60;

    public double InnerSpeed { get; set; } = -0.35;

    public void Update()
    {
        OuterAngle += OuterSpeed;
        InnerAngle += InnerSpeed;

        if (OuterAngle >= 360)
            OuterAngle -= 360;

        if (OuterAngle < 0)
            OuterAngle += 360;

        if (InnerAngle >= 360)
            InnerAngle -= 360;

        if (InnerAngle < 0)
            InnerAngle += 360;
    }

    public void Reset()
    {
        OuterAngle = 0;
        InnerAngle = 0;
    }

    public void SetSpeed(double outer, double inner)
    {
        OuterSpeed = outer;
        InnerSpeed = inner;
    }
}