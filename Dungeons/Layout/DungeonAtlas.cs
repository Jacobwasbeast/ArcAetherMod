using System.Collections.Generic;
using System.Threading;
using ArcAether.Dungeons.Bronze;
using ArcAether.Dungeons.Gold;
using ArcAether.Dungeons.Silver;
using ArcAether.Terrain;
using ConsolesForever.Core;
using ConsolesForever.Levels.Chunks;
using ConsolesForever.Levels.Generation.Noise;

namespace ArcAether.Dungeons.Layout;

internal sealed class DungeonAtlas
{
    private const int BronzeReach = 8;
    private const int BronzeSearch = 64;
    private const int BronzeMemory = 256;
    private const int AirborneReach = 8;
    private const int AirborneSearch = 256;
    private const int AirborneMemory = 16;
    private const int AirborneClearance = 4;
    private const int SilverWeight = 3;
    private const int AirborneWeight = 4;

    private readonly long _seed;
    private readonly IslandNoise _islands;
    private readonly DungeonMap _bronze;
    private readonly DungeonMap _airborne;
    private readonly WorldgenRandom _random = new();
    private readonly Lock _lock = new();

    internal DungeonAtlas(long seed, IslandNoise islands)
    {
        _seed = seed;
        _islands = islands;
        _bronze = new DungeonMap(seed, new DungeonGrid(6, 5, 32146754), BronzeReach, BronzeMemory, PlanBronze);
        _airborne = new DungeonMap(seed, new DungeonGrid(36, 24, 4325806), AirborneReach, AirborneMemory,
            PlanAirborne);
    }

    internal void CollectBronze(int chunkX, int chunkZ, List<DungeonPlan> plans)
    {
        lock (_lock)
            _bronze.Collect(chunkX, chunkZ, plans);
    }

    internal void CollectAirborne(int chunkX, int chunkZ, List<DungeonPlan> plans)
    {
        lock (_lock)
            _airborne.Collect(chunkX, chunkZ, plans);
    }

    internal BlockPos? FindNearest(DungeonKind kind, BlockPos pos)
    {
        lock (_lock)
            return kind == DungeonKind.Bronze
                ? _bronze.FindNearest(kind, pos, BronzeSearch)
                : _airborne.FindNearest(kind, pos, AirborneSearch);
    }

    internal bool HasDungeonAt(BlockPos pos)
    {
        lock (_lock)
            return _airborne.Has(pos, static (plan, spot) => plan.Bounds.IsInside(spot)) ||
                   _bronze.Has(pos, static (plan, spot) => plan.Bounds.IsInside(spot));
    }

    internal bool IsQuietAt(BlockPos pos)
    {
        lock (_lock)
            return _airborne.Has(pos, static (plan, spot) => plan.Bounds.IsInside(spot)) ||
                   _bronze.Has(pos, static (plan, spot) => plan.HasRoomAt(spot));
    }

    private DungeonPlan PlanBronze(ChunkPos chunk)
    {
        if (_airborne.HasSiteNear(chunk, AirborneClearance))
            return null;
        _random.SetLargeFeatureSeed(_seed, chunk.X, chunk.Z);
        return new BronzeSite(new IslandColumns(_islands), _random).Plan(chunk);
    }

    private DungeonPlan PlanAirborne(ChunkPos chunk)
    {
        _random.SetLargeFeatureSeed(_seed, chunk.X, chunk.Z);
        bool isSilver = _random.NextInt(AirborneWeight) < SilverWeight;
        _random.SetLargeFeatureSeed(_seed, chunk.X, chunk.Z);
        var ground = new IslandColumns(_islands);
        return isSilver ? new SilverSite(ground, _random).Plan(chunk) : new GoldSite(ground, _random).Plan(chunk);
    }
}
