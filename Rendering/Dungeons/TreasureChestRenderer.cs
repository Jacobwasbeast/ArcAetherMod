using ArcAether.Dungeons;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.Containers;
using ConsolesForever.Blocks.States;
using ConsolesForever.Client.Renderer.BlockEntities;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Core;

namespace ArcAether.Rendering.Dungeons;

internal sealed class TreasureChestRenderer : BlockEntityRenderer
{
    private static readonly ResourceLocation s_art = new(AetherMod.Id, "entity/tiles/chest/treasure_chest");

    private readonly TreasureChestShape _shape = new();

    public override void Render(BlockEntity blockEntity, double x, double y, double z, float a, int breakProgress,
        bool translucent, float alpha, bool useDisplayList)
    {
        var chest = (TreasureChestBlockEntity)blockEntity;
        BlockState state = chest.Level.GetBlockState(chest.GetBlockPos());
        if (state.GetBlock() is not TreasureChestBlock)
            return;
        ChestDrawing.Begin(x, y, z, state.GetValue(ChestBlock.Facing), s_art, breakProgress, alpha);
        _shape.Draw(chest.OpenOld + (chest.Open - chest.OpenOld) * a, useDisplayList);
        ChestDrawing.End(breakProgress);
    }

    internal void DrawItem()
    {
        ChestDrawing.Bind(s_art);
        _shape.Draw(0.0f, true);
        ChestDrawing.Bind(Textures.BlocksLocation);
    }
}
