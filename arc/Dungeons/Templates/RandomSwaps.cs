using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Util.Math;

namespace ArcAether.Dungeons.Templates;

internal sealed class RandomSwaps : BlockChange
{
    private readonly SwapArea _area;
    private readonly BlockSwap[] _swaps;

    internal RandomSwaps(SwapArea area, params BlockSwap[] swaps)
    {
        _area = area;
        _swaps = swaps;
    }

    internal override BlockState Change(Level level, TemplateSpot spot, BlockPos pos, BlockState state)
    {
        if (!Covers(spot.Box, pos))
            return state;
        Block block = state.GetBlock();
        Random random = null;
        foreach (BlockSwap swap in _swaps)
        {
            if (block != swap.From)
                continue;
            random ??= new Random(Mth.GetSeed(pos.X, pos.Y, pos.Z));
            if (random.NextFloat() < swap.Chance)
                return swap.To.DefaultBlockState;
        }

        return state;
    }

    private bool Covers(BoundingBox box, BlockPos pos) => _area switch
    {
        SwapArea.Floor => pos.Y == box.Y0,
        SwapArea.Walls => pos.X == box.X0 || pos.X == box.X1 || pos.Z == box.Z0 || pos.Z == box.Z1 ||
                          pos.Y == box.Y0 + 1 || pos.Y == box.Y1,
        _ => true
    };
}
