using ArcAether.Mobs.Goals;
using ArcAether.Mobs.Monsters.Bosses;
using ConsolesForever.Core;
using ConsolesForever.Entities.Ai.Goals;
using ConsolesForever.Entities.Ai.Goals.Combat;
using ConsolesForever.Entities.Ai.Goals.Movement;
using ConsolesForever.Entities.Ai.Goals.Targeting;
using ConsolesForever.Entities.Damage;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Entities.Players;
using ConsolesForever.Entities.Projectiles;
using ConsolesForever.Levels;

namespace ArcAether.Mobs.Monsters.Dungeons;

public sealed class FireMinion : AetherMonster
{
    private const double Health = 40.0;
    private const double Strength = 15.0;
    private const double Stride = 0.25;
    private const double Sight = 40.0;
    private const double ChaseSpeed = 1.5;
    private const int TargetOdds = 10;
    private const float SnowballDamage = 3.0f;
    private const double SparkDrop = -0.075;
    private const int Bright = 0xF000F0;

    internal FireMinion(Level level) : base(level)
    {
    }

    internal override MobKind Kind => DungeonMonsters.FireMinion;

    internal bool IsFrozen => HasCustomName() && GetCustomName() is "JorgeQ" or "Jorge_SunSpirit";

    public override void RegisterGoals()
    {
        GoalSelector.AddGoal(3, new MeleeAttackGoal(this, ChaseSpeed, true), true);
        GoalSelector.AddGoal(4, new MoveTowardsRestrictionGoal(this, 1.0), true);
        GoalSelector.AddGoal(5, new FallStrollGoal(this, 1.0), true);
        GoalSelector.AddGoal(6, new RandomLookAroundGoal(this), true);
        TargetSelector.AddGoal(1, new HurtByTargetGoal(this, false, System.Array.Empty<ulong>()), true);
        TargetSelector.AddGoal(2,
            new NearestAttackableTargetGoal(this, typeof(Player), TargetOdds, true, false, null, false, false), true);
    }

    public override void RegisterAttributes()
    {
        base.RegisterAttributes();
        GetAttribute(SharedMonsterAttributes.MaxHealth).SetBaseValue(Health);
        GetAttribute(SharedMonsterAttributes.AttackDamage).SetBaseValue(Strength);
        GetAttribute(SharedMonsterAttributes.MovementSpeed).SetBaseValue(Stride);
        GetAttribute(SharedMonsterAttributes.FollowRange).SetBaseValue(Sight);
    }

    public override void Tick()
    {
        base.Tick();
        if (!Level.IsClientSide)
            return;
        float rise = Random.NextFloat();
        Level.AddParticle(IsFrozen ? ParticleType.ParticleSnowballPoof : ParticleType.ParticleFlame,
            X + (Random.NextFloat() - 0.5f) * rise, BoundingBox.MinY + rise + 0.5,
            Z + (Random.NextFloat() - 0.5f) * rise, 0.0, SparkDrop, 0.0, System.Array.Empty<int>());
    }

    public override bool Hurt(DamageSource source, float amount) =>
        base.Hurt(source, source.GetDirectEntity() is Snowball ? amount + SnowballDamage : amount);

    public override bool IsInvulnerableTo(DamageSource source) =>
        source.GetEntity() is SunSpirit || base.IsInvulnerableTo(source);

    public override bool IsFireImmune() => true;

    public override int GetLightColor() => Bright;

    public override float GetBrightness() => 1.0f;
}
