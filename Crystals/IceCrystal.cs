using System;
using Arc.Api.Entity;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;
using ConsolesForever.Sounds;
using ConsolesForever.Util.Math;

namespace ArcAether.Crystals;

public sealed class IceCrystal : BouncingCrystal
{
    private const string StruckTag = "Attacked";
    private const float Damage = 7.0f;
    private const int LongLife = 500;
    private const double Pace = 0.2;
    private const double StruckPace = 2.5;

    private bool _isStruck;

    public IceCrystal(Level level) : base(level)
    {
    }

    internal IceCrystal(LivingEntity owner) : base(owner)
    {
        SetPos(owner.X, owner.Y, owner.Z);
        float course = Random.NextFloat() * MathF.PI * 2.0f;
        SetHeading(Mth.Sin(course) * Pace, 0.0, -Mth.Cos(course) * Pace);
        Launch();
    }

    protected override EntityTypeBase Kind => AetherCrystals.Ice;

    protected override SoundEvent ExplodeSound => AetherCrystals.IceExplode;

    protected override int LongestFlight => LongLife;

    public override void AddAdditonalSaveData(CompoundTag tag)
    {
        base.AddAdditonalSaveData(tag);
        tag.PutBoolean(StruckTag, _isStruck);
    }

    public override void ReadAdditionalSaveData(CompoundTag tag)
    {
        base.ReadAdditionalSaveData(tag);
        _isStruck = tag.GetBoolean(StruckTag);
    }

    internal override void Strike(LivingEntity target)
    {
        if (!Removed && target != GetOwner())
            Chill(target, "ice_crystal", Damage);
    }

    protected override void Bounce(Direction side)
    {
        if (_isStruck)
            Explode();
        else
            base.Bounce(side);
    }

    protected override void Deflect(LivingEntity striker, float amount)
    {
        Vec3 look = striker.GetLookAngle();
        SetHeading(look.X * StruckPace, 0.0, look.Z * StruckPace);
        Launch();
        OwnerName = string.Empty;
        Owner = striker;
        _isStruck = true;
    }
}
