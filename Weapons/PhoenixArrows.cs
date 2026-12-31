using System;
using Arc.Api.Attachments;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Projectiles;
using ConsolesForever.Items;
using ConsolesForever.Items.Enchantments;

namespace ArcAether.Weapons;

internal static class PhoenixArrows
{
    private const string SecondsTag = "FireTime";
    private const int BurnSeconds = 20;
    private const int FlameBurnSeconds = 40;
    private const int FlightFlames = 2;
    private const int GroundInterval = 5;
    private const double SideSpread = 0.2;
    private const double HeightSpread = 1.0 / 3.0;

    private static AttachmentType<int> s_seconds;

    internal static void Register() => s_seconds = AttachmentRegistry.Create<int>(AetherRegistry.Id("phoenix_arrow"))
        .Persistent((tag, seconds) => tag.PutInt(SecondsTag, seconds), tag => tag.GetInt(SecondsTag))
        .Synced((buffer, seconds) => buffer.WriteInt(seconds), buffer => buffer.ReadInt()).Register();

    internal static bool Is(Entity arrow) => arrow.Attachments().Has(s_seconds);

    internal static void Light(AbstractRotatedItemProjectile arrow, Entity shooter)
    {
        if (shooter is not LivingEntity archer || archer.UseItem.GetItem() is not PhoenixBowItem)
            return;
        bool hasFlame =
            EnchantmentHelper.GetItemEnchantmentLevel(Enchantments.FlamingArrows, archer.UseItem) > 0;
        arrow.Attachments().Set(s_seconds, hasFlame ? FlameBurnSeconds : BurnSeconds);
    }

    internal static void Hit(Arrow arrow, Entity target)
    {
        if (!arrow.Level.IsClientSide && Is(arrow) &&
            !EntityType.ETYPEDerivedFrom(EntityType.EnderMan, target.GetType()))
            target.SetSecondsOnFire(arrow.Attachments().Get(s_seconds));
    }

    internal static void Trail(AbstractRotatedItemProjectile arrow)
    {
        if (!arrow.Level.IsClientSide || !Is(arrow) ||
            arrow.InGround && arrow.InGroundTime % GroundInterval != 0)
            return;
        for (int i = arrow.InGround ? 1 : FlightFlames; i > 0; --i)
            arrow.Level.AddParticle(ParticleType.ParticleFlame, arrow.X + arrow.Random.NextGaussian() * SideSpread,
                arrow.Y + arrow.Random.NextGaussian() * HeightSpread,
                arrow.Z + arrow.Random.NextGaussian() * SideSpread, 0.0, 0.0, 0.0, Array.Empty<int>());
    }
}
