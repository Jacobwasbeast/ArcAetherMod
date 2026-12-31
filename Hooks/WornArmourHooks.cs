using Arc;
using ArcAether.Accessories;
using ArcAether.Armour;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;

namespace ArcAether.Hooks;

[Mixin(typeof(LivingEntity))]
public static class WornArmourHooks
{
    [Inject("Tick", At.Return)]
    public static void Ticking(LivingEntity self, ref CallbackInfo ci)
    {
        WornArmour.Tick(self);
        if (self is Player player)
            WornAccessories.Tick(player);
    }

    [Inject("JumpFromGround", At.Return)]
    public static void Jumping(LivingEntity self, ref CallbackInfo ci) => WornArmour.FindAbility(self).Jump(self);

    [Inject("CalculateFallDamage", At.Return)]
    public static void Landing(LivingEntity self, float fallDistance, float damageMultiplier, ref CallbackInfo ci,
        ref int result)
    {
        if (WornArmour.FindAbility(self).StopsFallDamage)
            result = 0;
    }
}
