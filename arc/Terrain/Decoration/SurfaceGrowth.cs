using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Levels.Generation.Features;
using ConsolesForever.Util.Math;

namespace ArcAether.Terrain.Decoration;

internal sealed class SurfaceGrowth : IslandGrowth
{
    internal SurfaceGrowth(Feature feature) : base(feature)
    {
    }

    internal bool StartsAtCorner { get; init; }

    private protected override void Spread(Level level, Random random, BlockPos corner, AetherBiomeSource biomes)
    {
        int x = corner.X + (StartsAtCorner ? 0 : random.NextInt(Width));
        int z = corner.Z + (StartsAtCorner ? 0 : random.NextInt(Width));
        Feature.Place(level, random, IslandSurface.FindTop(level, x, z));
    }
}
