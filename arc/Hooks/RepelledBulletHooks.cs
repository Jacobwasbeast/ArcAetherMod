using Arc;
using ArcAether.Accessories;
using ConsolesForever.Core;
using ConsolesForever.Entities.Projectiles;
using ConsolesForever.Levels;

namespace ArcAether.Hooks;

[Mixin(typeof(ShulkerBullet))]
public static class RepelledBulletHooks
{
    [WrapCall("Tick", "ShulkerBullet::OnHit")]
    public static bool Hitting(ShulkerBullet receiver, ref HitResult result) =>
        !Repulsion.Repels(receiver, receiver.Owner, result);
}
