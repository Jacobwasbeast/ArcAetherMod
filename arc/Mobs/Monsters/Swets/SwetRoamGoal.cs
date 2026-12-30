using System;
using ConsolesForever.Entities.Ai.Goals;
using ConsolesForever.Entities.Effects;
using ConsolesForever.Util.Math;

namespace ArcAether.Mobs.Monsters.Swets;

internal sealed class SwetRoamGoal : Goal
{
    private const int ShortestStretch = 40;
    private const int StretchSpread = 60;
    private const int FullTurn = 360;
    private const float HalfTurn = 180.0f;
    private const float Ahead = 2.0f;

    private readonly Swet _swet;

    private float _heading;
    private int _ticksLeft;

    internal SwetRoamGoal(Swet swet)
    {
        _swet = swet;
        SetRequiredControlFlags(2);
    }

    public override string GetName() => "SwetRoam";

    public override bool CanUse() =>
        _swet.GetTarget() == null && (_swet.OnGround || _swet.IsInWater() || _swet.IsInLava() ||
                                      _swet.HasEffect(MobEffects.Levitation));

    public override void Tick()
    {
        var control = (SwetMoveControl)_swet.GetMoveControl();
        bool isAtEdge = IsAtEdge(control.Heading);
        if (isAtEdge)
        {
            _ticksLeft = NextStretch();
            _heading += HalfTurn;
        }
        else if (--_ticksLeft <= 0)
        {
            _ticksLeft = NextStretch();
            _heading = _swet.GetRandom().NextInt(FullTurn);
        }

        control.CanHop = !isAtEdge;
        control.Head(_heading, false);
    }

    private int NextStretch() => ShortestStretch + _swet.GetRandom().NextInt(StretchSpread);

    private bool IsAtEdge(float heading)
    {
        int x = Mth.Floor(_swet.X - Mth.Sin(heading * Mth.DegToRad) * Ahead);
        int z = Mth.Floor(_swet.Z + Mth.Cos(heading * Mth.DegToRad) * Ahead);
        return _swet.Level.GetHeightmapHeight(x, z) < Mth.Floor(_swet.Y) - _swet.GetMaxFallDistance();
    }
}
