using Arc;
using ArcAether.Terrain;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Levels.Dimensions;

namespace ArcAether.Hooks;

[Mixin(typeof(NaturalMobSpawner))]
public static class FriendlySpawnHooks
{
    [WrapCall("SpawnInPolledChunks", "Dimension::GetDimensionType", Ordinal = 0)]
    public static bool CheckingForFriendlySpawns(Dimension dimension, ref DimensionType result)
    {
        if (dimension is not AetherDimension)
            return true;
        result = DimensionType.Overworld;
        return false;
    }
}
