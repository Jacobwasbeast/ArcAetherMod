using Arc.Api.Tags;
using ArcAether.Mobs;
using ConsolesForever.Entities;
using ConsolesForever.Items;

namespace ArcAether.Weapons;

internal sealed class SkyrootWeapon : WeaponAbility
{
    private static readonly Tag<Item> s_singles = TagRegistry.Item(AetherRegistry.Id("no_skyroot_double_drops"));

    internal override bool RepeatsDrops(LivingEntity target) => !MobTag.NoSkyrootDoubles.Contains(target);

    internal override bool Repeats(ItemInstance drop) => !s_singles.Contains(drop.GetItem());
}
