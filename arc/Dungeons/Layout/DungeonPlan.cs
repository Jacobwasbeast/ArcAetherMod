using System.Collections.Generic;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Util.Math;

namespace ArcAether.Dungeons.Layout;

internal sealed class DungeonPlan
{
    private const long SeedStepX = 341873128712L;
    private const long SeedStepZ = 132897987541L;
    private const long SeedStepPiece = 42317861L;

    private readonly DungeonPiece[] _pieces;

    internal DungeonPlan(DungeonKind kind, BlockPos start, List<DungeonPiece> pieces)
    {
        Kind = kind;
        Start = start;
        _pieces = pieces.ToArray();
        Bounds = new BoundingBox(_pieces[0].Box);
        foreach (DungeonPiece piece in _pieces)
            Bounds.Expand(piece.Box);
    }

    internal DungeonKind Kind { get; }

    internal BlockPos Start { get; }

    internal BoundingBox Bounds { get; }

    internal IReadOnlyList<DungeonPiece> Pieces => _pieces;

    internal void Build(Level level, BoundingBox clip)
    {
        if (!Bounds.Intersects(clip))
            return;
        long seed = level.GetSeed() ^ clip.X0 * SeedStepX + clip.Z0 * SeedStepZ;
        for (int i = 0; i < _pieces.Length; ++i)
            if (_pieces[i].Box.Intersects(clip))
                _pieces[i].Build(level, clip, new Random(seed + i * SeedStepPiece));
    }

    internal bool HasRoomAt(BlockPos pos)
    {
        if (!Bounds.IsInside(pos))
            return false;
        foreach (DungeonPiece piece in _pieces)
            if (piece.Box.IsInside(pos))
                return true;
        return false;
    }
}
