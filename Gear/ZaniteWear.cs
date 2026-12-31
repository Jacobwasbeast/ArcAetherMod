using ConsolesForever.Items;

namespace ArcAether.Gear;

internal static class ZaniteWear
{
    private const float Unworn = 0.5f;
    private const float WornGain = 2.0f;

    internal static float Strengthen(ItemInstance stack, float value) =>
        value * (WornGain * stack.AuxValue / stack.GetMaxDamage() + Unworn);
}
