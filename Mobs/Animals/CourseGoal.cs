using System;
using ConsolesForever.Entities.Ai.Control;
using ConsolesForever.Entities.Ai.Goals;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Levels;

namespace ArcAether.Mobs.Animals;

internal sealed class CourseGoal : Goal
{
    private const int MovementAndLook = 3;
    private const float NearestTurn = 32.0f;
    private const float Spread = 16.0f;

    private readonly Mob _mob;

    internal CourseGoal(Mob mob)
    {
        _mob = mob;
        SetRequiredControlFlags(MovementAndLook);
    }

    public override string GetName() => nameof(CourseGoal);

    public override bool CanUse()
    {
        MoveControl control = _mob.GetMoveControl();
        return !control.HasWanted() ||
               _mob.DistanceToSqr(control.WantedX, control.WantedY, control.WantedZ) < 1.0;
    }

    public override bool CanContinueToUse() => false;

    public override void Start() => _mob.GetMoveControl().SetWantedPosition(_mob.X + PickReach(),
        Math.Clamp(_mob.Y + Wander(), 0.0, Level.MaxBuildHeight), _mob.Z + PickReach(), 1.0);

    private float Wander() => (_mob.Random.NextFloat() * 2.0f - 1.0f) * Spread;

    private float PickReach()
    {
        float reach = Wander();
        return reach >= 0.0f ? reach + NearestTurn : reach - NearestTurn;
    }
}
