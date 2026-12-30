using ArcAether.Ground;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;

namespace ArcAether.Terrain.Features;

internal static class NaturalState
{
    internal static BlockState Of(Block block)
    {
        BlockState state = block.DefaultBlockState;
        return state.HasProperty(DoubleDrops.Property) ? state.SetValue(DoubleDrops.Property, true) : state;
    }
}
