using ConsolesForever.Items;
using ConsolesForever.Items.Food;

namespace ArcAether.Materials;

public sealed class SnackItem : FoodItem
{
    private readonly int _biteTicks;

    internal SnackItem(int nutrition, float saturation, int biteTicks) : base(nutrition, saturation, false) =>
        _biteTicks = biteTicks;

    public override int GetUseDuration(ItemInstance itemInstance) => _biteTicks;
}
