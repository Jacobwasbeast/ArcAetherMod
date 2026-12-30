using ConsolesForever.Levels;

namespace ArcAether.Mobs.Mounts;

public abstract class WingedAnimal : GlidingAnimal
{
    private const float DriftShare = 0.3185f;

    protected WingedAnimal(Level level) : base(level)
    {
    }

    internal WingBeat Wings { get; } = new();

    protected override bool CanLeap => true;

    protected override float DriftSpeed =>
        !OnGround && GetPassengers().Count == 0 ? GetSpeed() * DriftShare : base.DriftSpeed;

    public override void Tick()
    {
        base.Tick();
        if (Level.IsClientSide)
            Wings.Tick(IsGrounded);
    }
}
