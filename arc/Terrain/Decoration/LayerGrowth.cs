using System;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Levels.Generation.Features;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcAether.Terrain.Decoration;

internal sealed class LayerGrowth : IslandGrowth
{
    private readonly Func<Random, BlockPos, int> _count;

    internal LayerGrowth(Feature feature, Func<Random, BlockPos, int> count) : base(feature) => _count = count;

    private protected override void Spread(Level level, Random random, BlockPos corner, AetherBiomeSource biomes)
    {
        int count = _count(random, corner);
        for (int i = 0; i < count; ++i)
            Climb(level, random, corner, biomes);
    }

    private void Climb(Level level, Random random, BlockPos corner, AetherBiomeSource biomes)
    {
        for (int layer = 0; random.NextInt(2) != 0; ++layer)
        {
            int x = corner.X + random.NextInt(Width);
            int z = corner.Z + random.NextInt(Width);
            if (!IslandSurface.FindLayer(level, x, z, layer, out BlockPos pos))
                return;
            if (IsHome(biomes, pos))
                Feature.Place(level, random, pos);
        }
    }
}
