using ConsolesForever.Entities;

namespace ArcAether.Mobs.Goals;

internal sealed class Grudge
{
    internal Grudge(LivingEntity attacker, float weight)
    {
        Attacker = attacker;
        Weight = weight;
    }

    internal LivingEntity Attacker { get; }

    internal float Weight { get; set; }
}
