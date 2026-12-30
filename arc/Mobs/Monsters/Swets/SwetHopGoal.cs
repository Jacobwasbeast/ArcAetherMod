using ConsolesForever.Entities.Ai.Goals;

namespace ArcAether.Mobs.Monsters.Swets;

internal sealed class SwetHopGoal : Goal
{
    private readonly Swet _swet;

    internal SwetHopGoal(Swet swet)
    {
        _swet = swet;
        SetRequiredControlFlags(5);
    }

    private SwetMoveControl Control => (SwetMoveControl)_swet.GetMoveControl();

    public override string GetName() => "SwetHop";

    public override bool CanUse() => !_swet.IsPassenger() && Control.CanHop;

    public override void Tick() => Control.Hop();
}
