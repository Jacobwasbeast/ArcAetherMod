using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;
using ConsolesForever.Server.Players;
using ConsolesForever.Util.Math;
using System;
using System.Collections.Generic;

namespace ArcAether.Parachutes;

public sealed class Parachute : Entity
{
    private const float Size = 1.0f;
    private const float SeatDepth = 0.35f;
    private const float Speed = 0.03f;
    private const float SidewaysShare = 0.5f;
    private const float BackwardsShare = 0.25f;
    private const double Drag = 0.91;
    private const double FallDrag = 0.98;
    private const double Gravity = 0.08;
    private const double MostFall = -0.25;
    private const double StepOut = 0.5;
    private const double PuffSpeed = 0.02;
    private const double PuffReach = 10.0;

    private readonly ParachuteKind _kind;

    internal Parachute(Level level, ParachuteKind kind) : base(level, true)
    {
        _kind = kind;
        FjDerivedCtorCalls();
        SetSize(Size, Size);
        BlocksBuilding = true;
    }

    public override ulong GetType() => _kind.Type.GetGameType();

    public override void DefineSynchedData()
    {
    }

    public override bool IsAttackable() => false;

    public override bool IsPickable() => !Removed;

    public override bool DisplayFireAnimation() => false;

    public override double GetRideHeight() => Size + SeatDepth;

    public override Entity GetControllingPassenger()
    {
        List<WeakReference<Entity>> passengers = GetPassengers();
        return passengers.Count > 0 && passengers[0].TryGetTarget(out Entity rider) ? rider : null;
    }

    public override void Tick()
    {
        base.Tick();
        if (GetControllingPassenger() is not LivingEntity rider)
        {
            if (!Level.IsClientSide)
                Remove();
            return;
        }

        FallDistance = 0.0f;
        rider.FallDistance = 0.0f;
        if (Level.IsClientSide)
            Puff();
        else
            KeepAloft(rider);
        if (IsControlledByLocalInstance())
            Glide(rider);
        if (!Level.IsClientSide && (OnGround || IsInWater() || IsInLava()))
            Land();
    }

    public override bool GetDismountLocationForPassenger(LivingEntity passenger, ref double x, ref double y,
        ref double z)
    {
        x = X;
        y = Y + StepOut;
        z = Z;
        AABB room = passenger.BoundingBox.Move(x - passenger.X, y - passenger.Y, z - passenger.Z);
        if (Level.GetCollisionAABBs(passenger, room, false, false, false).Count == 0)
            return true;
        Direction direction = GetMotionDirection();
        x -= direction.StepX * StepOut;
        y += StepOut;
        z -= direction.StepZ * StepOut;
        return true;
    }

    public override void AddAdditonalSaveData(CompoundTag tag)
    {
    }

    public override void ReadAdditionalSaveData(CompoundTag tag)
    {
    }

    private static void KeepAloft(LivingEntity rider)
    {
        if (rider is not ServerPlayer { Connection: not null } pilot)
            return;
        pilot.Connection.AboveGroundTickCount = 0;
        pilot.Connection.AboveGroundVehicleTickCount = 0;
    }

    private void Glide(LivingEntity rider)
    {
        SetRot(rider.YRot, rider.XRot * SidewaysShare);
        YRotO = YRot;
        float forward = rider.Zza > 0.0f ? rider.Zza : rider.Zza * BackwardsShare;
        MoveRelative(rider.Xxa * SidewaysShare, rider.Yya, forward, Speed);
        Move(MoverType.Self, Xd, Yd, Zd, false);
        Xd *= Drag;
        Yd = Math.Max((Yd - Gravity) * FallDrag, MostFall);
        Zd *= Drag;
    }

    private void Land()
    {
        EjectPassengers();
        Remove();
    }

    private void Puff()
    {
        double xd = Random.NextGaussian() * PuffSpeed;
        double yd = Random.NextGaussian() * PuffSpeed;
        double zd = Random.NextGaussian() * PuffSpeed;
        Level.AddParticle(ParticleType.ParticleExplode,
            X + (Random.NextFloat() * 2.0 - 1.0) * BbWidth - xd * PuffReach,
            Y + Random.NextFloat() * BbHeight - yd * PuffReach,
            Z + (Random.NextFloat() * 2.0 - 1.0) * BbWidth - zd * PuffReach, xd, yd, zd, Array.Empty<int>());
    }
}
