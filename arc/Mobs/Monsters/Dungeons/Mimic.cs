using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Goals.Combat;
using ConsolesForever.Entities.Ai.Goals.Movement;
using ConsolesForever.Entities.Ai.Goals.Targeting;
using ConsolesForever.Entities.Damage;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;

namespace ArcAether.Mobs.Monsters.Dungeons;

public sealed class Mimic : AetherMonster
{
    private const byte PuffEvent = 70;
    private const int Puffed = 20;
    private const double Health = 40.0;
    private const double Bite = 3.0;
    private const double Stride = 0.28;
    private const double Sight = 8.0;
    private const int Splinters = 20;
    private const double SplinterSpeed = 0.05;
    private const int TargetOdds = 10;

    internal Mimic(Level level) : base(level)
    {
    }

    internal override MobKind Kind => DungeonMonsters.Mimic;

    public override void RegisterGoals()
    {
        GoalSelector.AddGoal(0, new FloatGoal(this), true);
        GoalSelector.AddGoal(2, new MeleeAttackGoal(this, 1.0, false), true);
        GoalSelector.AddGoal(5, new MoveTowardsRestrictionGoal(this, 1.0), true);
        GoalSelector.AddGoal(7, new WaterAvoidingRandomStrollGoal(this, 1.0), true);
        TargetSelector.AddGoal(1, new HurtByTargetGoal(this, false, System.Array.Empty<ulong>()), true);
        TargetSelector.AddGoal(2,
            new NearestAttackableTargetGoal(this, typeof(Player), TargetOdds, true, false, null, false, false), true);
    }

    public override void RegisterAttributes()
    {
        base.RegisterAttributes();
        GetAttribute(SharedMonsterAttributes.MaxHealth).SetBaseValue(Health);
        GetAttribute(SharedMonsterAttributes.AttackDamage).SetBaseValue(Bite);
        GetAttribute(SharedMonsterAttributes.MovementSpeed).SetBaseValue(Stride);
        GetAttribute(SharedMonsterAttributes.FollowRange).SetBaseValue(Sight);
    }

    public override bool Hurt(DamageSource source, float amount)
    {
        Entity attacker = source.GetDirectEntity();
        if (attacker is Mimic)
            return false;
        if (!Level.IsClientSide && attacker is LivingEntity fighter && HurtTime == 0)
        {
            Splinter();
            if (fighter is not Player { Abilities.Instabuild: true })
                SetTarget(fighter);
        }

        return base.Hurt(source, amount);
    }

    public override bool DoHurtTarget(Entity target)
    {
        bool isHurt = base.DoHurtTarget(target);
        if (target is LivingEntity victim)
            PlaySound(victim.GetHealth() <= 0.0f ? DungeonMonsters.MimicKill : DungeonMonsters.MimicAttack, 1.0f,
                GetVoicePitch());
        return isHurt;
    }

    public override void HandleEntityEvent(byte @event, int data)
    {
        if (@event == PuffEvent)
            Puffs.Surround(this, Puffed);
        else
            base.HandleEntityEvent(@event, data);
    }

    internal void Puff() => Level.BroadcastEntityEvent(this, PuffEvent, 0);

    private void Splinter() => Level.SendParticles(ParticleType.ParticleBlockCrack, X, Y + BbHeight / 1.5, Z,
        Splinters, BbWidth / 4.0, BbHeight / 4.0, BbWidth / 4.0, SplinterSpeed,
        new[] { Block.GetStateId(Blocks.Chest.DefaultBlockState) });
}
