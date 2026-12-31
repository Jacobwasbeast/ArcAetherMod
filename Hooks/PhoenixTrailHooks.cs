using Arc;
using ArcAether.Weapons;
using ConsolesForever.Entities.Projectiles;

namespace ArcAether.Hooks;

[Mixin(typeof(AbstractRotatedItemProjectile))]
public static class PhoenixTrailHooks
{
    [Inject("Tick", At.Head)]
    public static void Flying(AbstractRotatedItemProjectile self, ref CallbackInfo ci) => PhoenixArrows.Trail(self);
}
