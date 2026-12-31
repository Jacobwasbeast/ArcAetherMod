using System;
using ConsolesForever.Client.Renderer.Entities;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Entities;

namespace ArcAether.Rendering.Mobs;

internal sealed class AerbunnyRenderer : CreatureRenderer
{
    private const float Shadow = 0.3f;
    private const float YoungScale = 0.5f;
    private const float Drop = 0.2f;
    private const float TiltPerSpeed = 30.0f;
    private const float MostTilt = 15.0f;

    internal AerbunnyRenderer(EntityRenderDispatcher dispatcher) : base(dispatcher, new AerbunnyModel(), Shadow,
        "aerbunny/aerbunny")
    {
    }

    public override void Scale(LivingEntity entity, float partialTicks)
    {
        if (entity.IsBaby())
            GlStateManager.Scalef(YoungScale, YoungScale, YoungScale);
        GlStateManager.Translatef(0.0f, Drop, 0.0f);
    }

    public override void SetupRotations(LivingEntity entity, float ageInTicks, float rotationYaw, float partialTicks)
    {
        base.SetupRotations(entity, ageInTicks, rotationYaw, partialTicks);
        if (!entity.OnGround)
        {
            GlStateManager.Rotatef(Math.Clamp((float)entity.Yd * TiltPerSpeed, -MostTilt, MostTilt), -1.0f, 0.0f,
                0.0f);
        }
    }
}
