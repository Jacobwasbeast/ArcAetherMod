using ArcAether.Dungeons;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Client.Models.BlockEntities;
using ConsolesForever.Client.Renderer.BlockEntities;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Client.Renderer.Textures;

namespace ArcAether.Rendering.Dungeons;

internal sealed class ChestMimicRenderer : BlockEntityRenderer
{
    private readonly ChestModel _shape = new();

    public override void Render(BlockEntity blockEntity, double x, double y, double z, float a, int breakProgress,
        bool translucent, float alpha, bool useDisplayList)
    {
        BlockState state = blockEntity.Level.GetBlockState(blockEntity.GetBlockPos());
        if (state.GetBlock() is not ChestMimicBlock)
            return;
        ChestDrawing.Begin(x, y, z, state.GetValue(HorizontalDirectionalBlock.FacingProperty),
            ChestRendererLocal.ChestLocation, breakProgress, alpha);
        Draw(useDisplayList);
        ChestDrawing.End(breakProgress);
    }

    internal void DrawItem()
    {
        ChestDrawing.Bind(ChestRendererLocal.ChestLocation);
        Draw(true);
        ChestDrawing.Bind(Textures.BlocksLocation);
    }

    private void Draw(bool useDisplayList)
    {
        GlStateManager.PushMatrix();
        GlStateManager.Translatef(0.0f, 1.0f, 1.0f);
        GlStateManager.Scalef(1.0f, -1.0f, -1.0f);
        _shape.Lid.XRot = 0.0f;
        _shape.Render(useDisplayList);
        GlStateManager.PopMatrix();
    }
}
