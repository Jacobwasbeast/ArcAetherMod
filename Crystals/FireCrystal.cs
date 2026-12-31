using System;
using Arc.Api.Entity;
using ArcAether.Combat;
using ArcAether.Mobs.Monsters.Bosses;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;
using ConsolesForever.Util.Math;

namespace ArcAether.Crystals;

public sealed class FireCrystal : BouncingCrystal
{
    private const float Damage = 15.0f;
    private const int BurnSeconds = 6;
    private const double Pace = 0.5;
    private const double Climb = 0.45;
    private const double StruckPace = 0.25;
    private const double StruckClimb = 0.15;
    private const int StruckAging = 10;

    public FireCrystal(Level level) : base(level)
    {
    }

    internal FireCrystal(LivingEntity owner) : base(owner)
    {
        SetPos(owner.X, owner.Y + 1.0, owner.Z);
        float course = Random.NextFloat() * MathF.PI * 2.0f;
        double rise = Mth.Sin(Random.NextFloat() * MathF.PI * 2.0f) * Climb;
        double pace = Pace * (1.0 - Math.Abs(rise));
        SetHeading(Mth.Sin(course) * pace, rise, -Mth.Cos(course) * pace);
        Launch();
    }

    protected override EntityTypeBase Kind => AetherCrystals.Fire;

    protected override SoundEvent ExplodeSound => AetherCrystals.FireExplode;

    protected override ParticleType Shard => ParticleType.ParticleFlame;

    public override void Tick()
    {
        if (!Level.IsClientSide && (GetOwner() is not { } owner || !owner.IsAlive() ||
                                    owner is DungeonBoss { Room.IsEmpty: true }))
        {
            Explode();
            return;
        }

        base.Tick();
    }

    internal override void Strike(LivingEntity target)
    {
        if (!target.Hurt(new AetherStrike("fire_crystal", this, GetOwner()), Damage))
            return;
        target.SetSecondsOnFire(BurnSeconds);
        Explode();
    }

    protected override void Deflect(LivingEntity striker, float amount)
    {
        Vec3 look = striker.GetLookAngle();
        SetHeading(look.X * StruckPace, look.Y * StruckClimb, look.Z * StruckPace);
        Xd = look.X;
        Yd = look.Y;
        Zd = look.Z;
        Age((int)(amount * StruckAging));
    }
}
