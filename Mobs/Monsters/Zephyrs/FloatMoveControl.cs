using System;
using ConsolesForever.Core;
using ConsolesForever.Entities.Ai.Control;
using ConsolesForever.Entities.Mobs;

namespace ArcAether.Mobs.Monsters.Zephyrs;

internal sealed class FloatMoveControl : MoveControl
{
    private const int ShortestDrift = 2;
    private const int DriftSpread = 5;
    private const double Push = 0.1;

    private readonly Mob _mob;

    private int _drift;

    internal FloatMoveControl(Mob mob) : base(mob) => _mob = mob;

    public override void Tick()
    {
        if (Operation != MoveControlOperation.MoveTo || _drift-- > 0)
            return;
        _drift += _mob.GetRandom().NextInt(DriftSpread) + ShortestDrift;
        double x = WantedX - _mob.X;
        double y = WantedY - _mob.Y;
        double z = WantedZ - _mob.Z;
        double distance = Math.Sqrt(x * x + y * y + z * z);
        if (!CanReach(x / distance, y / distance, z / distance, distance))
        {
            Operation = MoveControlOperation.Wait;
            return;
        }

        _mob.Xd += x / distance * Push;
        _mob.Yd += y / distance * Push;
        _mob.Zd += z / distance * Push;
    }

    private bool CanReach(double x, double y, double z, double distance)
    {
        AABB box = _mob.BoundingBox;
        for (int step = 1; step < distance; ++step)
        {
            box = box.Move(x, y, z);
            if (_mob.Level.GetCollisionAABBs(_mob, box, false, false, false).Count > 0)
                return false;
        }

        return true;
    }
}
