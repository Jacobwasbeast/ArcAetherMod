using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Damage;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;

namespace ArcAether.Crystals;

public abstract class BouncingCrystal : Crystal
{
    private const double AirInertia = 0.99;

    private double _headingX;
    private double _headingY;
    private double _headingZ;

    protected BouncingCrystal(Level level) : base(level)
    {
    }

    protected BouncingCrystal(LivingEntity owner) : base(owner.Level, owner)
    {
    }

    public override bool IsPickable() => true;

    public override float GetPickRadius() => 1.0f;

    public override void Tick()
    {
        base.Tick();
        Xd /= AirInertia;
        Yd /= AirInertia;
        Zd /= AirInertia;
    }

    public override bool OnHit(HitResult result)
    {
        if (Level.IsClientSide)
            return true;
        if (result.Entity == null)
            Bounce(result.Direction);
        else if (result.Entity is LivingEntity target)
            Strike(target);
        return true;
    }

    public override bool Hurt(DamageSource source, float amount)
    {
        if (Removed || source.GetEntity() is not LivingEntity striker)
            return false;
        if (Level.IsClientSide)
            return true;
        Deflect(striker, amount);
        HurtMarked = true;
        return true;
    }

    public override void AddAdditonalSaveData(CompoundTag tag)
    {
        base.AddAdditonalSaveData(tag);
        tag.PutDouble("XSpeed", _headingX);
        tag.PutDouble("YSpeed", _headingY);
        tag.PutDouble("ZSpeed", _headingZ);
    }

    public override void ReadAdditionalSaveData(CompoundTag tag)
    {
        base.ReadAdditionalSaveData(tag);
        SetHeading(tag.GetDouble("XSpeed"), tag.GetDouble("YSpeed"), tag.GetDouble("ZSpeed"));
    }

    internal abstract void Strike(LivingEntity target);

    protected abstract void Deflect(LivingEntity striker, float amount);

    protected virtual void Bounce(Direction side)
    {
        SetHeading(side.StepX == 0 ? _headingX : -_headingX, side.StepY == 0 ? _headingY : -_headingY,
            side.StepZ == 0 ? _headingZ : -_headingZ);
        Launch();
        HurtMarked = true;
    }

    protected void SetHeading(double x, double y, double z)
    {
        _headingX = x;
        _headingY = y;
        _headingZ = z;
    }

    protected void Launch()
    {
        Xd = _headingX;
        Yd = _headingY;
        Zd = _headingZ;
    }
}
