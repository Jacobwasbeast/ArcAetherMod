using System.Collections.Generic;
using ArcAether.Dungeons.Layout;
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
    private readonly DungeonAtlas _dungeons;
    private readonly WorldgenRandom _random = new();

    internal IslandDecorator(Level level, AetherBiomeSource biomes, DungeonAtlas dungeons)
    {
        _level = level;
        _biomes = biomes;
        _dungeons = dungeons;
    }

    internal void Decorate(int chunkX, int chunkZ)
    {
        var corner = new BlockPos(chunkX * Width + HalfChunk, 0, chunkZ * Width + HalfChunk);
        long seed = _random.SetDecorationSeed(_level.GetSeed(), corner.X, corner.Z);
        var patch = new IslandPatch(_level, corner, _biomes, _dungeons);
        IReadOnlyList<IslandGrowth> growths = IslandGrowths.All;
        for (int i = 0; i < growths.Count; ++i)
        {
            _random.SetSeed(seed + i);
            growths[i].Grow(patch, _random);
        }
    }
}
