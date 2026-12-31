using System;
using ArcAether.Dungeons.Layout;
using ArcAether.Terrain;
using ConsolesForever.Core;
using ConsolesForever.Levels.Chunks;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcAether.Dungeons.Gold;

internal sealed class GoldSite
{
    private const int ChunkCenter = 8;
    private const int BelowGround = 20;
    private const int LowestStart = 40;
    private const int StartRange = 60;

    private readonly IslandColumns _ground;
    private readonly Random _random;

    internal GoldSite(IslandColumns ground, Random random)
    {
        _ground = ground;
        _random = random;
    }

    internal DungeonPlan Plan(ChunkPos chunk)
    {
        int x = (chunk.X << 4) + ChunkCenter;
        int z = (chunk.Z << 4) + ChunkCenter;
        int height = Math.Max(_ground.Get(x, z).FindTop() - BelowGround, LowestStart + _random.NextInt(StartRange));
        return new GoldLayout(_ground, _random).Build(new BlockPos(x, height, z));
    }
}
