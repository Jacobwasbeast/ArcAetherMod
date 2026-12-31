using Arc.Api.Util;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Effects;

namespace ArcAether.Effects;

public sealed class RemedyEffect : MobEffect
{
    private const int Tint = 0x4CC549;

    internal RemedyEffect() : base(false, MinecraftColours.Rgb(Tint))
    {
    }

    public override bool IsDurationEffectTick(int duration, int amplifier) => true;

    public override void ApplyEffectTick(LivingEntity entity, int amplifier)
    {
        if (!entity.Level.IsClientSide && entity.HasEffect(AetherEffects.Inebriation))
            entity.RemoveEffect(AetherEffects.Inebriation);
    }
}
