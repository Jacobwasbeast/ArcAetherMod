using ArcAether.Building;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Liquids;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcAether.Freezing;

internal static class Frost
{
    internal static bool Freeze(Level level, BlockPos pos)
    {
        Block liquid = level.GetBlockState(pos).GetBlock();
        return liquid.IsLiquidBlock() &&
            level.SetBlockAndUpdate(pos, HardenedBlock(liquid.Material).DefaultBlockState);
    }

    internal static bool FreezeSource(Level level, BlockPos pos)
    {
        BlockState state = level.GetBlockState(pos);
        return state.GetBlock().IsLiquidBlock() && state.GetValue(LiquidBlock.Level) == 0 && Freeze(level, pos);
    }

    internal static bool ChillsLiquid(Level level, BlockPos pos)
    {
        foreach (BlockPos offset in FrostReach.Icestone.Offsets)
            if (level.GetBlockState(pos.Offset(offset)).GetBlock() == AetherMasonry.Icestone)
                return Freeze(level, pos);
        return false;
    }

    private static Block HardenedBlock(Material liquid) => liquid == Material.Lava ? Blocks.Obsidian : Blocks.Ice;
}
