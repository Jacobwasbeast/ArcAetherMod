using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Levels.Generation.Features;
using ConsolesForever.Util.Math;

namespace ArcAether.Terrain.Decoration;

internal sealed class DepthGrowth : IslandGrowth
{
    private readonly int _lowest;
    private readonly int _highest;

    internal DepthGrowth(Feature feature, int lowest, int highest) : base(feature)
    {
        _lowest = lowest;
        _highest = highest;
    }

    internal int Count { get; init; } = 1;

    internal bool IsCentred { get; init; }

    private protected override void Spread(Level level, Random random, BlockPos corner, AetherBiomeSource biomes)
    {
        for (int i = 0; i < Count; ++i)
        {
            int x = random.NextInt(Width);
            int z = random.NextInt(Width);
            Feature.Place(level, random, corner.Offset(x, PickHeight(random), z));
        }
    }

    private int PickHeight(Random random)
    {
        int span = _highest - _lowest;
        if (!IsCentred)
            return _lowest + random.NextInt(span + 1);
        int half = span / 2;
        return _lowest + random.NextInt(span - half + 1) + random.NextInt(half + 1);
    }
}
