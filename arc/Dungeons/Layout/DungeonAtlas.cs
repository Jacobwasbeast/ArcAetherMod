using System;
using System.Collections.Generic;
using System.Threading;
using ArcAether.Dungeons.Bronze;
using ArcAether.Terrain;
using ConsolesForever.Core;
using ConsolesForever.Levels.Chunks;
using ConsolesForever.Levels.Generation.Noise;
using ConsolesForever.Util;

namespace ArcAether.Dungeons.Layout;

internal sealed class DungeonAtlas
{
    private const int BronzeReach = 8;
    private const int SearchReach = 64;
    private const int AirborneClearance = 4;
    private const int Remembered = 256;

    private readonly long _seed;
    private readonly IslandNoise _islands;
    private readonly DungeonGrid _bronze = new(6, 5, 32146754);
    private readonly DungeonGrid _airborne = new(36, 24, 4325806);
    private readonly WorldgenRandom _random = new();
    private readonly Dictionary<long, DungeonPlan> _plans = new();
    private readonly Queue<long> _order = new();
    private readonly Lock _lock = new();

    internal DungeonAtlas(long seed, IslandNoise islands)
    {
        _seed = seed;
        _islands = islands;
    }

    internal void CollectBronze(int chunkX, int chunkZ, List<DungeonPlan> plans)
    {
        plans.Clear();
        lock (_lock)
        {
            foreach (ChunkPos chunk in _bronze.FindNear(_seed, chunkX, chunkZ, BronzeReach))
                if (FindBronze(chunk) is { } plan)
                    plans.Add(plan);
        }
    }

    internal BlockPos? FindNearest(BlockPos pos)
    {
        lock (_lock)
        {
            for (int reach = BronzeReach; reach <= SearchReach; reach *= 2)
            {
                BlockPos? nearest = null;
                foreach (ChunkPos chunk in _bronze.FindNear(_seed, pos.X >> 4, pos.Z >> 4, reach))
                    if (FindBronze(chunk) is { } plan && (nearest is not { } best ||
                                                          pos.DistSqr(plan.Start) < pos.DistSqr(best)))
                        nearest = plan.Start;
                if (nearest != null)
                    return nearest;
            }
        }

        return null;
    }

    internal bool HasDungeonAt(BlockPos pos) => Find(pos, static (plan, spot) => plan.Bounds.IsInside(spot)) != null;

    internal bool HasRoomAt(BlockPos pos) => Find(pos, static (plan, spot) => plan.HasRoomAt(spot)) != null;

    private DungeonPlan Find(BlockPos pos, Func<DungeonPlan, BlockPos, bool> isWanted)
    {
        lock (_lock)
        {
            foreach (ChunkPos chunk in _bronze.FindNear(_seed, pos.X >> 4, pos.Z >> 4, BronzeReach))
                if (FindBronze(chunk) is { } plan && isWanted(plan, pos))
                    return plan;
        }

        return null;
    }

    private DungeonPlan FindBronze(ChunkPos chunk)
    {
        long key = ChunkPos.AsLong(chunk.X, chunk.Z);
        if (_plans.TryGetValue(key, out DungeonPlan plan))
            return plan;
        _random.SetLargeFeatureSeed(_seed, chunk.X, chunk.Z);
        plan = IsNearAirborne(chunk) ? null : new BronzeSite(new IslandColumns(_islands), _random).Plan(chunk);
        if (_plans.Count == Remembered)
            _plans.Remove(_order.Dequeue());
        _plans.Add(key, plan);
        _order.Enqueue(key);
        return plan;
    }

    private bool IsNearAirborne(ChunkPos chunk)
    {
        foreach (ChunkPos _ in _airborne.FindNear(_seed, chunk.X, chunk.Z, AirborneClearance))
            return true;
        return false;
    }
}
