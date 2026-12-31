using ConsolesForever.Entities.Ai.Control;
using ConsolesForever.Entities.Mobs;

namespace ArcAether.Mobs.Animals;

internal sealed class StillLookControl : LookControl
{
    internal StillLookControl(Mob mob) : base(mob)
    {
    }

    public override void Tick()
    {
    }
}
