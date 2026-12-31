using ArcAether.Dungeons.Layout;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcAether.Terrain.Decoration;

internal readonly record struct IslandPatch(Level Level, BlockPos Corner, AetherBiomeSource Biomes,
    DungeonAtlas Dungeons);
