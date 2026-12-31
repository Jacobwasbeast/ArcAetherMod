using ConsolesForever.Entities.Ai.Goals;
using ConsolesForever.Util.Math;

namespace ArcAether.Mobs.Monsters.Swets;

internal sealed class SwetSwallowGoal : Goal
{
    private const int FullTurn = 360;

    private static readonly double[] s_leaps = { 0.65, 0.75, 1.55 };
    private static readonly float[] s_strides = { 0.1f, 0.15f, 0.3f };

    private readonly Swet _swet;

    private int _leaps;
    private float _heading;

    internal SwetSwallowGoal(Swet swet)
    {
        _swet = swet;
        SetRequiredControlFlags(1);
    }

    public override string GetName() => "SwetSwallow";

    public override bool CanUse() => _swet.Prey is { } prey && !Swet.IsFriendTo(prey);

    public override void Tick()
    {
        if (_swet.OnGround && !_swet.IsInAir)
        {
            if (_leaps == s_leaps.Length)
            {
                _swet.Prey.StopRiding();
                _swet.Vanish();
                return;
            }

            _swet.PlayJump();
            _heading = _swet.GetRandom().NextInt(FullTurn);
            _swet.Yd += s_leaps[_leaps++];
        }

        if (!_swet.WasOnGround && _leaps > 0)
            Drift(s_strides[_leaps - 1]);
    }

    private void Drift(float stride)
    {
        _swet.Xd = -Mth.Sin(_heading * Mth.DegToRad) * stride;
        _swet.Zd = Mth.Cos(_heading * Mth.DegToRad) * stride;
        ((SwetMoveControl)_swet.GetMoveControl()).Head(_heading, false);
    }
}
