using System;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Goals;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Util.Math;

namespace ArcAether.Mobs.Monsters.Valkyries;

internal sealed class ValkyrieLungeGoal : Goal
{
    private const int MoveFlag = 1;
    private const int GlideTicks = 8;
    private const float Reach = 16.0f;
    private const double Dash = 0.3;
    private const double Dip = 0.1;
    private const double GlideSpeed = -0.05;

    private readonly Mob _mob;
    private readonly ValkyrieFlight _flight;
    private readonly double _pace;
    private readonly int _pause;
    private int _gliding;

    internal ValkyrieLungeGoal(Mob mob, ValkyrieFlight flight, double pace, int pause)
    {
        _mob = mob;
        _flight = flight;
        _pace = pace;
        _pause = pause;
        SetRequiredControlFlags(MoveFlag);
    }

    public override bool CanUse() => _flight.CanLunge;

    public override void Tick()
    {
        if (_mob.GetTarget() is not { } target)
            return;
        if (_flight.HasJustPeaked && _mob.DistanceTo(target) <= Reach)
            DashAt(target);
        if (_gliding > 0)
        {
            _gliding--;
            if (_mob.Yd < GlideSpeed)
            {
                _mob.Yd = GlideSpeed;
                _flight.IsGrounded = false;
            }
        }

        _mob.GetMoveControl().SetWantedPosition(target.X, target.Y, target.Z, _pace);
    }

    public override void Stop() => _flight.RestAfterLunge(_pause);

    public override string GetName() => nameof(ValkyrieLungeGoal);

    private void DashAt(Entity target)
    {
        _flight.ForgetPeak();
        double angle = Math.Atan2(target.X - _mob.X, target.Z - _mob.Z);
        _mob.Xd = Math.Sin(angle) * Dash;
        _mob.Yd -= Dip;
        _mob.Zd = Math.Cos(angle) * Dash;
        _mob.YRot = (float)-angle * Mth.RadToDeg;
        _gliding = GlideTicks;
    }
}
