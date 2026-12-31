using ConsolesForever.Entities.Players;
using ConsolesForever.Items;

namespace ArcAether.Accessories.Abilities;

internal sealed class RepulsionAbility : AccessoryAbility
{
    internal override void Tick(Player wearer, ItemInstance stack) => Repulsion.Watch(wearer);
}
