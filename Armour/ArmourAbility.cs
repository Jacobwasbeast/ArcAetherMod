using ConsolesForever.Entities;

namespace ArcAether.Armour;

internal class ArmourAbility
{
    internal static ArmourAbility None { get; } = new();

    internal virtual bool StopsFallDamage => false;

    internal virtual bool StopsFire => false;

    internal virtual void Tick(LivingEntity wearer)
    {
    }

    internal virtual void Jump(LivingEntity wearer)
    {
    }
}
