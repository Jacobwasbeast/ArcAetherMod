using Arc;
using ArcAether.Ground;
using ConsolesForever.Entities;

namespace ArcAether.Hooks;

[Mixin(typeof(ItemEntity))]
public static class SlidingItemHooks
{
    [Inject("Tick", At.Return)]
    public static void Sliding(ItemEntity self, ref CallbackInfo ci) => SlickGround.Cap(self);
}
