using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.Decoration;
using ConsolesForever.Blocks.States;
using ConsolesForever.Client;
using ConsolesForever.Client.Renderer.BlockEntities;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Core;

namespace ArcAether.Rendering.Furniture;

internal sealed class SkyrootBedRenderer : BlockEntityRenderer
{
    private static readonly ResourceLocation s_art = new(AetherMod.Id, "entity/tiles/bed/skyroot_bed");

    private readonly BedRenderer _bed = new();

    public override void Render(BlockEntity blockEntity, double x, double y, double z, float a, int breakProgress,
        bool translucent, float alpha, bool useDisplayList)
    {
        BlockState state = blockEntity.Level.GetBlockState(blockEntity.GetBlockPos());
        if (state.GetBlock() is not BedBlock)
            return;
        BindTexture(s_art);
        GlStateManager.Color4f(1.0f, 1.0f, 1.0f, alpha);
        _bed.RenderPiece(x, y, z, state.GetValue(BedBlock.Part) == BedBlock.BedHead,
            state.GetValue(HorizontalDirectionalBlock.FacingProperty).Data2D, false, useDisplayList);
        GlStateManager.Color4f(1.0f, 1.0f, 1.0f, 1.0f);
    }

    internal void DrawItem()
    {
        Bind(s_art);
        _bed.RenderPiece(0.0, 0.0, 0.0, true, 0, false, true);
        _bed.RenderPiece(0.0, 0.0, 0.0, false, 0, true, true);
        Bind(Textures.BlocksLocation);
    }

    private static void Bind(ResourceLocation art) => Minecraft.GetInstance().Textures.BindTexture(art);
}
