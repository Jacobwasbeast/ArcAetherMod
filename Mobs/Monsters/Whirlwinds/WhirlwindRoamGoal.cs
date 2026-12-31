using ConsolesForever.Entities.Ai.Goals;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Util.Math;

namespace ArcAether.Mobs.Monsters.Whirlwinds;

internal sealed class WhirlwindRoamGoal : Goal
{
    private const float HalfTurn = 180.0f;

    private readonly Whirlwind _whirlwind;

    internal WhirlwindRoamGoal(Whirlwind whirlwind)
    {
        _whirlwind = whirlwind;
        SetRequiredControlFlags(1);
    }

    public override string GetName() => "WhirlwindRoam";

    public override bool CanUse() => true;

    public override void Tick()
    {
        if (_whirlwind.StopsAtTarget && _whirlwind.GetTarget() != null)
        {
            _whirlwind.Xd = 0.0;
            _whirlwind.Yd = 0.0;
            _whirlwind.Zd = 0.0;
            return;
        }

        _whirlwind.Heading += IsAtEdge() ? HalfTurn : _whirlwind.Curve;
        double speed = _whirlwind.GetAttribute(SharedMonsterAttributes.MovementSpeed).GetValue();
        _whirlwind.Xd = Mth.Cos(_whirlwind.Heading * Mth.DegToRad) * speed;
        _whirlwind.Zd = Mth.Sin(_whirlwind.Heading * Mth.DegToRad) * speed;
    }

    private bool IsAtEdge()
    {
        int x = Mth.Floor(_whirlwind.X + _whirlwind.Xd);
        int z = Mth.Floor(_whirlwind.Z + _whirlwind.Zd);
        return _whirlwind.Level.GetHeightmapHeight(x, z) <
               Mth.Floor(_whirlwind.Y + _whirlwind.Yd) - _whirlwind.GetMaxFallDistance();
    }
}
