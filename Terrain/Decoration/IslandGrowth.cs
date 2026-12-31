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

    internal bool AvoidsDungeons { get; init; }

    private Feature Feature { get; }

    internal void Grow(IslandPatch patch, Random random)
    {
        if (Rarity <= 1 || random.NextInt(Rarity) == 0)
            Spread(patch, random);
    }

    private protected void Plant(IslandPatch patch, Random random, BlockPos pos)
    {
        if (!AvoidsDungeons || !patch.Dungeons.HasDungeonAt(pos))
            Feature.Place(patch.Level, random, pos);
    }

    private protected abstract void Spread(IslandPatch patch, Random random);

    private protected bool IsHome(IslandPatch patch, BlockPos pos) =>
        Biome == null || patch.Biomes.GetKind(pos.X, pos.Z) == Biome;
}
