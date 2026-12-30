using ConsolesForever.Entities.Players;
using ConsolesForever.Items;

namespace ArcAether.Accessories;

internal class AccessoryAbility
{
    internal static AccessoryAbility None { get; } = new();

    internal virtual bool CoolsFeet => false;

    internal virtual bool WearsByDigging => false;

    internal virtual void Tick(Player wearer, ItemInstance stack)
    {
    }

    internal virtual float ChangeSpeed(ItemInstance stack, float speed) => speed;
}
