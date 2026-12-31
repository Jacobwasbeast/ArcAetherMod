using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Util.Math;

namespace ArcAether.Floating;

public sealed class FloatingBlock : Block
{
    private const int Delay = 2;
    private const int LoadedRadius = 32;

    private readonly bool _isPowered;

    internal FloatingBlock(Material material, bool isPowered) : base(material) => _isPowered = isPowered;

    internal static bool IsFree(BlockState state)
    {
        Material material = state.GetMaterial();
        return state.GetBlock() == Blocks.Fire || material == Material.Air || material.IsLiquid() ||
               material.IsReplaceable();
    }

    public override int GetTickDelay(Level level) => Delay;

    public override void OnPlace(Level level, BlockPos pos, BlockState state) => Schedule(level, pos);

    public override void NeighborChanged(BlockState state, Level level, BlockPos pos, Block block, BlockPos fromPos) =>
        Schedule(level, pos);

    public override void Tick(Level level, BlockPos pos, BlockState state, Random random)
    {
        if (level.IsClientSide || _isPowered && !level.HasNeighborSignal(pos) ||
            !IsFree(level.GetBlockState(pos.Above())))
            return;
        if (!level.NewFallingBlockAllowed())
            level.ForceAddBlockTick(pos, this, Delay, 0);
        else if (level.HasChunksAt(pos, LoadedRadius))
            FloatingBlockEntity.Launch(level, pos, state, !_isPowered);
    }

    private void Schedule(Level level, BlockPos pos) => level.AddToTickNextTick(pos, this, Delay);
}
