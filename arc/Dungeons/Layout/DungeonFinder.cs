using System.Collections.Generic;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Levels.Generation.Structures;

namespace ArcAether.Dungeons.Layout;

internal sealed class DungeonFinder : StructureFeature
{
    private readonly DungeonAtlas _dungeons;

    internal DungeonFinder(DungeonAtlas dungeons) => _dungeons = dungeons;

    public override string GetFeatureName() => DungeonKind.Bronze.StructureName;

    public override void GetLocateNames(List<string> names) => names.Add(DungeonKind.Bronze.StructureName);

    public override BlockPos? Locate(Level level, string name, BlockPos pos, bool skipExistingChunks) =>
        _dungeons.FindNearest(pos);

    public override BlockPos? GetNearestGeneratedFeature(Level level, BlockPos pos, bool skipExistingChunks) =>
        _dungeons.FindNearest(pos);

    public override bool IsFeatureChunk(int chunkX, int chunkZ, bool flatWorld) => false;

    public override StructureStart CreateStructureStart(int chunkX, int chunkZ) => null;
}
