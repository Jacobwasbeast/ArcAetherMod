using ArcAether.Terrain;
using ConsolesForever.Core;
using ConsolesForever.Levels.Dimensions;
using ConsolesForever.Server.Levels;

namespace ArcAether.Portals;

internal static class PortalLighter
{
    internal static void Light(ServerLevel level, BlockPos water)
    {
        if (level.Dimension.GetDimensionType() != DimensionType.Overworld && !AetherWorld.IsAether(level))
            return;
        PortalShape shape = PortalShape.FindEmpty(level, water);
        if (shape == null)
            return;
        shape.Fill();
        PortalSites.Get(level).Add(shape.Corner);
    }
}
