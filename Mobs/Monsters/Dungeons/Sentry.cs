using System;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Goals.Targeting;
using ConsolesForever.Entities.Damage;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Entities.Mobs.Monsters;
using ConsolesForever.Entities.Players;
using ConsolesForever.GameRules;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;
using ConsolesForever.Util.Math;

namespace ArcAether.Mobs.Monsters.Dungeons;

public sealed class Sentry : Slime
{
    private const byte BurstEvent = 70;
    private const double Health = 10.0;
    private const double HopSpeed = 0.6;
    private const double WakeRange = 8.0;
    private const int WakeTicks = 24;
    private const double Reach = 1.5;
    private const int ArmingTicks = 20;
    private const double Shove = 0.3;
    private const double Lift = 0.4;
    private const float Blast = 1.0f;
    private const int Smoke = 40;
    private const double SmokeSpeed = 0.75;
    private const double SmokeRise = 0.125;
    private const double SmokeSpread = 0.25;
    private const float Volume = 0.4f;

    private static EntityDataAccessor<bool> s_isAwake;

    private int _spottedTicks;

    internal Sentry(Level level) : base(level) => SetSize(Kind.Width, Kind.Height);

    internal bool IsAwake
    {
        get => EntityData.Get(s_isAwake);
        private set => EntityData.Set(s_isAwake, value, true);
    }

    private static MobKind Kind => DungeonMonsters.Sentry;

    internal static void DefineData() => s_isAwake =
        SynchedEntityData.DefineId(DungeonMonsters.Sentry.GameType, EntityType.Slime, EntityDataSerializers.Boolean);

    public override ulong GetType() => Kind.GameType;

    public override void DefineSynchedData()
    {
        base.DefineSynchedData();
        EntityData.Define(s_isAwake, false);
    }

    public override void OnSyncedDataUpdated(EntityDataAccessorBase accessor)
    {
        if (accessor.Id != DataIdSize.Id)
            base.OnSyncedDataUpdated(accessor);
    }

    public override void SetSize(int size, bool reset)
    {
    }

    public override void RegisterGoals()
    {
        GoalSelector.AddGoal(1, new SentryGoal(this, new SlimeFloatGoal(this)), true);
        GoalSelector.AddGoal(2, new SentryGoal(this, new SlimeAttackGoal(this)), true);
        GoalSelector.AddGoal(3, new SentryGoal(this, new SlimeRandomDirectionGoal(this)), true);
        GoalSelector.AddGoal(5, new SentryGoal(this, new SlimeKeepOnJumpingGoal(this)), true);
        TargetSelector.AddGoal(1, new MobNearestPlayerTargetGoal(this), true);
    }

    public override void RegisterAttributes()
    {
        base.RegisterAttributes();
        GetAttribute(SharedMonsterAttributes.MaxHealth).SetBaseValue(Health);
        GetAttribute(SharedMonsterAttributes.MovementSpeed).SetBaseValue(HopSpeed);
    }

    public override void Tick()
    {
        if (!Level.IsClientSide)
            Watch();
        base.Tick();
    }

    public override void JumpFromGround()
    {
        if (IsAwake)
            base.JumpFromGround();
    }

    public override void Push(Entity entity)
    {
        base.Push(entity);
        if (entity is LivingEntity target and not Sentry)
            Burst(target);
    }

    public override void PlayerTouch(Player player)
    {
        if (!player.Abilities.Instabuild && !player.IsSpectator())
            Burst(player);
    }

    public override void HandleEntityEvent(byte @event, int data)
    {
        if (@event == BurstEvent)
            AddSmoke();
        else
            base.HandleEntityEvent(@event, data);
    }

    public override ResourceLocation GetDefaultLootTable() => Kind.Loot;

    public override float GetSoundVolume() => Volume;

    public override SoundEvent GetAmbientSound() => Kind.Voice.Ambient;

    public override SoundEvent GetHurtSound(DamageSource source) => Kind.Voice.Hurt;

    public override SoundEvent GetDeathSound() => Kind.Voice.Death;

    public override SoundEvent GetSquishSound() => DungeonMonsters.SentryJump;

    public override SoundEvent GetJumpSound() => DungeonMonsters.SentrySquish;

    public override ParticleType GetParticleType() => DungeonMonsters.SentryChips;

    private void Watch()
    {
        if (Level.GetNearestPlayer(X, Y, Z, WakeRange, false, WakeRange) == null)
            IsAwake = false;
        else if (!IsAwake && ++_spottedTicks > WakeTicks)
            IsAwake = true;
    }

    private void Burst(LivingEntity target)
    {
        if (Level.IsClientSide || !IsAwake || TickCount <= ArmingTicks || !IsAlive() ||
            DistanceToSqr(target) >= Reach || !CanSee(target) || !target.Hurt(DamageSource.CreateMobAttack(this), 1.0f))
            return;
        target.Push(Shove, Lift, Shove);
        target.HurtMarked = true;
        Level.Explode(this, X, Y, Z, Blast, false, Level.GetGameRules().GetBoolean((int)GameRulesRule.Mobgriefing),
            false, false, false, -1.0f);
        Level.BroadcastEntityEvent(this, BurstEvent, 0);
        DoEnchantDamageEffects(this, target);
        Remove();
    }

    private void AddSmoke()
    {
        for (int i = 0; i < Smoke; ++i)
        {
            float turn = Random.NextFloat() * MathF.Tau;
            Level.AddParticle(ParticleType.ParticleExplode, X + Random.NextFloat() * SmokeSpread, Y + 0.5,
                Z + Random.NextFloat() * SmokeSpread, -Mth.Sin(turn) * SmokeSpeed, SmokeRise,
                Mth.Cos(turn) * SmokeSpeed, System.Array.Empty<int>());
        }
    }
}
