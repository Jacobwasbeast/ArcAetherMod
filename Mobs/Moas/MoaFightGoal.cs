using ConsolesForever.Entities.Ai.Goals.Combat;

namespace ArcAether.Mobs.Moas;

internal sealed class MoaFightGoal : MeleeAttackGoal
{
    private readonly Moa _moa;
    private readonly double _speed;

    internal MoaFightGoal(Moa moa, double speed) : base(moa, speed, true)
    {
        _moa = moa;
        _speed = speed;
    }

    public override bool CanUse()
    {
        if (base.CanUse())
            return true;
        if (_moa.GetTarget() is { } target)
            _moa.GetMoveControl().SetWantedPosition(target.X, target.Y, target.Z, _speed);
        return false;
    }
}
