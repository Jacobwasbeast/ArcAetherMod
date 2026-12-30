using ConsolesForever.Core;
using ConsolesForever.Entities.Ai;
using ConsolesForever.Entities.Ai.Goals.Movement;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Util.Math;

namespace ArcAether.Mobs.Goals;

internal sealed class FallStrollGoal : RandomStrollGoal
{
    private const float AnywhereChance = 0.001f;
    private const int SwimmingReach = 15;
    private const int FallingReach = 12;
    private const int WalkingReach = 10;

    internal FallStrollGoal(PathfinderMob mob, double speed) : base(mob, speed)
    {
    }

    internal FallStrollGoal(PathfinderMob mob, double speed, int interval) : base(mob, speed, interval)
    {
    }

    public override Vec3 GetPosition()
    {
        if (Mob.IsInWaterOrBubble())
            return Search(SwimmingReach) ?? base.GetPosition();
        if (!Mob.OnGround)
            return Search(FallingReach) ?? base.GetPosition();
        return Mob.GetRandom().NextFloat() >= AnywhereChance ? Search(WalkingReach) : base.GetPosition();
    }

    private Vec3 Search(int reach) => RandomPos.GetLandPos(Mob, reach, Mob.GetMaxFallDistance());
}
