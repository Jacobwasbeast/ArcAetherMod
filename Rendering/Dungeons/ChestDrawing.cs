using ConsolesForever.Client;
using ConsolesForever.Client.Renderer.BlockEntities;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Core;

namespace ArcAether.Rendering.Dungeons;

internal static class ChestDrawing
{
    private const float CrackScale = 4.0f;
    private const float Nudge = 0.0625f;

    internal static void Begin(double x, double y, double z, Direction facing, ResourceLocation art,
        int breakProgress, float alpha)
    {
        bool isCracked = breakProgress >= 0;
        Bind(isCracked ? BlockEntityRenderer.BreakingLocations[breakProgress] : art);
        if (isCracked)
        {
            GlStateManager.MatrixMode(2);
            GlStateManager.PushMatrix();
            GlStateManager.Scalef(CrackScale, CrackScale, 1.0f);
            GlStateManager.Translatef(Nudge, Nudge, Nudge);
            GlStateManager.MatrixMode(0);
        }

        GlStateManager.EnableDepthTest();
        GlStateManager.DepthFunc(3);
        GlStateManager.DepthMask(true);
        GlStateManager.Color4f(1.0f, 1.0f, 1.0f, alpha);
        GlStateManager.PushMatrix();
        GlStateManager.EnableRescaleNormal();
        GlStateManager.Translatef((float)x, (float)y, (float)z);
        Turn(facing);
    }

    internal static void End(int breakProgress)
    {
        GlStateManager.DisableRescaleNormal();
        GlStateManager.PopMatrix();
        GlStateManager.Color4f(1.0f, 1.0f, 1.0f, 1.0f);
        if (breakProgress < 0)
            return;
        GlStateManager.MatrixMode(2);
        GlStateManager.PopMatrix();
        GlStateManager.MatrixMode(0);
    }

    internal static void Bind(ResourceLocation art) => Minecraft.GetInstance().Textures.BindTexture(art);

    private static void Turn(Direction facing)
    {
        GlStateManager.Translatef(0.5f, 0.0f, 0.5f);
        GlStateManager.Rotatef(-facing.ToYRot(), 0.0f, 1.0f, 0.0f);
        GlStateManager.Translatef(-0.5f, 0.0f, -0.5f);
    }
}
