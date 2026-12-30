using ArcAether.Mobs.Goals;
using ConsolesForever.Entities.Ai.Pathfinding;
using ConsolesForever.Levels;

namespace ArcAether.Mobs.Mounts;

public abstract class GlidingAnimal : SaddledAnimal
{
    private const double MostFall = -0.1;
    private const int Glide = 14;

    protected GlidingAnimal(Level level) : base(level)
    {
    }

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
    }
}
