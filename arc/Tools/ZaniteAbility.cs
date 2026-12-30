using ConsolesForever.Items;

namespace ArcAether.Tools;

internal sealed class ZaniteAbility : ToolAbility
{
    private const float Unworn = 0.5f;
    private const float WornGain = 2.0f;

    internal static float Strengthen(ItemInstance stack, float value) =>
        value * (WornGain * stack.AuxValue / stack.GetMaxDamage() + Unworn);

    internal override float ChangeSpeed(ItemInstance stack, float speed) => Strengthen(stack, speed);
}
