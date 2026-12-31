using ConsolesForever.Entities.Ai.Control;
using ConsolesForever.Entities.Ai.Goals;
using ConsolesForever.Entities.Mobs;

namespace ArcAether.Mobs.Monsters.Zephyrs;

internal sealed class FloatAboutGoal : Goal
{
    private const float Reach = 16.0f;
    private const double Arrived = 1.0;
    private const double Lost = 3600.0;

    private readonly Mob _mob;

    internal FloatAboutGoal(Mob mob)
    {
        _mob = mob;
        SetRequiredControlFlags(1);
    }

    public override string GetName() => "FloatAbout";

    public override bool CanUse()
    {
        MoveControl control = _mob.GetMoveControl();
        if (!control.HasWanted())
            return true;
        double distance = _mob.DistanceToSqr(control.WantedX, control.WantedY, control.WantedZ);
        return distance is < Arrived or > Lost;
    }

    public override bool CanContinueToUse() => false;

    public override void Start() => _mob.GetMoveControl().SetWantedPosition(_mob.X + PickOffset(),
        _mob.Y + PickOffset(), _mob.Z + PickOffset(), 1.0);

    private float PickOffset() => (_mob.GetRandom().NextFloat() * 2.0f - 1.0f) * Reach;
}
