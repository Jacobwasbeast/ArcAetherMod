using ArcAether.Mobs.Monsters.Dungeons;
using ConsolesForever.Client.Models.Monsters;
using ConsolesForever.Client.Renderer.Entities;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Core;
using ConsolesForever.Entities;

namespace ArcAether.Rendering.Mobs;

internal sealed class SentryRenderer : MobRenderer
{
    private const float Shadow = 0.3f;
    private const float Size = 1.758f;

    private static readonly ResourceLocation s_asleep = MobTextures.Find("sentry/sentry");
    private static readonly ResourceLocation s_awake = MobTextures.Find("sentry/sentry_lit");

    internal SentryRenderer(EntityRenderDispatcher dispatcher) : base(dispatcher, new SlimeModel(0), Shadow) =>
        AddLayer(new GlowLayer(this, "sentry/eye", entity => entity is Sentry { IsAwake: true }));

    public override ResourceLocation GetTextureLocation(Entity entity) =>
        ((Sentry)entity).IsAwake ? s_awake : s_asleep;

    public override void Scale(LivingEntity entity, float partialTicks) => GlStateManager.Scalef(Size, Size, Size);
}
