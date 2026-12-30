using ArcAether.Mobs.Monsters;
using ConsolesForever.Client.Renderer.Entities;
using ConsolesForever.Client.Renderer.Entities.Layers;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Entities;

namespace ArcAether.Rendering.Mobs;

internal sealed class CockatriceRenderer : CreatureRenderer
{
    private const float Shadow = 0.7f;
    private const float Size = 1.8f;

    internal CockatriceRenderer(EntityRenderDispatcher dispatcher) : base(dispatcher, new BirdModel("moa"), Shadow,
        "cockatrice/cockatrice") =>
        AddLayer(new EyesLayer(this, MobTextures.Find("cockatrice/cockatrice_emissive")));

    public override void Scale(LivingEntity entity, float partialTicks) => GlStateManager.Scalef(Size, Size, Size);

    public override float GetBob(LivingEntity entity, float partialTicks) =>
        ((Cockatrice)entity).Wings.GetAngle(partialTicks);
}
