using ArcAether.Building;
using ArcAether.Ground;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Levels.Generation.Features;
using ConsolesForever.Util.Math;
using GameBlocks = ConsolesForever.Blocks.Blocks;

namespace ArcAether.Terrain.Features;

internal sealed class HolystoneSpringFeature : Feature
{
    private const int WallCount = 3;

    internal HolystoneSpringFeature() : base(false)
    {
    }

    public override bool Place(Level level, Random random, BlockPos origin)
    {
        if (!IsRock(level, origin.Above()) || !IsRock(level, origin.Below()) ||
            !level.IsEmptyBlock(origin) && !IsRock(level, origin))
            return false;
        int walls = 0;
        int holes = 0;
        foreach (Direction side in DirectionPlane.Horizontal.Iterator())
        {
            if (IsRock(level, origin.Relative(side)))
                ++walls;
            else if (level.IsEmptyBlock(origin.Relative(side)))
                ++holes;
        }

        if (walls != WallCount || holes != 1)
            return false;
        SetBlock(level, origin, GameBlocks.FlowingWater.DefaultBlockState, Block.UpdateClients);
        level.AddToTickNextTick(origin, GameBlocks.FlowingWater, 0);
        return true;
    }

    private static bool IsRock(Level level, BlockPos pos)
    {
        Block block = level.GetBlock(pos);
        return block == AetherMasonry.Holystone || block == AetherGround.Dirt;
    }
}
