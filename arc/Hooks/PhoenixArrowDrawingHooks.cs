using Arc;
using ArcAether.Weapons;
using ConsolesForever.Client.Renderer.Entities.Projectiles;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Projectiles;

namespace ArcAether.Hooks;

[Mixin(typeof(TippableArrowRenderer))]
public static class PhoenixArrowDrawingHooks
{
    private static readonly ResourceLocation s_flaming = new(AetherMod.Id, "entity/projectile/flaming_arrow");

    [Inject("GetTextureLocation", At.Return)]
    public static void Choosing(TippableArrowRenderer self, Entity entity, ref CallbackInfo ci,
        ref ResourceLocation result)
    {
        if (PhoenixArrows.Is(entity) && entity is TippableArrow arrow && arrow.GetColor() <= 0)
            result = s_flaming;
    }
}
