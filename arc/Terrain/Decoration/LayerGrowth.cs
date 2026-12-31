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

    private protected override void Spread(IslandPatch patch, Random random)
    {
        int count = _count(random, patch.Corner);
        for (int i = 0; i < count; ++i)
            Climb(patch, random);
    }

    private void Climb(IslandPatch patch, Random random)
    {
        for (int layer = 0; random.NextInt(2) != 0; ++layer)
        {
            int x = patch.Corner.X + random.NextInt(Width);
            int z = patch.Corner.Z + random.NextInt(Width);
            if (!IslandSurface.FindLayer(patch.Level, x, z, layer, out BlockPos pos))
                return;
            if (IsHome(patch, pos))
                Plant(patch, random, pos);
        }
    }
}
