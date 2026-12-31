using ConsolesForever.Blocks;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;

namespace ArcAether.Accessories.Abilities;

internal sealed class BreathAbility : AccessoryAbility
{
    private const int HeldBreath = 30;

    internal override void Tick(Player wearer, ItemInstance stack)
    {
        if (!wearer.Level.IsClientSide && wearer.IsUnderLiquid(Material.Water))
            wearer.SetAirSupply(HeldBreath);
    }
}
