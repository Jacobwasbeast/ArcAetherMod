using System;
using Arc.Api.Tags;
using ArcAether.Accessories;
using ArcAether.Mobs.Goals;
using ArcAether.Mobs.Mounts;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Goals.Targeting;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;
using ConsolesForever.Util.Math;
using ConsolesForever.Util.Text;

using ArcAether.Banners;

namespace ArcAether.Mobs.Monsters.Swets;

public abstract class Swet : DaylightMonster
{
    private const string SavedDissolved = "WaterDamageScale";
    private const byte DissolvedEvent = 60;
    private const byte SplashEvent = 70;
    private const double Health = 12.0;
    private const double HopSpeed = 0.4;
    private const double Sight = 14.0;
    private const double Steadiness = 0.5;
    private const float RiddenPace = 0.21f;
    private const float RiddenDrift = 0.25f;
    private const float FreeDrift = 0.02f;
    private const float RiddenStep = 1.0f;
    private const float FreeStep = 0.5f;
    private const float RiddenJump = 0.5f;
    private const float FreeJump = 0.325f;
    private const double RiddenHop = 0.42;
    private const double RiddenLeap = 1.2;
    private const double SeatRise = 0.475;
    private const float DissolvePerTick = 0.02f;
    private const float Dissolved = 0.9f;
    private const int HoverTicks = 10;
    private const double HoverLift = 0.07;
    private const double HoverPush = 1.2;
    private const double HoverFall = 0.05;
    private const float SquishVolume = 0.4f;
    private const float SwallowVolume = 0.5f;
    private const int Splashes = 10;
    private const int TargetOdds = 10;

    private static readonly Tag<Item> s_calming = TagRegistry.Item(AetherRegistry.Id("pacifies_swets"));

    private static EntityDataAccessor<bool> s_isInAir;
    private static EntityDataAccessor<float> s_dissolved;

    private readonly Reins _reins = new();

    private int _hover;

    protected Swet(Level level) : base(level) => MoveControl = new SwetMoveControl(this);

    internal SwetSquash Squash { get; } = new();

    internal bool WasOnGround { get; private set; }

    internal float Remaining => 1.0f - DissolvedShare;

    internal LivingEntity Prey =>
        GetPassengers() is { Count: > 0 } passengers && passengers[0].TryGetTarget(out Entity first)
            ? first as LivingEntity
            : null;

    internal bool IsFriendly => GetControllingPassenger() != null;

    internal bool IsInAir
    {
        get => EntityData.Get(s_isInAir);
        private set => EntityData.Set(s_isInAir, value, true);
    }

    private LivingEntity Rider => GetControllingPassenger() as LivingEntity;

    private float DissolvedShare
    {
        get => EntityData.Get(s_dissolved);
        set
        {
            EntityData.Set(s_dissolved, value, true);
            FitSize();
        }
    }

    internal static void DefineData(ulong type)
    {
        s_isInAir = SynchedEntityData.DefineId(type, EntityType.Monster, EntityDataSerializers.Boolean);
        s_dissolved = SynchedEntityData.DefineId(type, EntityType.Monster, EntityDataSerializers.Float);
    }

    internal static bool IsFriendTo(Entity entity) =>
        entity is Player player && WornAccessories.HasAny(player, s_calming);

    internal static bool IsPrey(Entity entity) =>
        entity is Player { Abilities.Invulnerable: false } && !IsFriendTo(entity) &&
        entity.GetRootVehicle() is not Swet;

    internal void Swallow(LivingEntity prey)
    {
        PlaySound(AetherMonsters.SwetAttack, SwallowVolume, (Random.NextFloat() - Random.NextFloat()) * 0.2f + 1.0f);
        prey.SetRot(YRot, XRot);
        prey.YBodyRot = YRot;
        prey.YHeadRot = YRot;
        Xd = prey.Xd;
        Yd = prey.Yd;
        Zd = prey.Zd;
        prey.StartRiding(this, true);
    }

    internal void PlayJump() =>
        PlaySound(AetherMonsters.SwetJump, 1.0f, ((Random.NextFloat() - Random.NextFloat()) * 0.2f + 1.0f) * 0.8f);

    internal void Vanish()
    {
        Level.BroadcastEntityEvent(this, SplashEvent, 0);
        Remove();
    }

    public override void DefineSynchedData()
    {
        base.DefineSynchedData();
        EntityData.Define(s_isInAir, false);
        EntityData.Define(s_dissolved, 0.0f);
    }

    public override void OnSyncedDataUpdated(EntityDataAccessorBase accessor)
    {
        base.OnSyncedDataUpdated(accessor);
        if (accessor.Id == s_dissolved.Id)
            FitSize();
    }

    public override void RegisterGoals()
    {
        GoalSelector.AddGoal(0, new SwetSwallowGoal(this), true);
        GoalSelector.AddGoal(1, new SwetHuntGoal(this), true);
        GoalSelector.AddGoal(2, new SwetRoamGoal(this), true);
        GoalSelector.AddGoal(4, new SwetHopGoal(this), true);
        TargetSelector.AddGoal(1,
            new NearestAttackableTargetGoal(this, typeof(Player), TargetOdds, true, false,
                new PreyFilter(IsPrey), false, false), true);
    }

    public override void RegisterAttributes()
    {
        base.RegisterAttributes();
        GetAttribute(SharedMonsterAttributes.MaxHealth).SetBaseValue(Health);
        GetAttribute(SharedMonsterAttributes.MovementSpeed).SetBaseValue(HopSpeed);
        GetAttribute(SharedMonsterAttributes.FollowRange).SetBaseValue(Sight);
        GetAttribute(SharedMonsterAttributes.KnockbackResistance).SetBaseValue(Steadiness);
    }

