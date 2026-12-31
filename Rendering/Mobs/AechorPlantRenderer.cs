using ArcAether.Mobs.Monsters;
using ConsolesForever.Client.Renderer.Entities;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Entities;

namespace ArcAether.Rendering.Mobs;

internal sealed class AechorPlantRenderer : CreatureRenderer
{
    private const float Shadow = 0.3f;
    private const float SeedlingScale = 0.625f;
    private const float ScalePerSize = 1.0f / 6.0f;
    private const float ShadowInset = 0.25f;
    private const float Sink = 1.2f;

    internal AechorPlantRenderer(EntityRenderDispatcher dispatcher) : base(dispatcher, new AechorPlantModel(),
        Shadow, "aechor_plant/aechor_plant")
    {
    }

    public override void Scale(LivingEntity entity, float partialTicks)
    {
        float scale = SeedlingScale + ((AechorPlant)entity).Size * ScalePerSize;
        GlStateManager.Scalef(scale, scale, scale);
        GlStateManager.Translatef(0.0f, Sink, 0.0f);
        ShadowRadius = scale - ShadowInset;
    }

    public override float GetBob(LivingEntity entity, float partialTicks) =>
        ((AechorPlant)entity).GetSway(partialTicks);
}
