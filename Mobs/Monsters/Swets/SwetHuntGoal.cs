using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Goals;

namespace ArcAether.Mobs.Monsters.Swets;

internal sealed class SwetHuntGoal : Goal
{
    private const float MostTurn = 10.0f;

    private readonly Swet _swet;

    internal SwetHuntGoal(Swet swet)
    {
        _swet = swet;
        SetRequiredControlFlags(2);
    }

    public override string GetName() => "SwetHunt";

    public override bool CanUse() =>
        _swet.Prey == null && _swet.GetTarget() is { } target && target.IsAlive() && Swet.IsPrey(target);

    public override void Tick()
    {
        LivingEntity target = _swet.GetTarget();
        var control = (SwetMoveControl)_swet.GetMoveControl();
        _swet.LookAt(target, MostTurn, MostTurn);
        control.Head(_swet.YRot, true);
        control.Hop();
        if (_swet.BoundingBox.Intersects(target.BoundingBox))
            _swet.Swallow(target);
    }
}
