using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Projectiles;
using ConsolesForever.Levels;

namespace ArcAether.Weapons;

public sealed class ThrownKnife : ThrowableProjectile
{
    public ThrownKnife(Level level) : base(level) => FjDerivedCtorCalls();

    internal ThrownKnife(Level level, LivingEntity owner) : base(level, owner) => FjDerivedCtorCalls();

    public override ulong GetType() => AetherWeapons.KnifeType.GetGameType();

    public override bool OnHit(HitResult result)
    {
        if (Level.IsClientSide)
            return true;
        SummonedLightning.Strike(this, GetOwner());
        Remove();
        return true;
    }
}
