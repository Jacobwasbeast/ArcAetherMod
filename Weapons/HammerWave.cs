using System;
using System.Collections.Generic;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Damage;
using ConsolesForever.Entities.Projectiles;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;

namespace ArcAether.Weapons;

public sealed class HammerWave : ThrowableProjectile
{
    internal const float Width = 0.35f;

    private const byte BurstEvent = 70;
    private const string AirTag = "TicksInAir";
    private const int MostAirTicks = 500;
    private const double TrailHeight = 0.2;
    private const double BlastRadius = 5.0;
    private const float Damage = 7.0f;
    private const double Lift = 0.6;
    private const int BurstCount = 8;

    private static EntityDataAccessor<bool> s_isJeb;

    private int _airTicks;

    public HammerWave(Level level) : base(level)
    {
        FjDerivedCtorCalls();
        SetSize(Width, Width);
    }

    internal HammerWave(Level level, LivingEntity owner) : base(level, owner)
    {
        FjDerivedCtorCalls();
        SetSize(Width, Width);
    }

    internal bool IsJeb
    {
        get => EntityData.Get(s_isJeb);
        set => EntityData.Set(s_isJeb, value, false);
    }

    internal static void DefineData() => s_isJeb = SynchedEntityData.DefineId(AetherWeapons.HammerType.GetGameType(),
        EntityType.Entity, EntityDataSerializers.Boolean);

    public override ulong GetType() => AetherWeapons.HammerType.GetGameType();

    public override float GetGravity() => 0.0f;

    public override void DefineSynchedData()
    {
        base.DefineSynchedData();
        EntityData.Define(s_isJeb, false);
    }

    public override void Tick()
    {
        base.Tick();
        if (Level.IsClientSide)
            Level.AddParticle(ParticleType.ParticleCloud, X, Y + TrailHeight, Z, 0.0, 0.0, 0.0, Array.Empty<int>());
        else if (++_airTicks > MostAirTicks)
            Remove();
    }

    public override bool OnHit(HitResult result)
    {
        if (Level.IsClientSide)
            return true;
        if (result.Entity != null)
            Launch(result.Entity);
        else
            foreach (Entity target in new List<Entity>(Level.GetEntities(this,
                         BoundingBox.Grow(BlastRadius, BlastRadius, BlastRadius), null)))
                Launch(target);
        Level.BroadcastEntityEvent(this, BurstEvent, 0);
        Remove();
        return true;
    }

    public override void HandleEntityEvent(byte @event, int data)
    {
        if (@event != BurstEvent)
        {
            base.HandleEntityEvent(@event, data);
            return;
        }

        for (int i = 0; i < BurstCount; ++i)
        {
            Burst(ParticleType.ParticleLargeExplode);
            Burst(ParticleType.ParticleSmoke);
            Burst(ParticleType.ParticleLargeSmoke);
            Burst(ParticleType.ParticleFlame);
        }
    }

    public override void AddAdditonalSaveData(CompoundTag tag)
    {
        base.AddAdditonalSaveData(tag);
        tag.PutInt(AirTag, _airTicks);
    }

    public override void ReadAdditionalSaveData(CompoundTag tag)
    {
        base.ReadAdditionalSaveData(tag);
        _airTicks = tag.GetInt(AirTag);
    }

    private void Launch(Entity target)
    {
        LivingEntity owner = GetOwner();
        if (target is not LivingEntity || target == owner || owner != null && target == owner.GetVehicle())
            return;
        target.Hurt(DamageSource.CreateThrown(this, owner), Damage);
        target.Push(Xd, Lift, Zd);
        target.HurtMarked = true;
    }

    private void Burst(ParticleType particle) =>
        Level.AddParticle(particle, X, Y, Z, 0.0, 0.0, 0.0, Array.Empty<int>());
}
