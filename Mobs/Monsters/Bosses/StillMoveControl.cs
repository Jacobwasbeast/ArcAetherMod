using ConsolesForever.Entities.Ai.Control;
using ConsolesForever.Entities.Mobs;

namespace ArcAether.Mobs.Monsters.Bosses;

internal sealed class StillMoveControl : MoveControl
{
    internal StillMoveControl(Mob mob) : base(mob)
    {
    }

    public override void Tick()
    {
    }
}
