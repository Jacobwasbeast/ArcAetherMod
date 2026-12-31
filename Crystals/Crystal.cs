using Arc.Api.Entity;
using ArcAether.Combat;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Effects;
using ConsolesForever.Entities.Projectiles;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;
using ConsolesForever.Sounds;

namespace ArcAether.Crystals;

public abstract class Crystal : ThrowableProjectile
{
    private const string AirTag = "TicksInAir";
    private const int UsualLife = 300;
    private const int Shards = 20;
    private const double Spread = 0.25;
    private const float ExplodeVolume = 2.0f;
    private const float PitchSpread = 0.2f;
    private const float Pitch = 1.2f;
    private const float ExplodeRange = 32.0f;
    private const int WeaknessTicks = 10;

    private int _airTicks;

    protected Crystal(Level level) : base(level)
    {
        FjDerivedCtorCalls();
        SetSize(Kind.GetWidth(), Kind.GetHeight());
    }

    protected Crystal(Level level, LivingEntity owner) : base(level, owner)
    {
        FjDerivedCtorCalls();
        SetSize(Kind.GetWidth(), Kind.GetHeight());
    }

    protected abstract EntityTypeBase Kind { get; }

    protected abstract SoundEvent ExplodeSound { get; }

    protected virtual int LongestFlight => UsualLife;

    protected virtual ParticleType Shard => ParticleType.ParticleSnowShovel;

    public override ulong GetType() => Kind.GetGameType();

    public override float GetGravity() => 0.0f;

    public override bool IsOnFire() => false;

    public override void Tick()
    {
        base.Tick();
        if (!Level.IsClientSide && !Removed && ++_airTicks > LongestFlight)
            Expire();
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

    protected virtual void Expire() => Shatter();

    protected void Age(int ticks) => _airTicks += ticks;

    protected void Chill(LivingEntity target, string strike, float damage)
    {
        if (!target.Hurt(new AetherStrike(strike, this, GetOwner()), damage))
            return;
        target.AddEffect(new MobEffectInstance(MobEffects.Weakness, WeaknessTicks), GetOwner());
        Explode();
    }

    protected void Explode()
    {
        Level.PlaySound(null, X, Y, Z, ExplodeSound, SoundSource.Hostile, ExplodeVolume,
            Random.NextFloat() - Random.NextFloat() * PitchSpread + Pitch, ExplodeRange);
        Shatter();
    }

    protected void Shatter()
    {
        Level.SendParticles(Shard, X, Y, Z, Shards, Spread, Spread, Spread, 0.0,
            System.Array.Empty<int>());
        Remove();
    }
}
