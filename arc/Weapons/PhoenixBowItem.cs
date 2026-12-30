using ArcAether.Materials;
using ConsolesForever.Items;
using ConsolesForever.Items.Combat;

namespace ArcAether.Weapons;

public sealed class PhoenixBowItem : BowItem
{
    public override Rarity GetRarity(ItemInstance itemInstance) => AetherRarity.Loot;
}
