using System.Collections.Generic;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Levels.Generation.Noise;

namespace ArcAether.Terrain.Decoration;

internal sealed class IslandDecorator
{
    private const int Width = 16;
    private const int HalfChunk = 8;

    private readonly Level _level;
    private readonly AetherBiomeSource _biomes;
    private readonly WorldgenRandom _random = new();

    internal IslandDecorator(Level level, AetherBiomeSource biomes)
    {
        _level = level;
        _biomes = biomes;
    }

    internal void Decorate(int chunkX, int chunkZ)
    {
        var corner = new BlockPos(chunkX * Width + HalfChunk, 0, chunkZ * Width + HalfChunk);
        long seed = _random.SetDecorationSeed(_level.GetSeed(), corner.X, corner.Z);
        IReadOnlyList<IslandGrowth> growths = IslandGrowths.All;
        for (int i = 0; i < growths.Count; ++i)
        {
            _random.SetSeed(seed + i);
            growths[i].Grow(_level, _random, corner, _biomes);
        }
    }
}
