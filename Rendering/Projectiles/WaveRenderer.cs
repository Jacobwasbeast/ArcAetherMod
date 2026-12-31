using ArcAether.Weapons;
using ConsolesForever.Client.Renderer.Entities;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Client.Renderer.Vertex;
using ConsolesForever.Core;
using ConsolesForever.Entities;

namespace ArcAether.Rendering.Projectiles;

internal sealed class WaveRenderer : EntityRenderer
{
    private const float HalfTurn = 180.0f;
    private const float Side = 0.5f;
    private const float Bottom = -0.25f;
    private const float Top = 0.75f;

    private static readonly ResourceLocation s_kingbdogz = new(AetherMod.Id, "entity/projectile/kingbdogz_wave");
    private static readonly ResourceLocation s_jeb = new(AetherMod.Id, "entity/projectile/jeb_wave");

    internal WaveRenderer(EntityRenderDispatcher dispatcher) : base(dispatcher)
    {
    }

    public override void Render(Entity entity, double x, double y, double z, float yaw, float partialTick)
    {
        GlStateManager.PushMatrix();
        GlStateManager.Translatef((float)x, (float)y, (float)z);
        GlStateManager.Rotatef(HalfTurn - Dispatcher.CameraYRot, 0.0f, 1.0f, 0.0f);
        GlStateManager.Rotatef(-Dispatcher.CameraXRot, 1.0f, 0.0f, 0.0f);
        BindTexture(((HammerWave)entity).IsJeb ? s_jeb : s_kingbdogz);
        GlStateManager.Color4f(1.0f, 1.0f, 1.0f, 1.0f);
        Tesselator tesselator = Tesselator.GetInstance();
        BufferBuilder builder = tesselator.Builder;
        builder.Begin();
        builder.SetNormal(0.0f, 1.0f, 0.0f);
        builder.VertexUV(-Side, Bottom, 0.0f, 0.0f, 1.0f);
        builder.VertexUV(Side, Bottom, 0.0f, 1.0f, 1.0f);
        builder.VertexUV(Side, Top, 0.0f, 1.0f, 0.0f);
        builder.VertexUV(-Side, Top, 0.0f, 0.0f, 0.0f);
        tesselator.End();
        GlStateManager.PopMatrix();
    }
}
