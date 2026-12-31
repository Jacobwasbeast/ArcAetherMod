using System.Collections.Generic;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Levels.Generation.Structures;

namespace ArcAether.Dungeons.Layout;

internal sealed class DungeonFinder : StructureFeature
{
    private readonly DungeonAtlas _dungeons;
    private readonly DungeonKind _kind;

    internal DungeonFinder(DungeonAtlas dungeons, DungeonKind kind)
    {
        _dungeons = dungeons;
        _kind = kind;
    }

    public override string GetFeatureName() => _kind.StructureName;

    public override void GetLocateNames(List<string> names) => names.Add(_kind.StructureName);

    public override BlockPos? Locate(Level level, string name, BlockPos pos, bool skipExistingChunks) =>
        _dungeons.FindNearest(_kind, pos);

    public override BlockPos? GetNearestGeneratedFeature(Level level, BlockPos pos, bool skipExistingChunks) =>
        _dungeons.FindNearest(_kind, pos);

    public override bool IsFeatureChunk(int chunkX, int chunkZ, bool flatWorld) => false;

    public override StructureStart CreateStructureStart(int chunkX, int chunkZ) => null;
}
