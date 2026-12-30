using ConsolesForever.Entities.Ai.Goals;
using ConsolesForever.Entities.Players;

namespace ArcAether.Mobs.Moas;

internal sealed class MoaFollowGoal : Goal
{
    private const float Reach = 10.0f;
    private const double Near = 2.5;
    private const int Rest = 100;
    private const float ExtraTurn = 20.0f;
    private const int MoveAndLook = 3;

    private readonly Moa _moa;
    private readonly double _speed;
    private Player _leader;
    private int _restTicks;

    internal MoaFollowGoal(Moa moa, double speed)
    {
        _moa = moa;
        _speed = speed;
        SetRequiredControlFlags(MoveAndLook);
    }

    public override string GetName() => nameof(MoaFollowGoal);

    public override bool CanUse()
    {
        if (_restTicks > 0)
        {
            --_restTicks;
            return false;
        }
        _leader = FindLeader();
        return _leader != null;
    }

    public override bool CanContinueToUse() => (_leader = FindLeader()) != null;

    public override void Stop()
    {
        _leader = null;
        _moa.GetNavigation().Stop();
        _restTicks = Rest;
    }

    public override void Tick()
    {
        _moa.GetLookControl().SetLookAt(_leader, _moa.GetMaxHeadYRot() + ExtraTurn, _moa.GetMaxHeadXRot());
        if (_moa.DistanceToSqr(_leader) < Near * Near)
            _moa.GetNavigation().Stop();
        else
            _moa.GetNavigation().MoveTo(_leader, _speed);
    }

    private Player FindLeader() =>
        _moa.Followed is { } id && _moa.Level.GetPlayerByUUID(id) is { } player && player.IsAlive() &&
        !player.IsSpectator() && _moa.DistanceToSqr(player) <= Reach * Reach
            ? player
            : null;
}
