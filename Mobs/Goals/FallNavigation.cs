using System;
using ConsolesForever.Core;
using ConsolesForever.Entities.Ai.Pathfinding;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Levels;
using ConsolesForever.Util.Math;

namespace ArcAether.Mobs.Goals;

internal sealed class FallNavigation : GroundPathNavigation
{
    private const float WideMob = 0.75f;
    private const double BlockMiddle = 0.5;

    internal FallNavigation(Mob mob, Level level) : base(mob, level)
    {
    }

    public override bool CanUpdatePath() => true;

    public override void FollowThePath()
    {
        Vec3 pos = GetTempMobPos();
        float width = Mob.BbWidth;
        MaxDistanceToWaypoint = width > WideMob ? width / 2.0f : WideMob - width / 2.0f;
        BlockPos next = Path.GetNextNodePos();
        bool isReached = Math.Abs(Mob.X - next.X - BlockMiddle) <= MaxDistanceToWaypoint &&
                         Math.Abs(Mob.Z - next.Z - BlockMiddle) <= MaxDistanceToWaypoint &&
                         Math.Abs(Mob.Y - next.Y) < Mob.GetMaxFallDistance();
        if (isReached || (Mob.CanCutCorner(Path.GetNextNode().Type) && ShouldTargetNextNodeInDirection(pos)))
            Path.Advance();
        DoStuckDetection(pos);
    }
}
