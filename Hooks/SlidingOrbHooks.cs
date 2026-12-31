using Arc;
using ArcAether.Ground;
using ConsolesForever.Entities;

namespace ArcAether.Hooks;

[Mixin(typeof(ExperienceOrb))]
public static class SlidingOrbHooks
{
    [Inject("Tick", At.Return)]
    public static void Sliding(ExperienceOrb self, ref CallbackInfo ci) => SlickGround.Cap(self);
}
