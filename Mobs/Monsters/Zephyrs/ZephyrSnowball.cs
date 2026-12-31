using System;
using ArcAether.Armour;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Entities.Projectiles;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;

namespace ArcAether.Mobs.Monsters.Zephyrs;

public sealed class ZephyrSnowball : Fireball
{
    internal const float Width = 1.0f;

    private const string AirTag = "TicksInAir";
    private const int MostAirTicks = 400;
    private const double Thrust = 0.1;
    private const double Lift = 0.5;
    private const double Shove = 1.5;
    private const float ShieldWear = 3.0f;

    private int _airTicks;

    public ZephyrSnowball(Level level) : base(level) => FjDerivedCtorCalls();

    internal ZephyrSnowball(Zephyr owner, Vec3 from, Vec3 towards) : base(owner.Level, from.X, from.Y, from.Z,
        towards.X, towards.Y, towards.Z)
    {
        FjDerivedCtorCalls();
        Owner = owner;
        Xd = PowerX;
        Yd = PowerY;
        Zd = PowerZ;
    }

    public override ulong GetType() => AetherMonsters.ZephyrSnowball.GetGameType();

    public override bool ShouldBurn() => false;

    public override ParticleType GetTrailParticleType() => AetherMonsters.ZephyrSnowflake;

    public override void Tick()
    {
        double speed = Math.Sqrt(Xd * Xd + Yd * Yd + Zd * Zd);
        if (speed > 0.0)
        {
            PowerX = Xd / speed * Thrust;
            PowerY = Yd / speed * Thrust;
            PowerZ = Zd / speed * Thrust;
        }

        base.Tick();
        if (!Level.IsClientSide && ++_airTicks > MostAirTicks)
            Remove();
    }

    public override void OnHit(HitResult result)
    {
        if (Level.IsClientSide)
            return;
        if (result.Entity is LivingEntity target && !WornArmour.HasAny(target, ArmourMetal.Sentry))
            Shoulder(target);
        Remove();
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

    private void Shoulder(LivingEntity target)
    {
        if (target is Player player && player.IsBlocking())
        {
            player.HurtCurrentlyUsedShield(ShieldWear);
            return;
        }

        target.Xd += Xd * Shove;
        target.Yd += Lift;
        target.Zd += Zd * Shove;
        target.HurtMarked = true;
    }
}
