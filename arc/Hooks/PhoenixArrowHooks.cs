using Arc;
using ArcAether.Weapons;
using ConsolesForever.Core;
using ConsolesForever.Entities.Projectiles;

namespace ArcAether.Hooks;

[Mixin(typeof(Arrow))]
public static class PhoenixArrowHooks
{
    [Inject("OnHitEntity", At.Head)]
    public static void Hitting(Arrow self, HitResult result, ref CallbackInfo ci) =>
        PhoenixArrows.Hit(self, result.Entity);
}
