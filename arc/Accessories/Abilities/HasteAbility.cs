using ConsolesForever.Items;

namespace ArcAether.Accessories.Abilities;

internal sealed class HasteAbility : AccessoryAbility
{
    private const float Unworn = 1.4f;
    private const float WornShare = 3.0f;

    internal override bool WearsByDigging => true;

    internal override float ChangeSpeed(ItemInstance stack, float speed) =>
        speed * (Unworn + stack.AuxValue / (stack.GetMaxDamage() * WornShare));
}
