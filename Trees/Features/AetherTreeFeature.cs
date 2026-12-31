using ArcAether.Ground;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Building;
using ConsolesForever.Blocks.Plants;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Levels.Generation.Features;
using ConsolesForever.Util.Math;
using GameBlocks = ConsolesForever.Blocks.Blocks;

namespace ArcAether.Trees.Features;

internal abstract class AetherTreeFeature : Feature
{
    private readonly Block _log;
    private readonly Block _leaves;

    protected AetherTreeFeature(Block log, Block leaves, bool notifies) : base(notifies)
    {
        _log = log;
        _leaves = leaves;
    }

    public override bool Place(Level level, Random random, BlockPos origin)
    {
        int height = PickHeight(random);
        if (NeedsSoil && !IsSoil(level.GetBlock(origin.Below())) || !HasRoom(level, origin, height))
            return false;
        if (level.GetBlock(origin.Below()) is FarmBlock)
            Set(level, origin.Below(), AetherGround.Dirt.DefaultBlockState);
        Grow(level, random, origin, height);
        return true;
    }

    protected virtual bool NeedsSoil => true;

    protected abstract int PickHeight(Random random);

    protected abstract int GetClearance(int y);

    protected abstract void Grow(Level level, Random random, BlockPos origin, int height);

    protected virtual Block PickLeaves(Random random) => _leaves;

    protected void PlaceLog(Level level, BlockPos pos)
    {
        if (IsFree(level.GetBlockState(pos)))
            Set(level, pos, _log.DefaultBlockState.SetValue(DoubleDrops.Property, true));
    }

    protected void PlaceLeaf(Level level, Random random, BlockPos pos)
    {
        BlockState state = level.GetBlockState(pos);
        if (IsFree(state) && state.GetMaterial() != Material.Leaves)
            Set(level, pos, PickLeaves(random).DefaultBlockState.SetValue(DoubleDrops.Property, true));
    }

    protected static bool IsSoil(Block block) =>
        AetherGround.IsSoil(block) || block == GameBlocks.GrassBlock || block is FarmBlock || DirtBlock.IsDirt(block);

    private static bool IsFree(BlockState state)
    {
        Material material = state.GetMaterial();
        return material == Material.Air || material == Material.Leaves || material == Material.Plant ||
               material.IsReplaceable();
    }

    private bool HasRoom(Level level, BlockPos origin, int height)
    {
        if (origin.Y < 1 || origin.Y + height + 1 > Level.MaxBuildHeight)
            return false;
        for (int y = 0; y <= height + 1; ++y)
        {
            int radius = GetClearance(y);
            for (int x = -radius; x <= radius; ++x)
            for (int z = -radius; z <= radius; ++z)
            {
                if (!IsFree(level.GetBlockState(origin.Offset(x, y, z))))
                    return false;
            }
        }

        return true;
    }

    protected void Set(Level level, BlockPos pos, BlockState state) =>
        SetBlock(level, pos, state, DoBlockNotify ? Block.UpdateAll : Block.UpdateClients);
}
