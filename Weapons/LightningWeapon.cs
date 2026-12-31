using ConsolesForever.Entities;
using ConsolesForever.Items;

namespace ArcAether.Weapons;

internal sealed class LightningWeapon : WeaponAbility
{
    internal override void Strike(ItemInstance weapon, LivingEntity target, LivingEntity attacker) =>
        SummonedLightning.Strike(target, attacker);
}
