using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Control;
using ConsolesForever.Entities.Mobs;

namespace ArcAether.Mobs.Goals;

internal sealed class FallMoveControl : MoveControl
{
    internal FallMoveControl(Mob mob) : base(mob)
    {
    }

    public override void Tick()
    {
        if (Operation != MoveControlOperation.Jumping)
        {
            base.Tick();
            return;
        }

        Mob.SetSpeed((float)(SpeedModifier *
                             Mob.GetAttribute(SharedMonsterAttributes.MovementSpeed).GetValue()));
        Operation = Mob.OnGround ? MoveControlOperation.Wait : MoveControlOperation.MoveTo;
    }
}
