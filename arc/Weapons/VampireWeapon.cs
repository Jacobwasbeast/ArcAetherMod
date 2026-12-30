using ConsolesForever.Entities;
using ConsolesForever.Items;

namespace ArcAether.Weapons;

internal sealed class VampireWeapon : WeaponAbility
{
    private const float Healing = 1.0f;

    internal override void Strike(ItemInstance weapon, LivingEntity target, LivingEntity attacker) =>
        attacker.Heal(Healing);
}
