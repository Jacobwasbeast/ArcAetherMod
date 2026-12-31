using Arc.Api.Attachments;
using Arc.Api.Util;
using ArcAether.Combat;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Effects;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;

namespace ArcAether.Effects;

public sealed class InebriationEffect : MobEffect
{
    internal const int HurtInterval = 50;

    private const int Tint = 0x51297B;
    private const float Damage = 1.0f;
    private const float HeadHeight = 0.8f;

    private static AttachmentType<Stagger> s_stagger;

    private readonly int[] _crumbs = { Item.GetId(Item.ByRegistryName("minecraft:purple_dye")) };

    internal InebriationEffect() : base(true, MinecraftColours.Rgb(Tint))
    {
    }

    internal static void RegisterStagger() =>
        s_stagger = AttachmentRegistry.Create<Stagger>(AetherRegistry.Id("stagger")).Register();

    public override bool IsDurationEffectTick(int duration, int amplifier) => true;

    public override void ApplyEffectTick(LivingEntity entity, int amplifier)
    {
        if (entity is not Player { Abilities: { Instabuild: true, Flying: true } })
            GetStagger(entity).Sway(entity);
        if (entity.Level.IsClientSide)
            return;
        if (entity.GetEffect(this) is { } drink && drink.Duration % HurtInterval == 0)
            entity.Hurt(AetherHarm.Inebriation, Damage);
        entity.Level.SendParticles(ParticleType.ParticleIconCrack, entity.X, entity.Y + entity.BbHeight * HeadHeight,
            entity.Z, 1, 0.0, 0.0, 0.0, 0.0, _crumbs);
    }

    private static Stagger GetStagger(LivingEntity entity)
    {
        if (!entity.Attachments().Has(s_stagger))
            entity.Attachments().Set(s_stagger, new Stagger());
        return entity.Attachments().Get(s_stagger);
    }
}
