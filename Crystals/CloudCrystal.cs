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
            Chill(target, "cloud_crystal", MobTag.Fiery.Contains(target) ? FireMobDamage : Damage);
        return true;
    }
}
