using System;
using System.Collections.Generic;
using ArcAether.Mobs.Animals;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Effects;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;
using ConsolesForever.Sounds;
using ConsolesForever.Util.Math;
using ConsolesForever.Util.Text;

namespace ArcAether.Mobs.Mounts;

public abstract class SaddledAnimal : AetherAnimal, ISaddleable, ISteadyMount
{
    private const string SavedSaddle = "Saddled";
    private const float RiddenStep = 1.0f;
    private const float WalkingStep = 0.5f;
    private const float SidewaysShare = 0.5f;
    private const float BackwardsShare = 0.25f;
    private const float PitchShare = 0.5f;
    private const float FullTurn = 360.0f;
    private const float WalkingDrift = 0.02f;
    private const float DriftShare = 0.25f;
    private const float RiddenPace = 0.625f;
    private const double SwimLift = 0.04;
    private const double JumpBoost = 0.1;
    private const double Seat = 0.25;
    private const float SaddleVolume = 0.5f;
    private const float SaddleRange = 16.0f;

    private static EntityDataAccessor<bool> s_isSaddled;
    private static EntityDataAccessor<bool> s_isGrounded;

    private bool _isLeaping;

    protected SaddledAnimal(Level level) : base(level)
    {
    }

    public bool HoldsRider => !OnGround && !IsAfloat && !IsPassenger();

    public bool IsGrounded => EntityData.Get(s_isGrounded);

    protected LivingEntity Rider => GetControllingPassenger() as LivingEntity;
    protected bool IsSinking => Rider is { } rider && rider.IsSneaking();
    protected bool IsAfloat => IsInWater() || IsInLava();

    protected virtual double SeatDepth => Seat;

    protected virtual double LeapSpeed => 1.8;
    protected virtual bool CanLeap => OnGround;
    protected virtual float RiddenSpeed => Pace * RiddenPace;
    protected virtual float DriftSpeed => Rider == null ? WalkingDrift : RiddenSpeed * DriftShare;
    protected float Pace => (float)GetAttribute(SharedMonsterAttributes.MovementSpeed).GetValue();

    internal static void DefineData(ulong type)
    {
        s_isSaddled = SynchedEntityData.DefineId(type, EntityType.Animal, EntityDataSerializers.Boolean);
        s_isGrounded = SynchedEntityData.DefineId(type, EntityType.Animal, EntityDataSerializers.Boolean);
    }

    public override void DefineSynchedData()
    {
        base.DefineSynchedData();
        EntityData.Define(s_isSaddled, false);
        EntityData.Define(s_isGrounded, true);
    }

    public override void Tick()
    {
        if (Rider is { } rider)
        {
            if (OnGround)
                _isLeaping = false;
            if (!Level.IsClientSide)
                Pilots.KeepAloft(rider);
        }

        base.Tick();
        if (Level.IsClientSide)
            return;
        if (Rider is { Jumping: true })
            SetGrounded(false);
        else if (OnGround)
            SetGrounded(true);
    }

    public override void Travel(float strafe, float lift, float forward)
    {
        LivingEntity rider = Rider;
        MaxUpStep = rider == null ? WalkingStep : RiddenStep;
        FlyingSpeed = DriftSpeed;
        if (rider == null)
        {
            base.Travel(strafe, lift, forward);
            return;
        }

        Face(rider);
        if (rider.Jumping && CanLeap)
            Rise();
        if (IsControlledByLocalInstance())
        {
            SetSpeed(RiddenSpeed);
            base.Travel(rider.Xxa * SidewaysShare, lift,
                rider.Zza > 0.0f ? rider.Zza : rider.Zza * BackwardsShare);
        }
        else if (rider is Player)
        {
            Xd = 0.0;
            Yd = 0.0;
            Zd = 0.0;
        }

        UpdateModelAnimation();
    }

    public override void JumpFromGround()
    {
        base.JumpFromGround();
        SetGrounded(false);
    }

    public override bool MobInteract(Player player, InteractionHand hand)
    {
        if (IsFood(player.GetItemInHand(hand)) || !IsSaddled() || GetPassengers().Count > 0 || player.IsSneaking())
            return base.MobInteract(player, hand);
        if (!Level.IsClientSide)
            player.StartRiding(this);
        return true;
    }

    public override string GetInteractTooltip(EntityTooltipDataHolder holder)
    {
        if (base.GetInteractTooltip(holder) is { } tooltip)
            return tooltip;
        if (IsSaddled())
            return GetPassengers().Count == 0 ? StringId.TooltipsMount : null;
        return IsSaddleable() && holder.ItemInstance.GetItem() == Items.Saddle ? StringId.TooltipsSaddle : null;
    }

    public override Entity GetControllingPassenger()
    {
        List<WeakReference<Entity>> passengers = GetPassengers();
        return IsSaddled() && passengers.Count > 0 && passengers[0].TryGetTarget(out Entity rider) &&
               rider is LivingEntity
            ? rider
            : null;
    }

    public override bool CanBeControlledByRider() => Rider != null;

    public override double GetRideHeight() => BbHeight - SeatDepth;

    public override bool RemoveWhenFarAway() => base.RemoveWhenFarAway() && !IsSaddled();

    public virtual bool IsSaddleable() => IsAlive() && !IsBaby();

    public bool IsSaddled() => EntityData.Get(s_isSaddled);

    public void EquipSaddle(bool playSound, SoundSource source)
    {
        SetSaddled(true);
        if (playSound)
            Level.PlaySound(null, X, Y, Z, Kind.Voice.Saddle, source, SaddleVolume, 1.0f, SaddleRange);
    }

    public override void DropEquipment(bool hitByPlayer, int lootingLevel)
    {
        base.DropEquipment(hitByPlayer, lootingLevel);
        if (IsSaddled())
            SpawnAtLocation(Items.Saddle, 1);
    }

    public override void AddAdditonalSaveData(CompoundTag tag)
    {
        base.AddAdditonalSaveData(tag);
        tag.PutBoolean(SavedSaddle, IsSaddled());
    }

    public override void ReadAdditionalSaveData(CompoundTag tag)
    {
        base.ReadAdditionalSaveData(tag);
        SetSaddled(tag.GetBoolean(SavedSaddle));
    }

    internal void SetSaddled(bool isSaddled) => EntityData.Set(s_isSaddled, isSaddled, true);

    protected void SetGrounded(bool isGrounded) => EntityData.Set(s_isGrounded, isGrounded, true);

    protected virtual void OnLeap()
    {
    }

    protected void EndLeap() => _isLeaping = false;

    private void Face(LivingEntity rider)
    {
        SetRot(rider.YRot % FullTurn, rider.XRot * PitchShare % FullTurn);
        YRotO = YRot;
        YBodyRot = YRot;
        YHeadRot = YRot;
    }

    private void Rise()
    {
        if (_isLeaping)
        {
            if (IsAfloat)
                Yd += SwimLift;
            return;
        }

        _isLeaping = true;
        Yd = LeapSpeed * GetBlockJumpFactor();
        if (HasEffect(MobEffects.Jump))
            Yd += JumpBoost * (GetEffect(MobEffects.Jump).Amplifier + 1);
        HasImpulse = true;
        OnLeap();
    }
}
