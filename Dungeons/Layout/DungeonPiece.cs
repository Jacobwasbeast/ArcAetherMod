using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Util.Math;

namespace ArcAether.Dungeons.Layout;

internal abstract class DungeonPiece
{
    protected DungeonPiece(BoundingBox box) => Box = box;

    internal BoundingBox Box { get; }

    internal abstract void Build(Level level, BoundingBox clip, Random random);
}
