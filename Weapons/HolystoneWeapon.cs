using ArcAether.Materials;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;

namespace ArcAether.Weapons;

internal sealed class HolystoneWeapon : WeaponAbility
{
    private const int ShardChance = 25;

    internal override void Strike(ItemInstance weapon, LivingEntity target, LivingEntity attacker)
    {
        if (target is not Player && target.Random.NextInt(ShardChance) == 0)
            target.SpawnAtLocation(new ItemInstance(AetherMaterials.AmbrosiumShard), 0.0f);
    }
}
