using Arc;
using ArcAether.Accessories;
using ConsolesForever.Core;
using ConsolesForever.Entities.Projectiles;
using ConsolesForever.Levels;

namespace ArcAether.Hooks;

[Mixin(typeof(AbstractRotatedItemProjectile))]
public static class RepelledArrowHooks
{
    [WrapCall("Tick", "AbstractRotatedItemProjectile::OnHit")]
    public static bool Hitting(AbstractRotatedItemProjectile receiver, ref HitResult result, ref bool hasHit) =>
        !Repulsion.Repels(receiver, receiver.Owner, result);
}
