using Arc;
using ArcAether.Accessories;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;

namespace ArcAether.Hooks;

[Mixin(typeof(Player))]
public static class GlovePunchHooks
{
    [Inject("Attack", At.Invoke, Target = "LivingEntity::SetLastHurtMob", After = true)]
    public static void Punching(Player self, Entity entity, ref CallbackInfo ci)
    {
        if (entity is LivingEntity)
            PunchGloves.Wear(self);
    }
}
