using ArcAether.Mobs.Monsters.Swets;
using ConsolesForever.Client.Models.Monsters;
using ConsolesForever.Client.Renderer.Entities;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Entities;

namespace ArcAether.Rendering.Mobs;

internal sealed class SwetRenderer : CreatureRenderer
{
    private const float Shadow = 0.3f;
    private const float EmptySize = 1.5f;
    private const float PreyShare = 0.75f;
    private const int CoreV = 16;

    internal SwetRenderer(EntityRenderDispatcher dispatcher, string texture) : base(dispatcher,
        new SlimeModel(CoreV), Shadow, texture) => AddLayer(new SwetOuterLayer(this));

    public override void Scale(LivingEntity entity, float partialTicks)
    {
        var swet = (Swet)entity;
        float size = swet.Remaining *
                     (swet.Prey is { } prey ? EmptySize + (prey.BbWidth + prey.BbHeight) * PreyShare : EmptySize);
        float width = swet.Squash.GetWidth(partialTicks);
        GlStateManager.Scalef(width * size, swet.Squash.GetHeight(partialTicks) * size, width * size);
        ShadowRadius = Shadow * width;
    }
}
