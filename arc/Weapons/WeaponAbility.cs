using ConsolesForever.Entities;
using ConsolesForever.Items;

namespace ArcAether.Weapons;

internal class WeaponAbility
{
    internal static WeaponAbility None { get; } = new();

    internal virtual double ChangeDamage(ItemInstance weapon, double damage) => damage;

    internal virtual float GetExtraDamage(ItemInstance weapon, LivingEntity target) => 0.0f;

    internal virtual void Strike(ItemInstance weapon, LivingEntity target, LivingEntity attacker)
    {
    }

    internal virtual void AfterDamage(LivingEntity target, LivingEntity attacker)
    {
    }

    internal virtual bool RepeatsDrops(LivingEntity target) => false;

    internal virtual bool Repeats(ItemInstance drop) => false;
}
