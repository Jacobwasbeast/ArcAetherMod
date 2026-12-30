using ConsolesForever.Entities.Players;
using ConsolesForever.Items;

namespace ArcAether.Accessories.Abilities;

internal sealed class StridingAbility : AccessoryAbility
{
    internal override void Tick(Player wearer, ItemInstance stack)
    {
        if (!wearer.IsSneaking())
            LongStride.Lengthen(wearer);
    }
}
