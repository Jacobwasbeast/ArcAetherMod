using ConsolesForever.Entities.Players;
using ConsolesForever.Items;

namespace ArcAether.Accessories.Abilities;

internal sealed class RegenerationAbility : AccessoryAbility
{
    private const int TicksPerHeal = 50;

    internal override void Tick(Player wearer, ItemInstance stack)
    {
        if (!wearer.Level.IsClientSide && wearer.TickCount % TicksPerHeal == 0 &&
            wearer.GetHealth() < wearer.GetMaxHealth())
            wearer.Heal(1.0f);
    }
}
