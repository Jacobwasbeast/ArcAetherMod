using Arc;
using ArcAether.Mobs;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Projectiles;

namespace ArcAether.Hooks;

[Mixin(typeof(FishingHook))]
public static class FishingHookHooks
{
    [Inject("CanBeHooked", At.Return)]
    public static void Catching(FishingHook self, Entity entity, ref CallbackInfo ci, ref bool result) =>
        result = result && !MobTag.Unhookable.Contains(entity);
}
