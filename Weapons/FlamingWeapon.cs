using ConsolesForever.Entities;
using ConsolesForever.Items.Enchantments;

namespace ArcAether.Weapons;

internal sealed class FlamingWeapon : WeaponAbility
{
    private const int BurnSeconds = 30;
    private const int SecondsPerFireAspect = 4;

    internal override void AfterDamage(LivingEntity target, LivingEntity attacker) =>
        target.SetSecondsOnFire(BurnSeconds + EnchantmentHelper.GetFireAspect(attacker) * SecondsPerFireAspect);
}
