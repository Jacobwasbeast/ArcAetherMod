using ConsolesForever.Entities.Ai.Control;
using ConsolesForever.Entities.Mobs;

namespace ArcAether.Mobs.Monsters.Valkyries;

internal sealed class ValkyrieMoveControl : MoveControl
{
    internal ValkyrieMoveControl(Mob mob) : base(mob)
    {
    }

    public override void Tick()
    {
        if (Operation == MoveControlOperation.Jumping)
            Operation = MoveControlOperation.MoveTo;
        base.Tick();
    }
}
