using Arc;
using ArcAether.Weapons;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Damage;

namespace ArcAether.Hooks;

[Mixin(typeof(LivingEntity))]
public static class WeaponDamageHooks
{
    [Inject("GetDamageAfterMagicAbsorb", At.Return)]
    public static void Hurting(LivingEntity self, DamageSource source, float damage, ref CallbackInfo ci,
        ref float result) => result += WeaponStrikes.GetExtraDamage(self, source);
}
