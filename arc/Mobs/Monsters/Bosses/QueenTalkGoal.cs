using ConsolesForever.Entities.Ai.Goals;

namespace ArcAether.Mobs.Monsters.Bosses;

internal sealed class QueenTalkGoal : Goal
{
    private const int AllFlags = 7;
    private const double Reach = 64.0;
    private const float TurnSpeed = 10.0f;

    private readonly ValkyrieQueen _queen;

    internal QueenTalkGoal(ValkyrieQueen queen)
    {
        _queen = queen;
        SetRequiredControlFlags(AllFlags);
    }

    public override bool CanUse() => _queen.Visitor is { } visitor && visitor.IsAlive() && !_queen.HurtMarked &&
                                     _queen.DistanceToSqr(visitor) <= Reach;

    public override void Start() => _queen.GetNavigation().Stop();

    public override void Tick() =>
        _queen.GetLookControl().SetLookAt(_queen.Visitor, TurnSpeed, _queen.GetMaxHeadXRot());

    public override void Stop() => _queen.Visitor = null;

    public override string GetName() => nameof(QueenTalkGoal);
}
