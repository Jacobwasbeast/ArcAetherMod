using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Levels.Biomes;
using System.Collections.Generic;

namespace ArcAether.Ground;

internal sealed class GroundChange
{
    private readonly Block _from;
    private readonly Block _to;
    private readonly HashSet<Biome> _biomes;

    internal GroundChange(Block from, Block to, params Biome[] biomes)
    {
        _from = from;
        _to = to;
        _biomes = new HashSet<Biome>(biomes);
    }

    internal bool Fits(Level level, BlockPos pos) => level.GetBlockState(pos).GetBlock() == _from &&
        (_biomes.Count == 0 || _biomes.Contains(level.GetBiome(pos)));

    internal void Make(Level level, BlockPos pos) => level.SetBlockAndUpdate(pos, _to.DefaultBlockState);
}
