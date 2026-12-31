using System.Collections.Generic;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Goals.Targeting;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Entities.Players;

namespace ArcAether.Mobs.Goals;

internal sealed class WorstAttackerGoal : TargetGoal
{
    private const int TargetFlag = 1;
    private const int CoolingInterval = 20;
    private const float Cooling = 1.0f;

    private readonly List<Grudge> _grudges = new();
    private LivingEntity _worst;
    private int _lastHurt;
    private int _nextCooling;

    internal WorstAttackerGoal(PathfinderMob mob) : base(mob, true) => SetRequiredControlFlags(TargetFlag);

    internal void Blame(LivingEntity attacker, float damage)
    {
        foreach (Grudge grudge in _grudges)
        {
            if (grudge.Attacker != attacker)
                continue;
            grudge.Weight += damage;
            return;
        }

        _grudges.Add(new Grudge(attacker, damage));
    }

    public override bool CanUse()
    {
        Cool();
        if (_grudges.Count == 0)
            return false;
        if (Mob.GetLastHurtByMob() != null && Mob.GetLastHurtByMobTimestamp() != _lastHurt)
            _worst = FindWorst();
        return _worst != null;
    }

    public override bool CanContinueToUse()
    {
        Cool();
        return Mob.GetLastHurtByMobTimestamp() == _lastHurt && Mob.GetTarget() is { } target &&
               !target.IsDeadOrDying() && base.CanContinueToUse();
    }

    public override void Start()
    {
        Mob.SetTarget(_worst);
        _lastHurt = Mob.GetLastHurtByMobTimestamp();
        base.Start();
    }

    public override void Stop()
    {
        _worst = null;
        base.Stop();
    }

    public override string GetName() => nameof(WorstAttackerGoal);

    private void Cool()
    {
        if (Mob.TickCount < _nextCooling)
            return;
        _nextCooling = Mob.TickCount + CoolingInterval;
        for (int i = _grudges.Count - 1; i >= 0; i--)
        {
            Grudge grudge = _grudges[i];
            grudge.Weight -= Cooling;
            LivingEntity attacker = grudge.Attacker;
            if (!attacker.IsAlive() || attacker is Player { Abilities.Invulnerable: true } ||
                grudge.Weight <= 0.0f && !IsFair(attacker))
                _grudges.RemoveAt(i);
        }
    }

    private LivingEntity FindWorst()
    {
        Grudge worst = null;
        foreach (Grudge grudge in _grudges)
            if ((worst == null || grudge.Weight > worst.Weight) && IsFair(grudge.Attacker))
                worst = grudge;
        return worst?.Attacker;
    }

    private bool IsFair(LivingEntity attacker) => CanAttack(Mob, attacker, false, false);
}
