using Arc;
using ArcAether.Accessories;
using ConsolesForever.Core;
using ConsolesForever.Entities.Projectiles;
using ConsolesForever.Levels;

namespace ArcAether.Hooks;

[Mixin(typeof(ThrowableProjectile))]
public static class RepelledThrowHooks
{
    [WrapCall("Tick", "ThrowableProjectile::OnHit")]
    public static bool Hitting(ThrowableProjectile receiver, ref HitResult result, ref bool hasHit) =>
        !Repulsion.Repels(receiver, receiver.Owner, result);
}
