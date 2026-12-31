using ConsolesForever.Entities.Ai.Goals;

namespace ArcAether.Mobs.Monsters.Dungeons;

internal sealed class SentryGoal : Goal
{
    private readonly Sentry _sentry;
    private readonly Goal _goal;

    internal SentryGoal(Sentry sentry, Goal goal)
    {
        _sentry = sentry;
        _goal = goal;
        SetRequiredControlFlags(goal.GetRequiredControlFlags());
    }

    public override string GetName() => "Sentry" + _goal.GetName();

    public override bool CanUse() => _sentry.IsAwake && _goal.CanUse();

    public override bool CanContinueToUse() => _sentry.IsAwake && _goal.CanContinueToUse();

    public override void Start() => _goal.Start();

    public override void Stop() => _goal.Stop();

    public override void Tick() => _goal.Tick();
}
