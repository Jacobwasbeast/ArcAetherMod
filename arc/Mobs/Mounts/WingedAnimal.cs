using ArcAether.Mobs.Goals;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Pathfinding;
using ConsolesForever.Levels;

namespace ArcAether.Mobs.Mounts;

public abstract class WingedAnimal : SaddledAnimal
{
    private const double MostFall = -0.1;
    private const int Glide = 14;
    private const float DriftShare = 0.3185f;

    protected WingedAnimal(Level level) : base(level)
    {
    }

    internal WingBeat Wings { get; } = new();

    protected override bool CanLeap => true;

    protected override float DriftSpeed =>
        !OnGround && GetPassengers().Count == 0 ? GetSpeed() * DriftShare : base.DriftSpeed;

    public override PathNavigation CreateNavigation(Level level) => new FallNavigation(this, level);

    public override int GetMaxFallDistance() => OnGround ? base.GetMaxFallDistance() : Glide;

    public override void Tick()
    {
        base.Tick();
        if (Yd < MostFall && !IsSinking)
        {
            Yd = MostFall;
            HasImpulse = true;
            if (!Level.IsClientSide)
                SetGrounded(false);
        }

        if (Rider != null)
            SoftenFall();
        if (Level.IsClientSide)
            Wings.Tick(IsGrounded);
    }
}
