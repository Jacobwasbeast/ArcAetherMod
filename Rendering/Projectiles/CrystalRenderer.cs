using ConsolesForever.Client.Renderer.Entities;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Core;
using ConsolesForever.Entities;

namespace ArcAether.Rendering.Projectiles;

internal sealed class CrystalRenderer : EntityRenderer
{
    private const int SourceAlpha = 4;
    private const int InverseSourceAlpha = 5;
    private const float Rise = 0.4f;

    private readonly CrystalModel _model = new();
    private readonly ResourceLocation _texture;

    internal CrystalRenderer(EntityRenderDispatcher dispatcher, string texture) : base(dispatcher) =>
        _texture = new ResourceLocation(AetherMod.Id, "entity/projectile/crystals/" + texture);

    public override void Render(Entity entity, double x, double y, double z, float yaw, float partialTick)
    {
        GlStateManager.PushMatrix();
        GlStateManager.Translatef((float)x, (float)y + Rise, (float)z);
        GlStateManager.EnableBlend();
        GlStateManager.BlendFunc(SourceAlpha, InverseSourceAlpha);
        BindTexture(_texture);
        _model.Spin(entity.TickCount + partialTick);
        GlStateManager.DisableBlend();
        GlStateManager.PopMatrix();
        base.Render(entity, x, y, z, yaw, partialTick);
    }
}
