using System;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Goals;
using ConsolesForever.Util.Math;

namespace ArcAether.Mobs.Animals;

internal sealed class BoltGoal : Goal
{
    private const int Movement = 1;
    private const double Alarm = 12.0;
    private const double Distance = 8.0;
    private const double Swerve = 0.75;
    private const int CalmingChance = 20;
    private const int SplashChance = 4;
    private const int Splashes = 2;
    private const float FullTurn = 30.0f;

    private readonly Aerbunny _aerbunny;
    private readonly double _speed;

    internal BoltGoal(Aerbunny aerbunny, double speed)
    {
        _aerbunny = aerbunny;
        _speed = speed;
        SetRequiredControlFlags(Movement);
    }

    public override string GetName() => nameof(BoltGoal);

    public override bool CanUse() => _aerbunny.Fear > 0;

    public override bool CanContinueToUse() =>
        !_aerbunny.GetNavigation().IsDone() && _aerbunny.Random.NextInt(CalmingChance) != 0;

    public override void Start()
    {
        Entity threat = _aerbunny.Level.GetNearestPlayer(_aerbunny, Alarm, Alarm);
        if (threat == null)
            return;
        double angle = Math.Atan2(_aerbunny.X - threat.X, _aerbunny.Z - threat.Z) +
                       (_aerbunny.Random.NextFloat() * 2.0 - 1.0) * Swerve;
        bool canRun = _aerbunny.GetNavigation().MoveTo(_aerbunny.X + Math.Sin(angle) * Distance, _aerbunny.Y,
            _aerbunny.Z + Math.Cos(angle) * Distance, _speed);
        if (!canRun)
            _aerbunny.GetLookControl().SetLookAt(threat, FullTurn, FullTurn);
    }

    public override void Tick()
    {
        if (_aerbunny.Random.NextInt(SplashChance) != 0)
            return;
        double reach = _aerbunny.BbWidth * 0.5;
        _aerbunny.Level.SendParticles(ParticleType.ParticleSplash,
            _aerbunny.X + (_aerbunny.Random.NextDouble() * 2.0 - 1.0) * reach,
            _aerbunny.Y + _aerbunny.Random.NextDouble() * _aerbunny.BbHeight,
            _aerbunny.Z + (_aerbunny.Random.NextDouble() * 2.0 - 1.0) * reach, Splashes, 0.0, 0.0, 0.0, 0.0,
            Array.Empty<int>());
    }
}
