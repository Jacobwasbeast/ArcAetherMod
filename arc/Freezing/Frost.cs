using ArcAether.Building;
using ConsolesForever.Blocks;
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

    internal static bool ChillsLiquid(Level level, BlockPos pos)
    {
        foreach (BlockPos offset in FrostReach.Icestone.Offsets)
            if (level.GetBlockState(pos.Offset(offset)).GetBlock() == AetherMasonry.Icestone)
                return Freeze(level, pos);
        return false;
    }

    private static Block HardenedBlock(Material liquid) => liquid == Material.Lava ? Blocks.Obsidian : Blocks.Ice;
}
