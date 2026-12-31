using System;
using ArcAether.Mobs.Monsters.Zephyrs;
using ConsolesForever.Client.Renderer.Entities;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Entities;

namespace ArcAether.Rendering.Mobs;

internal sealed class ZephyrRenderer : CreatureRenderer
{
    private const float Shadow = 0.5f;
    private const float FullPuff = 38.0f;
    private const float Size = 8.0f;
    private const float Lift = 0.5f;

    internal ZephyrRenderer(EntityRenderDispatcher dispatcher) : base(dispatcher, new ZephyrModel(), Shadow,
        "zephyr/zephyr") => AddLayer(new ZephyrVeilLayer(this));

    public override void Scale(LivingEntity entity, float partialTicks)
    {
        float puff = Math.Min(((Zephyr)entity).GetPuff(partialTicks), FullPuff) / FullPuff;
        float squeeze = 1.0f / (MathF.Pow(puff, 5.0f) * 2.0f + 1.0f);
        float width = (Size + 1.0f / squeeze) * 0.5f;
        GlStateManager.Scalef(width, (Size + squeeze) * 0.5f, width);
        GlStateManager.Translatef(0.0f, Lift, 0.0f);
    }

    public override float GetBob(LivingEntity entity, float partialTicks) => ((Zephyr)entity).GetSway(partialTicks);
}
