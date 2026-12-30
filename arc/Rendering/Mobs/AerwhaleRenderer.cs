using ArcAether.Mobs.Animals;
using ConsolesForever.Client.Renderer.Entities;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Entities;

namespace ArcAether.Rendering.Mobs;

internal sealed class AerwhaleRenderer : CreatureRenderer
{
    private const float Shadow = 0.5f;
    private const float Drop = -0.5f;
    private const float Size = 2.0f;

    internal AerwhaleRenderer(EntityRenderDispatcher dispatcher) : base(dispatcher, new AerwhaleModel(), Shadow,
        "aerwhale/aerwhale")
    {
    }

    public override void Scale(LivingEntity entity, float partialTicks)
    {
        GlStateManager.Translatef(0.0f, Drop, 0.0f);
        GlStateManager.Scalef(Size, Size, Size);
    }

    public override void SetupRotations(LivingEntity entity, float ageInTicks, float rotationYaw, float partialTicks)
    {
        base.SetupRotations(entity, ageInTicks, rotationYaw, partialTicks);
        GlStateManager.Rotatef(((Aerwhale)entity).GetPitch(partialTicks), 1.0f, 0.0f, 0.0f);
    }
}
