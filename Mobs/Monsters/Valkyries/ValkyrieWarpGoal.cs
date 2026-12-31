using ConsolesForever.Entities.Ai.Goals;
using ConsolesForever.Entities.Mobs;

namespace ArcAether.Mobs.Monsters.Valkyries;

internal sealed class ValkyrieWarpGoal : Goal
{
    private const int Wait = 450;
    private const int FirstHeadStart = 200;
    private const int HeadStart = 40;
    private const int RetryDelay = 20;

    private readonly Mob _mob;
    private readonly IValkyrie _valkyrie;
    private int _timer;

    internal ValkyrieWarpGoal(Mob mob, IValkyrie valkyrie)
    {
        _mob = mob;
        _valkyrie = valkyrie;
        _timer = mob.Random.NextInt(FirstHeadStart);
    }

    public override bool CanUse() => true;

    public override void Tick()
    {
        if (_timer++ < Wait)
            return;
        if (_mob.GetTarget() is { } target && _valkyrie.AppearNear(target))
            _timer = _mob.Random.NextInt(HeadStart);
        else
            _timer -= RetryDelay;
    }

    public override string GetName() => nameof(ValkyrieWarpGoal);
}
