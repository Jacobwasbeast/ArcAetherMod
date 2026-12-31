using ConsolesForever.Entities.Ai.Goals.Targeting;
using ConsolesForever.Entities.Mobs;

namespace ArcAether.Mobs.Monsters.Zephyrs;

internal sealed class FloatHuntGoal : MobNearestPlayerTargetGoal
{
    private const int LookOdds = 10;

    internal FloatHuntGoal(Mob mob) : base(mob)
    {
    }

    public override bool CanUse()
    {
        if (Mob.GetRandom().NextInt(LookOdds) != 0)
            return false;
        double sight = GetFollowDistance();
        Target = Mob.Level.GetNearestAttackablePlayer(Mob.X, Mob.Y + Mob.GetEyeHeight(), Mob.Z, sight, sight, null,
            null);
        return Target != null && Mob.CanSee(Target);
    }
}
