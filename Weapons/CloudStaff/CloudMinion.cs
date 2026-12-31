using System;
using ArcAether.Crystals;
using ArcAether.Mobs;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Damage;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;
using ConsolesForever.Util.Math;

namespace ArcAether.Weapons.CloudStaff;

public sealed class CloudMinion : FlyingMob
{
    private const byte VanishEvent = 70;
    private const int ServiceTicks = 3600;
    private const int VanishPuffs = 20;
    private const double Health = 1.0;
    private const float FollowDistance = 2.0f;
    private const double ShoulderReach = 1.05;
    private const double ShoulderHeight = 1.0;
    private const double ShoulderSlack = 0.4;
    private const double Settle = 0.65;
    private const double LongestStride = 1.5;
    private const double StrideShare = 3.25;
    private const float QuarterTurn = 90.0f;
    private const float AimSpread = 2.0f;
    private const float ShootVolume = 0.75f;
    private const float PitchSpread = 0.2f;

    private static EntityDataAccessor<int> s_owner;
    private static EntityDataAccessor<bool> s_isRight;

    private int _ticksLeft = ServiceTicks;
    private double _targetX;
    private double _targetY;
    private double _targetZ;

    public CloudMinion(Level level) : base(level)
    {
        FjDerivedCtorCalls();
        SetSize(CloudStaffs.MinionKind.Width, CloudStaffs.MinionKind.Height);
        NoPhysics = true;
    }

    internal CloudMinion(Player owner, bool isRight) : this(owner.Level)
    {
        EntityData.Set(s_owner, owner.Id, true);
        EntityData.Set(s_isRight, isRight, true);
        Aim(owner);
        MoveTo(_targetX, _targetY, _targetZ, owner.YRot, owner.XRot);
    }

    internal bool IsAiming { get; set; }

    private bool IsRight => EntityData.Get(s_isRight);

    private bool IsAtShoulder => DistanceToSqr(_targetX, _targetY, _targetZ) < ShoulderSlack * ShoulderSlack;

    internal static void DefineData()
    {
        ulong type = CloudStaffs.MinionKind.GameType;
        s_owner = SynchedEntityData.DefineId(type, EntityType.FlyingMob, EntityDataSerializers.Int);
        s_isRight = SynchedEntityData.DefineId(type, EntityType.FlyingMob, EntityDataSerializers.Boolean);
    }

    public override ulong GetType() => CloudStaffs.MinionKind.GameType;

    public override void DefineSynchedData()
    {
        base.DefineSynchedData();
        EntityData.Define(s_owner, 0);
        EntityData.Define(s_isRight, true);
    }

    public override void RegisterAttributes()
    {
        base.RegisterAttributes();
        GetAttribute(SharedMonsterAttributes.MaxHealth).SetBaseValue(Health);
    }

    public override void Tick()
    {
        base.Tick();
        if (Level.GetEntity(EntityData.Get(s_owner)) is not Player owner)
        {
            if (!Level.IsClientSide)
                Remove();
            return;
        }

        if (!Level.IsClientSide && (--_ticksLeft <= 0 || !owner.IsAlive()))
        {
            Level.BroadcastEntityEvent(this, VanishEvent, 0);
            Remove();
            return;
        }

        Follow(owner);
    }

    public override void HandleEntityEvent(byte @event, int data)
    {
        if (@event == VanishEvent)
            Puffs.Surround(this, VanishPuffs);
        else
            base.HandleEntityEvent(@event, data);
    }

    public override void LerpTo(double x, double y, double z, float yRot, float xRot, int steps, bool teleport)
    {
    }

    public override void LerpMotion(double xd, double yd, double zd)
    {
    }

    public override void PushEntities()
    {
    }

    public override bool IsPickable() => false;

    public override bool CanRide(Entity vehicle) => false;

    public override bool Hurt(DamageSource source, float damage) => false;

    internal bool IsServing(Player player) => !Removed && EntityData.Get(s_owner) == player.Id;

    internal void Dismiss() => _ticksLeft = 0;

    private void Follow(Player owner)
    {
        Aim(owner);
        YRot = owner.YRot + (IsRight ? 1.0f : -1.0f);
        XRot = owner.XRot;
        YHeadRot = owner.YHeadRot;
        YBodyRot = YRot;
        if (!IsAtShoulder)
        {
            Approach();
            return;
        }

        Xd *= Settle;
        Yd *= Settle;
        Zd *= Settle;
        if (IsAiming)
            Shoot(owner);
    }

    private void Aim(Player owner)
    {
        _targetX = owner.X;
        _targetY = owner.Y + ShoulderHeight;
        _targetZ = owner.Z;
        if (DistanceTo(owner) > FollowDistance)
            return;
        float turn = -(owner.YRot + (IsRight ? -QuarterTurn : QuarterTurn)) * Mth.DegToRad;
        _targetX += Math.Sin(turn) * ShoulderReach;
        _targetZ += Math.Cos(turn) * ShoulderReach;
    }

    private void Approach()
    {
        double x = _targetX - X;
        double y = _targetY - Y;
        double z = _targetZ - Z;
        double stride = Math.Min(Math.Sqrt(x * x + y * y + z * z), LongestStride);
        Xd = (Xd * stride + x / StrideShare) * 0.5;
        Yd = (Yd * stride + y / StrideShare) * 0.5;
        Zd = (Zd * stride + z / StrideShare) * 0.5;
    }

    private void Shoot(Player owner)
    {
        IsAiming = false;
        var crystal = new CloudCrystal(Level, owner);
        crystal.SetPos(X, Y, Z);
        crystal.ShootFromRotation(this, XRot, YRot + (IsRight ? AimSpread : -AimSpread), 0.0f, 1.0f, 1.0f);
        Level.AddEntity(crystal);
        PlaySound(CloudStaffs.MinionShoot, ShootVolume,
            (Random.NextFloat() - Random.NextFloat()) * PitchSpread + 1.0f);
    }
}
