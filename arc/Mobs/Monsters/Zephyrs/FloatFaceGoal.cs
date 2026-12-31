using System;
using ConsolesForever.Entities.Ai.Goals;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Util.Math;

namespace ArcAether.Mobs.Monsters.Zephyrs;

internal sealed class FloatFaceGoal : Goal
{
    private const double Sight = 64.0;

    private readonly Mob _mob;

    internal FloatFaceGoal(Mob mob)
    {
        _mob = mob;
        SetRequiredControlFlags(2);
    }

    public override string GetName() => "FloatFace";

    public override bool CanUse() => true;

    public override void Tick()
    {
        if (_mob.GetTarget() is not { } target)
            Face(_mob.Xd, _mob.Zd);
        else if (target.DistanceToSqr(_mob) < Sight * Sight)
            Face(target.X - _mob.X, target.Z - _mob.Z);
    }

    private void Face(double x, double z)
    {
        _mob.YRot = -(float)Math.Atan2(x, z) * Mth.RadToDeg;
        _mob.YBodyRot = _mob.YRot;
    }
}
