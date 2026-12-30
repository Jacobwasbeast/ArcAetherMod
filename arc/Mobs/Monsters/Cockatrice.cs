using System;
using ArcAether.Darts;
using ArcAether.Effects;
using ArcAether.Mobs.Goals;
using ArcAether.Mobs.Mounts;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Goals;
using ConsolesForever.Entities.Ai.Goals.Combat;
using ConsolesForever.Entities.Ai.Goals.Movement;
using ConsolesForever.Entities.Ai.Goals.Targeting;
using ConsolesForever.Entities.Ai.Pathfinding;
using ConsolesForever.Entities.Effects;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;

namespace ArcAether.Mobs.Monsters;

public sealed class Cockatrice : AetherMonster, IRangedAttackMob, IWingedBird
{
    private const double Health = 20.0;
    private const double WalkSpeed = 0.25;
    private const double MostFall = -0.1;
    private const int Glide = 14;
    private const int ShotWait = 60;
    private const float ShotRange = 10.0f;
    private const float ShotVolume = 2.0f;
    private const int Spread = 14;
    private const int SpreadPerDifficulty = 4;
    private const float Watch = 5.0f;
    private const int SpawnOdds = 3;

    private static EntityDataAccessor<bool> s_isGrounded;

    private readonly FlapSound _flaps = new();

    public Cockatrice(Level level) : base(level)
    {
    }

    BirdWings IWingedBird.Wings => Wings;

    public bool IsGrounded => EntityData.Get(s_isGrounded);

    internal BirdWings Wings { get; } = new();

    internal override MobKind Kind => AetherMonsters.Cockatrice;

    internal static void DefineData(ulong type) =>
        s_isGrounded = SynchedEntityData.DefineId(type, EntityType.Monster, EntityDataSerializers.Boolean);

    public override void DefineSynchedData()
    {
        base.DefineSynchedData();
        EntityData.Define(s_isGrounded, true);
    }

    public override void RegisterGoals()
    {
        GoalSelector.AddGoal(0, new FloatGoal(this), true);
        GoalSelector.AddGoal(2, new RangedAttackGoal(this, this, 1.0, ShotWait, ShotRange), true);
        GoalSelector.AddGoal(3, new FallStrollGoal(this, 1.0), true);
        GoalSelector.AddGoal(6, new LookAtPlayerGoal(this, typeof(Player), Watch), true);
        GoalSelector.AddGoal(6, new RandomLookAroundGoal(this), true);
        TargetSelector.AddGoal(1, new HurtByTargetGoal(this, false, System.Array.Empty<ulong>()), true);
        TargetSelector.AddGoal(2, new NearestAttackableTargetGoal(this, typeof(Player), true, false, false), true);
    }

    public override void RegisterAttributes()
    {
        base.RegisterAttributes();
        GetAttribute(SharedMonsterAttributes.MaxHealth).SetBaseValue(Health);
        GetAttribute(SharedMonsterAttributes.MovementSpeed).SetBaseValue(WalkSpeed);
    }

    public override PathNavigation CreateNavigation(Level level) => new FallNavigation(this, level);

    public override int GetMaxFallDistance() => OnGround ? base.GetMaxFallDistance() : Glide;

    public override bool CheckSpawnRules() =>
        Random.NextInt(SpawnOdds) == 0 && base.CheckSpawnRules() && AetherMonsters.Dark.HasRoom(Level);

    public override void Tick()
    {
        base.Tick();
        bool isFalling = Yd < MostFall;
        if (isFalling)
        {
            Yd = MostFall;
            HasImpulse = true;
        }

        if (Level.IsClientSide)
        {
            Wings.Tick(IsGrounded);
            return;
        }

        if (isFalling)
            SetGrounded(false);
        else if (OnGround)
            SetGrounded(true);
        _flaps.Tick(this, AetherMonsters.CockatriceFlap, !OnGround);
    }

    public override void JumpFromGround()
    {
        base.JumpFromGround();
        if (!Level.IsClientSide)
            SetGrounded(false);
    }

    public void PerformRangedAttack(LivingEntity target, float distanceFactor)
    {
        var needle = new Dart(Level, DartKind.Needle, this);
        double x = target.X - X;
        double y = target.Y + target.BbHeight * 0.75 - needle.Y;
        double z = target.Z - Z;
        needle.Shoot(x, y + Math.Sqrt(x * x + z * z) * 0.2, z, 1.0f,
            Spread - Level.GetDifficulty().Id * SpreadPerDifficulty);
        PlaySound(AetherMonsters.CockatriceShoot, ShotVolume, 1.0f / (Random.NextFloat() * 0.4f + 0.8f));
        Level.AddEntity(needle);
    }

    public override bool CanBeAffected(MobEffectInstance effectInstance) =>
        effectInstance.Effect != AetherEffects.Inebriation && base.CanBeAffected(effectInstance);

    private void SetGrounded(bool isGrounded) => EntityData.Set(s_isGrounded, isGrounded, true);
}
