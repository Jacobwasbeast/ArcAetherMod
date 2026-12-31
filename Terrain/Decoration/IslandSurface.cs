using ArcAether.Clouds;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcAether.Terrain.Decoration;

internal static class IslandSurface
{
    private const int Headroom = 4;

    internal static BlockPos FindTop(Level level, int x, int z)
    {
        var pos = new BlockPos(x, level.GetHeightmapHeight(x, z), z);
        while (pos.Y < Level.MaxBuildHeight - 1 && !level.IsEmptyBlock(pos))
            pos = pos.Above();
        while (pos.Y > 0 && IsOpen(level.GetBlockState(pos.Below())))
            pos = pos.Below();
        return pos;
    }

    internal static bool FindLayer(Level level, int x, int z, int layer, out BlockPos pos)
    {
        int room = 0;
        for (pos = FindTop(level, x, z).Above(Headroom); pos.Y > 0; pos = pos.Below())
        {
            BlockState state = level.GetBlockState(pos);
            if (IsOpen(state) || state.GetMaterial().IsLiquid())
            {
                ++room;
                continue;
            }

            if (room >= Headroom && level.IsEmptyBlock(pos.Above()) && layer-- == 0)
            {
                pos = pos.Above();
                return true;
            }

            room = 0;
        }

        return false;
    }

    private static bool IsOpen(BlockState state) =>
        state.GetMaterial() == Material.Air || state.GetBlock() is AercloudBlock;
}
