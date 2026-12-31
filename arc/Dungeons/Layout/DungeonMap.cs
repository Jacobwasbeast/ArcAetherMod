using System;
using System.Collections.Generic;
using ConsolesForever.Core;
using ConsolesForever.Levels.Chunks;

namespace ArcAether.Dungeons.Layout;

internal sealed class DungeonMap
{
    private readonly long _seed;
    private readonly DungeonGrid _grid;
    private readonly int _reach;
    private readonly int _remembered;
    private readonly Func<ChunkPos, DungeonPlan> _plan;
    private readonly Dictionary<long, DungeonPlan> _plans = new();
    private readonly Queue<long> _order = new();

    internal DungeonMap(long seed, DungeonGrid grid, int reach, int remembered,
        Func<ChunkPos, DungeonPlan> plan)
    {
        _seed = seed;
        _grid = grid;
        _reach = reach;
        _remembered = remembered;
        _plan = plan;
    }

    internal bool HasSiteNear(ChunkPos chunk, int reach)
    {
        foreach (ChunkPos _ in _grid.FindNear(_seed, chunk.X, chunk.Z, reach))
            return true;
        return false;
    }

    internal void Collect(int chunkX, int chunkZ, List<DungeonPlan> plans)
    {
        plans.Clear();
        foreach (ChunkPos chunk in _grid.FindNear(_seed, chunkX, chunkZ, _reach))
            if (Find(chunk) is { } plan)
                plans.Add(plan);
    }

    internal bool Has(BlockPos pos, Func<DungeonPlan, BlockPos, bool> isWanted)
    {
        foreach (ChunkPos chunk in _grid.FindNear(_seed, pos.X >> 4, pos.Z >> 4, _reach))
            if (Find(chunk) is { } plan && isWanted(plan, pos))
                return true;
        return false;
    }

    internal BlockPos? FindNearest(DungeonKind kind, BlockPos pos, int farthest)
    {
        for (int reach = _reach; reach <= farthest; reach *= 2)
        {
            BlockPos? nearest = null;
            foreach (ChunkPos chunk in _grid.FindNear(_seed, pos.X >> 4, pos.Z >> 4, reach))
                if (Find(chunk) is { } plan && plan.Kind == kind &&
                    (nearest is not { } best || pos.DistSqr(plan.Start) < pos.DistSqr(best)))
                    nearest = plan.Start;
            if (nearest != null)
                return nearest;
        }

        return null;
    }

    private DungeonPlan Find(ChunkPos chunk)
    {
        long key = ChunkPos.AsLong(chunk.X, chunk.Z);
        if (_plans.TryGetValue(key, out DungeonPlan plan))
            return plan;
        plan = _plan(chunk);
        if (_plans.Count == _remembered)
            _plans.Remove(_order.Dequeue());
        _plans.Add(key, plan);
        _order.Enqueue(key);
        return plan;
    }
}
