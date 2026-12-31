using ArcAether.Gear;
using ConsolesForever.Items;

namespace ArcAether.Tools;

internal sealed class ZaniteAbility : ToolAbility
{
    internal override float ChangeSpeed(ItemInstance stack, float speed) => ZaniteWear.Strengthen(stack, speed);
}
