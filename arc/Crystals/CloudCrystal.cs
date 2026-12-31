using Arc.Api.Entity;
using ArcAether.Combat;
using ArcAether.Mobs;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Effects;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;

namespace ArcAether.Crystals;

public sealed class CloudCrystal : Crystal
{
    private const float Damage = 5.0f;
    private const float FireMobDamage = 8.0f;
    private const int WeaknessTicks = 10;

    public CloudCrystal(Level level) : base(level)
    {
    }

    internal CloudCrystal(Level level, LivingEntity owner) : base(level, owner)
    {
    }

    protected override EntityTypeBase Kind => AetherCrystals.Cloud;

    protected override SoundEvent ExplodeSound => AetherCrystals.CloudExplode;

    public override bool OnHit(HitResult result)
    {
        if (Level.IsClientSide)
            return true;
        if (result.Entity == null)
            Shatter();
        else if (result.Entity is LivingEntity target)
            Chill(target);
        return true;
    }

    private void Chill(LivingEntity target)
    {
        float damage = MobTag.Fiery.Contains(target) ? FireMobDamage : Damage;
        if (!target.Hurt(new AetherStrike("cloud_crystal", this, GetOwner()), damage))
            return;
        target.AddEffect(new MobEffectInstance(MobEffects.Weakness, WeaknessTicks), GetOwner());
        Explode();
    }
}
