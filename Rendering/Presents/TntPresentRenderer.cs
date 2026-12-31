using ArcAether.Presents;
using ConsolesForever.Client;
using ConsolesForever.Client.Renderer.Blocks;
using ConsolesForever.Client.Renderer.Entities;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Util.Math;

namespace ArcAether.Rendering.Presents;

internal sealed class TntPresentRenderer : EntityRenderer
{
    private const float Shadow = 0.5f;
    private const float HalfBlock = 0.5f;
    private const float SwellTicks = 10.0f;
    private const float Swell = 0.3f;

    internal TntPresentRenderer(EntityRenderDispatcher dispatcher) : base(dispatcher) => ShadowRadius = Shadow;

    public override void Render(Entity entity, double x, double y, double z, float yaw, float partialTick)
    {
        float left = ((TntPresent)entity).Fuse - partialTick + 1.0f;
        float swelling = Mth.Clamp(1.0f - left / SwellTicks, 0.0f, 1.0f);
        swelling *= swelling;
        float scale = 1.0f + swelling * swelling * Swell;
        GlStateManager.PushMatrix();
        GlStateManager.Translatef((float)x, (float)y + HalfBlock, (float)z);
        GlStateManager.Scalef(scale, scale, scale);
        BindTexture(entity);
        GlStateManager.Rotatef(-90.0f, 0.0f, 1.0f, 0.0f);
        Minecraft.GetInstance().BlockRenderer.RenderSingleBlock(AetherPresents.Block.DefaultBlockState, 1.0f, 1.0f,
            true);
        GlStateManager.PopMatrix();
        base.Render(entity, x, y, z, yaw, partialTick);
    }

    public override ResourceLocation GetTextureLocation(Entity entity) => Textures.BlocksLocation;
}
