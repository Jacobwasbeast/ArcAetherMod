using System;
using Arc.Api.Entity;
using ArcAether.Combat;
using ArcAether.Weapons;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Damage;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;

namespace ArcAether.Crystals;

public sealed class ThunderCrystal : Crystal
{
    private const float Damage = 5.0f;
    private const double AirInertia = 0.99;
    private const double Momentum = 0.9 / AirInertia;
    private const double Homing = 0.02;
    private const double AimDrop = 0.1;
    private const double HitRecoil = 0.1;
    private const float HitPush = 0.25f;
    private const double StruckRecoil = 0.15;
    private const float StruckShare = 0.125f;
    private const int StruckAging = 10;
    private const int Sparks = 15;
    private const double SparkSpread = 0.2;

    private readonly LivingEntity _prey;

    public ThunderCrystal(Level level) : base(level)
    {
    }

    internal ThunderCrystal(LivingEntity owner, LivingEntity prey) : base(owner.Level, owner)
    {
        _prey = prey;
        SetPos(owner.X, owner.Y + owner.GetEyeHeight(), owner.Z);
    }

    protected override EntityTypeBase Kind => AetherCrystals.Thunder;

    protected override SoundEvent ExplodeSound => AetherCrystals.ThunderExplode;

    public override void Tick()
    {
        if (!Level.IsClientSide)
        {
            if (Level.GetDifficulty() == Difficulty.Peaceful)
            {
                Remove();
                return;
            }

            if (_prey is not { } prey || !prey.IsAlive() || GetOwner() is not { } owner || !owner.IsAlive())
            {
                Explode();
                return;
            }

            Pursue(prey);
        }

        base.Tick();
    }

    public override bool OnHit(HitResult result)
    {
        if (Level.IsClientSide || result.Entity is not LivingEntity target || target == GetOwner())
            return true;
        target.Hurt(new AetherStrike("thunder_crystal", this, GetOwner()), Damage);
        Recoil(HitRecoil, target);
        target.Knockback(this, HitPush, X - target.X, Z - target.Z);
        return true;
    }

    public override bool Hurt(DamageSource source, float amount)
    {
        if (Level.IsClientSide || Removed)
            return true;
        if (source.GetDirectEntity() is { } attacker)
        {
            Level.SendParticles(ParticleType.ParticleCrit, X, Y, Z, Sparks, SparkSpread, SparkSpread, SparkSpread, 0.0,
                System.Array.Empty<int>());
            Recoil(StruckRecoil + amount * StruckShare, attacker);
        }

        Age((int)(amount * StruckAging));
        return true;
    }

    public override bool IsPickable() => true;

    public override float GetPickRadius() => 1.0f;

    protected override void Expire()
    {
        SummonedLightning.Strike(this, GetOwner()).SpareItems();
        Explode();
    }

    private void Pursue(LivingEntity prey)
    {
        double x = prey.X - X;
        double y = prey.Y + prey.GetEyeHeight() - AimDrop - Y;
        double z = prey.Z - Z;
        double pull = Homing / Math.Max(Math.Sqrt(x * x + y * y + z * z), Homing);
        Xd = Xd * Momentum + x * pull;
        Yd = Yd * Momentum + y * pull;
        Zd = Zd * Momentum + z * pull;
    }

    private void Recoil(double strength, Entity from)
    {
        double x = X - from.X;
        double y = Y - from.Y;
        double z = Z - from.Z;
        double push = strength / Math.Max(Math.Sqrt(x * x + y * y + z * z), strength);
        Xd = Xd / 2.0 + x * push;
        Yd = Yd / 2.0 + y * push;
        Zd = Zd / 2.0 + z * push;
        HurtMarked = true;
    }
}
