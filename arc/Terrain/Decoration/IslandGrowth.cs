using ArcAether.Terrain;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Levels.Generation.Features;
using ConsolesForever.Util.Math;

namespace ArcAether.Terrain.Decoration;

internal abstract class IslandGrowth
{
    private protected const int Width = 16;

    private protected IslandGrowth(Feature feature) => Feature = feature;

    internal int Rarity { get; init; } = 1;

    internal SkyBiome? Biome { get; init; }

    private protected Feature Feature { get; }

    internal void Grow(Level level, Random random, BlockPos corner, AetherBiomeSource biomes)
    {
        if (Rarity <= 1 || random.NextInt(Rarity) == 0)
            Spread(level, random, corner, biomes);
    }

    private protected abstract void Spread(Level level, Random random, BlockPos corner, AetherBiomeSource biomes);

    private protected bool IsHome(AetherBiomeSource biomes, BlockPos pos) =>
        Biome == null || biomes.GetKind(pos.X, pos.Z) == Biome;
}
