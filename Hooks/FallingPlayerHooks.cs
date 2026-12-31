using Arc;
using ArcAether.Parachutes;
using ConsolesForever.Entities.Players;

namespace ArcAether.Hooks;

[Mixin(typeof(Player))]
public static class FallingPlayerHooks
{
    [Inject("Tick", At.Return)]
    public static void Ticking(Player self, ref CallbackInfo ci) => SpareParachutes.Tick(self);
}
