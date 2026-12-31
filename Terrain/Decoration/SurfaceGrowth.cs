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

    private protected override void Spread(IslandPatch patch, Random random)
    {
        int x = patch.Corner.X + (StartsAtCorner ? 0 : random.NextInt(Width));
        int z = patch.Corner.Z + (StartsAtCorner ? 0 : random.NextInt(Width));
        Plant(patch, random, IslandSurface.FindTop(patch.Level, x, z));
    }
}
