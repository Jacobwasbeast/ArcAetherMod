using ArcAether.Mobs;
using ConsolesForever.Entities;
using ConsolesForever.Items;

namespace ArcAether.Weapons;

internal sealed class GravititeWeapon : WeaponAbility
{
    private const double Lift = 1.0;

    internal override void Strike(ItemInstance weapon, LivingEntity target, LivingEntity attacker)
    {
        if (MobTag.Unlaunchable.Contains(target) || !target.OnGround && !target.IsInWater() && !target.IsInLava())
            return;
        target.Push(0.0, Lift, 0.0);
        target.HurtMarked = true;
    }
}
