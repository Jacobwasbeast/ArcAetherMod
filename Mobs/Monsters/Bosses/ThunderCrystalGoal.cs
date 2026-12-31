using ArcAether.Crystals;
using ConsolesForever.Entities.Ai.Goals;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Levels;

namespace ArcAether.Mobs.Monsters.Bosses;

internal sealed class ThunderCrystalGoal : Goal
{
    private const int Interval = 450;
    private const int HeadStart = 40;
    private const float Reach = 28.0f;

    private readonly Mob _mob;
    private int _timer;

    internal ThunderCrystalGoal(Mob mob) => _mob = mob;

    public override bool CanUse() => _mob.GetTarget() is { } target && target.IsAlive() &&
                                     _mob.Level.GetDifficulty() != Difficulty.Peaceful;

    public override void Tick()
    {
        if (_mob.GetTarget() is not { } target || _mob.DistanceTo(target) >= Reach || ++_timer < Interval)
            return;
        _mob.Level.AddEntity(new ThunderCrystal(_mob, target));
        _timer = _mob.Random.NextInt(HeadStart);
    }

    public override string GetName() => nameof(ThunderCrystalGoal);
}
