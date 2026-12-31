using ConsolesForever.Entities;

namespace ArcAether.Armour;

internal sealed class GravititeArmour : ArmourAbility
{
    private const double Lift = 1.0;

    internal override bool StopsFallDamage => true;

    internal override void Jump(LivingEntity wearer) => wearer.Push(0.0, Lift, 0.0);
}
