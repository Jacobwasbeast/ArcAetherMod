using Arc;
using ArcAether.Accessories;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Brain;
using ConsolesForever.Entities.Players;

namespace ArcAether.Hooks;

[Mixin(typeof(BehaviorUtils))]
public static class CloakSightHooks
{
    [Inject("GetVisibilityPercent", At.Return)]
    public static void Looking(LivingEntity target, Entity looker, ref CallbackInfo ci, ref double result)
    {
        if (target is not Player player || !InvisibilityCloak.Hides(player))
            return;
        if (InvisibilityCloak.HidesFrom(player, looker))
            result = 0.0;
        else if (InvisibilityCloak.IsRevealed(player))
            result = 1.0;
    }
}
