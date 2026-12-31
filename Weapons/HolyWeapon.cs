using ConsolesForever.Entities;
using ConsolesForever.Items;
using ConsolesForever.Items.Enchantments;

namespace ArcAether.Weapons;

internal sealed class HolyWeapon : WeaponAbility
{
    private const float ExtraDamage = 8.25f;
    private const float DamagePerSmite = 2.5f;
    private const int Wear = 10;

    internal override float GetExtraDamage(ItemInstance weapon, LivingEntity target) => target.IsInvertedHealAndHarm()
        ? ExtraDamage + EnchantmentHelper.GetItemEnchantmentLevel(Enchantments.Smite, weapon) * DamagePerSmite
        : 0.0f;

    internal override void Strike(ItemInstance weapon, LivingEntity target, LivingEntity attacker)
    {
        if (target.IsInvertedHealAndHarm())
            weapon.HurtAndBreak(Wear, attacker);
    }
}
