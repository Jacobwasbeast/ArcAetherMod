using ConsolesForever.Items;

namespace ArcAether.Darts;

public sealed class DartItem : Item
{
    private readonly DartKind _kind;

    internal DartItem(DartKind kind) => _kind = kind;

    public override Rarity GetRarity(ItemInstance itemInstance) => _kind.Rarity;
}
