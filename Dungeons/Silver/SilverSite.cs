using System;
using ArcAether.Dungeons.Layout;
using ArcAether.Terrain;
using ConsolesForever.Core;
using ConsolesForever.Levels.Chunks;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcAether.Dungeons.Silver;

internal sealed class SilverSite
{
    private const int ChunkCenter = 8;
    private const int Ceiling = 128;
    private const int BelowGround = 2;
    private const int AboveGround = 18;
    private const int LowestStart = 35;
    private const int StartRange = 70;
    private const int HeightRolls = 5;
    private const int RaisedRolls = 3;
    private const int ToTemple = 54;
    private const int ToSide = 15;

    private readonly IslandColumns _ground;
    private readonly Random _random;

    internal SilverSite(IslandColumns ground, Random random)
    {
        _ground = ground;
        _random = random;
    }

    internal DungeonPlan Plan(ChunkPos chunk)
    {
        int x = (chunk.X << 4) + ChunkCenter;
        int z = (chunk.Z << 4) + ChunkCenter;
        var start = new BlockPos(x, FindHeight(x, z), z);
        Rotation rotation = Rotation.Values[_random.NextInt(Rotation.Values.Length)];
        BlockPos corner = start.Relative(rotation.Rotate(Direction.North), ToTemple)
            .Relative(rotation.Rotate(Direction.West), ToSide);
        return new SilverLayout(_random, rotation).Build(start, corner);
    }

    private int FindHeight(int x, int z)
    {
        int lowest = _ground.Get(x, z).FindTop() - BelowGround;
        if (_random.NextInt(HeightRolls) >= RaisedRolls)
            return Math.Max(lowest, LowestStart + _random.NextInt(StartRange));
        int height = lowest + AboveGround;
        return height < Ceiling ? height + _random.NextInt(Ceiling - height) : height;
    }
}
