using ArcAether.Materials;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;

namespace ArcAether.Weapons;

internal sealed class CandyCaneWeapon : WeaponAbility
{
    private const int CandyChance = 2;

    internal override void Strike(ItemInstance weapon, LivingEntity target, LivingEntity attacker)
    {
        if (target is not Player && target.Random.NextInt(CandyChance) == 0)
            target.SpawnAtLocation(new ItemInstance(AetherMaterials.CandyCane), 0.0f);
    }
}
