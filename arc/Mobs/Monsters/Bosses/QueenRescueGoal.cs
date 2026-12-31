using ConsolesForever.Entities.Ai.Goals;

namespace ArcAether.Mobs.Monsters.Bosses;

internal sealed class QueenRescueGoal : Goal
{
    private const int Patience = 50;

    private readonly ValkyrieQueen _queen;
    private int _stuckChecks;

    internal QueenRescueGoal(ValkyrieQueen queen) => _queen = queen;

    public override bool CanUse()
    {
        if (_queen.GetTarget() is not { } target || target.Y <= _queen.Y)
            _stuckChecks = 0;
        else if (++_stuckChecks > Patience)
        {
            _stuckChecks = 0;
            return true;
        }

        return false;
    }

    public override void Start()
    {
        if (_queen.GetTarget() is { } target)
            _queen.Flight.Appear(target.X, target.Y, target.Z);
    }

    public override string GetName() => nameof(QueenRescueGoal);
}
