using Arc;
using ArcAether.Weapons;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Projectiles;
using ConsolesForever.Items.Combat;

namespace ArcAether.Hooks;

[Mixin(typeof(BowItem))]
public static class PhoenixBowHooks
{
    [WrapCall("FjReleaseUsingWithProjectile", "AbstractRotatedItemProjectile::ShootFromRotation")]
    public static bool Shooting(AbstractRotatedItemProjectile arrow, ref Entity shooter, ref float pitch,
        ref float yaw, ref float offset, ref float velocity, ref float inaccuracy)
    {
        PhoenixArrows.Light(arrow, shooter);
        return true;
    }
}
