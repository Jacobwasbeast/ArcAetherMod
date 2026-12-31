using System;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Items.Enchantments;

namespace ArcAether.Armour;

internal sealed class PhoenixArmour : ArmourAbility
{
    private const float Push = 0.04f;
    private const float Boost = 1.75f;
    private const float RisingBoost = 1.5f;
    private const float RisingBoostPerStrider = 0.05f;
    private const double LavaSink = 0.02;
    private const int MostStrider = 3;
    private const double SideSpread = 0.2;
    private const double HeightSpread = 1.0 / 3.0;

    internal override bool StopsFire => true;

    internal override void Tick(LivingEntity wearer)
    {
        wearer.ClearFire();
        if (wearer.Level.IsClientSide)
            wearer.Level.AddParticle(ParticleType.ParticleFlame, wearer.X + wearer.Random.NextGaussian() * SideSpread,
                wearer.Y + wearer.Random.NextGaussian() * HeightSpread,
                wearer.Z + wearer.Random.NextGaussian() * SideSpread, 0.0, 0.0, 0.0, Array.Empty<int>());
        if (!wearer.IsInLava())
            return;
        wearer.FallDistance = 0.0f;
        if (WornArmour.Steers(wearer))
            Swim(wearer);
    }

    private static void Swim(LivingEntity wearer)
    {
        int strider = Math.Min(EnchantmentHelper.GetDepthStrider(wearer), MostStrider);
        WearerMotion motion = WearerMotion.Of(wearer);
        if (wearer.Yd + LavaSink > 0.0 || wearer.IsSneaking())
            wearer.Yd = (wearer.Yd + LavaSink) * (RisingBoost + strider * RisingBoostPerStrider) * motion.Deepen() -
                        LavaSink;
        wearer.MoveRelative(wearer.Xxa, wearer.Yya, wearer.Zza, Push * (Boost + strider) * motion.Deepen());
    }
}
