using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Util.Math;

namespace ArcAether.Dungeons.Templates;

internal sealed class RandomSwaps : BlockChange
{
    private readonly bool _isOnlyFloor;
    private readonly BlockSwap[] _swaps;

    internal RandomSwaps(bool isOnlyFloor, params BlockSwap[] swaps)
    {
        _isOnlyFloor = isOnlyFloor;
        _swaps = swaps;
    }

    internal override BlockState Change(Level level, TemplateSpot spot, BlockPos pos, BlockState state)
    {
        if (_isOnlyFloor && pos.Y != spot.Corner.Y)
            return state;
        Block block = state.GetBlock();
        foreach (BlockSwap swap in _swaps)
            if (block == swap.From)
                return new Random(Mth.GetSeed(pos.X, pos.Y, pos.Z)).NextFloat() < swap.Chance
                    ? swap.To.DefaultBlockState
                    : state;
        return state;
    }
}
