using Arc.Api.Dimension;
using ArcAether.Terrain.Decoration;
using ConsolesForever.Levels;
using ConsolesForever.Levels.Dimensions;

namespace ArcAether.Terrain;

internal static class AetherWorld
{
    internal static DimensionType Aether { get; private set; }

    internal static bool IsAether(Level level) => level.Dimension.GetDimensionType() == Aether;

    internal static void Register()
    {
        AetherBiomes.Register();
        IslandGrowths.Register();
        Aether = ArcDimensions.Register(AetherRegistry.Id("the_aether"), new DimensionType(() => new AetherDimension())
        {
            EnteringText = "gui.aether.ascending", LeavingText = "gui.aether.descending"
        });
    }
}
