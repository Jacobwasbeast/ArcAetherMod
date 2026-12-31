using ArcAether.Dungeons.Layout;
using ArcAether.Terrain;
using ConsolesForever.Core;
using ConsolesForever.Levels.Chunks;
using ConsolesForever.Util.Math;
using System;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcAether.Dungeons.Bronze;

internal sealed class BronzeSite
{
    private const int LowestStart = 32;
    private const int LastBlock = 15;

    private readonly IslandColumns _ground;
    private readonly Random _random;

    internal BronzeSite(IslandColumns ground, Random random)
    {
        _ground = ground;
        _random = random;
    }

    internal DungeonPlan Plan(ChunkPos chunk)
    {
        ChunkPos home = chunk;
        int height = FindHeight(home);
        for (int x = -1; x <= 1 && height <= 0; ++x)
        for (int z = -1; z <= 1 && height <= 0; ++z)
        {
            if (x == 0 && z == 0)
                continue;
            home = new ChunkPos(chunk.X + x, chunk.Z + z);
            height = FindHeight(home);
        }

        return height <= 0
            ? null
            : new BronzeLayout(_ground, _random, chunk).Build(new BlockPos(home.X << 4, height, home.Z << 4));
    }

    private int FindHeight(ChunkPos chunk)
    {
        int x = chunk.X << 4;
        int z = chunk.Z << 4;
        IslandColumn[] corners = _ground.GetAround(new BoundingBox(x, 0, z, x + LastBlock, 0, z + LastBlock));
        int roomHeight = BronzeRooms.BossRoomHeight;
        int height = 0;
        int thickest = roomHeight + 2;
        int thickness = 0;
        for (int y = LowestStart; y <= IslandNoise.Height; ++y)
        {
            if (Array.TrueForAll(corners, corner => corner.IsSolid(y)))
            {
                ++thickness;
                continue;
            }

            if (thickness > thickest)
            {
                thickest = thickness;
                height = y;
            }

            thickness = 0;
        }

        return height - (thickest + roomHeight) / 2;
    }
}
