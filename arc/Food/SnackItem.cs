using ConsolesForever.Items;
using ConsolesForever.Items.Food;

namespace ArcAether.Food;

public sealed class SnackItem : FoodItem
{
    private readonly Rarity _rarity;
    private readonly bool _isGlinting;

    internal SnackItem(int nutrition, float saturation) : this(nutrition, saturation, Rarity.Common, false)
    {
    }

    internal SnackItem(int nutrition, float saturation, Rarity rarity, bool isGlinting)
        : base(nutrition, saturation, false)
    {
        _rarity = rarity;
        _isGlinting = isGlinting;
    }

    public override Rarity GetRarity(ItemInstance itemInstance) => _rarity;

    public override bool IsFoil(ItemInstance itemInstance) => _isGlinting || base.IsFoil(itemInstance);
}
