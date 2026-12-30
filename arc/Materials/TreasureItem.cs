using ConsolesForever.Items;

namespace ArcAether.Materials;

public sealed class TreasureItem : Item
{
    internal TreasureItem(int stackLimit) => SetMaxStackSize(stackLimit);

    public override Rarity GetRarity(ItemInstance itemInstance) => AetherRarity.Loot;
}