    public override bool CheckSpawnRules() =>
        IsOnGrass && base.CheckSpawnRules() && AetherMonsters.Surface.HasRoom(Level) &&
        !SwetBanner.IsNear(Level, new BlockPos(this));

    public override int GetMaxSpawnClusterSize() => 1;

    public override void Tick()
    {
        if (IsInWaterRainOrBubble())
            Dissolve();
        if (Rider is { } rider && !Level.IsClientSide)
            Pilots.KeepAloft(rider);
        base.Tick();
        Hover();
        if (Level.IsClientSide)
            TickLooks();
        else
            TickLanding();
        WasOnGround = OnGround;
        if (IsFriendly)
            FallDistance = 0.0f;
    }

    public override void AiStep()
    {
        base.AiStep();
        if (GetTarget() is { } target && (Prey != null || !IsPrey(target)))
            SetTarget(null);
    }

    public override void Travel(float strafe, float lift, float forward)
    {
        LivingEntity rider = Rider;
        MaxUpStep = rider == null ? FreeStep : RiddenStep;
        FlyingSpeed = rider == null ? FreeDrift : Pace * RiddenPace * RiddenDrift;
        if (rider == null)
        {
            base.Travel(strafe, lift, forward);
            return;
        }

        _reins.Face(this, rider);
        if (OnGround)
            _reins.EndLeap();
        bool isLeaping = rider.Jumping && OnGround && _reins.Leap(this, RiddenLeap);
        if (_reins.Steer(this, rider, Pace * RiddenPace, out float sideways, out float ahead))
            base.Travel(sideways, lift, ahead);
        UpdateModelAnimation();
        if (OnGround && !isLeaping && (Xd != 0.0 || Zd != 0.0))
            Yd = RiddenHop;
    }

    public override bool MobInteract(Player player, InteractionHand hand)
    {
        if (Prey != null || DissolvedShare > 0.0f || !IsFriendTo(player))
            return base.MobInteract(player, hand);
        if (!Level.IsClientSide)
            Swallow(player);
        return true;
    }

    public override string GetInteractTooltip(EntityTooltipDataHolder holder) =>
        Prey == null && DissolvedShare <= 0.0f && IsFriendTo(holder.Player)
            ? StringId.TooltipsMount
            : base.GetInteractTooltip(holder);

    public override Entity GetControllingPassenger() => IsFriendTo(Prey) ? Prey : null;

    public override bool CanBeControlledByRider() => IsFriendly;

    public override double GetRideHeight() => BbHeight + SeatRise;

    public override float GetJumpPower() => IsFriendly ? RiddenJump : FreeJump;

    public override int GetMaxHeadXRot() => 0;

    public override void HandleEntityEvent(byte id, int data)
    {
        if (id == SplashEvent)
            Splash();
        else
            base.HandleEntityEvent(id, data);
    }

    public override void AddAdditonalSaveData(CompoundTag tag)
    {
        base.AddAdditonalSaveData(tag);
        tag.PutFloat(SavedDissolved, DissolvedShare);
    }

    public override void ReadAdditionalSaveData(CompoundTag tag)
    {
        base.ReadAdditionalSaveData(tag);
        DissolvedShare = tag.GetFloat(SavedDissolved);
    }

    private void FitSize() => SetSize(Kind.Width * Remaining, Kind.Height * Remaining);

    private void Dissolve()
    {
        if (Level.IsClientSide)
        {
            Splash();
            return;
        }

        DissolvedShare += DissolvePerTick;
        if (DissolvedShare < Dissolved)
            return;
        Level.BroadcastEntityEvent(this, DissolvedEvent, 0);
        Remove();
    }

    private void Hover()
    {
        if (OnGround)
        {
            _hover = HoverTicks;
            return;
        }

        if (Yd >= HoverFall || _hover <= 0)
            return;
        Xd *= HoverPush;
        Yd = HoverLift;
        Zd *= HoverPush;
        --_hover;
    }

    private void TickLooks()
    {
        Squash.Tick(IsInAir);
        if (Prey == null)
            Level.AddParticle(ParticleType.ParticleSplash, X + (Random.NextFloat() - Random.NextFloat()) * 0.3,
                Y + BbHeight - 0.25, Z + (Random.NextFloat() - Random.NextFloat()) * 0.3, 0.0, 0.0, 0.0,
                System.Array.Empty<int>());
    }

    private void TickLanding()
    {
        if (OnGround && !WasOnGround)
            PlaySound(AetherMonsters.SwetSquish, SquishVolume,
                ((Random.NextFloat() - Random.NextFloat()) * 0.2f + 1.0f) / 0.8f);
        if (!IsNoAi() && IsInAir == OnGround)
            IsInAir = !OnGround;
    }

    private void Splash()
    {
        for (int i = 0; i < Splashes; ++i)
        {
            float angle = Random.NextFloat() * MathF.Tau;
            float distance = Random.NextFloat() * Squash.GetWidth(1.0f) + 0.25f;
            double height = Random.NextFloat() * Squash.GetHeight(1.0f) - Random.NextGaussian() * 0.2;
            double x = Mth.Sin(angle) * distance;
            double z = Mth.Cos(angle) * distance;
            Level.AddParticle(ParticleType.ParticleSplash, X + x, Y + height, Z + z, x * 1.5 + Xd, 4.0, z * 1.5 + Zd,
                System.Array.Empty<int>());
        }
    }
}
