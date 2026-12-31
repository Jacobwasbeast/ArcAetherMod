using System.Collections.Generic;
using ArcAether.Clouds;
using ArcAether.Dungeons.Layout;
using ArcAether.Ground;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Levels.Chunks;
using ConsolesForever.Util.Math;

namespace ArcAether.Dungeons.Silver;

internal sealed class CloudBed : DungeonPiece
{
    private const int Puffs = 100;
    private const int Steps = 10;
    private const int Length = 77;
    private const int Breadth = 50;
    private const int LengthMargin = 11;
    private const int BreadthMargin = 10;
    private const int LeastSpan = 3;
    private const int SpanRange = 4;
    private const int Thickness = 2;
    private const int Roundness = 4;
    private const int LastBlock = 15;

    private readonly List<BlockPos> _blocks = new();

    private CloudBed(BoundingBox box) : base(box)
    {
    }

    internal static void Spread(Random random, BlockPos corner, Direction ahead, List<DungeonPiece> pieces)
    {
        bool runsNorth = ahead.StepX == 0;
        int width = runsNorth ? Breadth : Length;
        int depth = runsNorth ? Length : Breadth;
        int left = corner.X - (ahead == Direction.South || ahead == Direction.East
            ? GetMargin(runsNorth)
            : width - GetMargin(runsNorth));
        int back = corner.Z - (ahead == Direction.South || ahead == Direction.West
            ? GetMargin(!runsNorth)
            : depth - GetMargin(!runsNorth));
        var seen = new HashSet<BlockPos>();
        for (int i = 0; i < Puffs; ++i)
            Drift(random, new BlockPos(left + random.NextInt(width), corner.Y - 1, back + random.NextInt(depth)), seen);
        var beds = new Dictionary<long, CloudBed>();
        foreach (BlockPos pos in seen)
        {
            long chunk = ChunkPos.AsLong(pos.X >> 4, pos.Z >> 4);
            if (!beds.TryGetValue(chunk, out CloudBed bed))
            {
                int x = pos.X >> 4 << 4;
                int z = pos.Z >> 4 << 4;
                beds.Add(chunk, bed = new CloudBed(new BoundingBox(x, corner.Y, z, x + LastBlock, corner.Y,
                    z + LastBlock)));
                pieces.Add(bed);
            }

            bed._blocks.Add(pos);
        }
    }

    internal override void Build(Level level, BoundingBox clip, Random random)
    {
        BlockState cloud = AetherClouds.Cold.DefaultBlockState.SetValue(DoubleDrops.Property, true);
        foreach (BlockPos pos in _blocks)
            if (clip.IsInside(pos) && level.IsEmptyBlock(pos))
                level.SetBlock(pos, cloud, Block.UpdateClients, false);
    }

    private static int GetMargin(bool isAcross) => isAcross ? BreadthMargin : LengthMargin;

    private static void Drift(Random random, BlockPos pos, HashSet<BlockPos> seen)
    {
        int x = pos.X;
        int y = pos.Y;
        int z = pos.Z;
        int leanX = random.NextInt(3) - 1;
        int leanZ = random.NextInt(3) - 1;
        for (int i = 0; i < Steps; ++i)
        {
            x += random.NextInt(3) - 1 + leanX;
            if (random.NextBoolean())
                y += random.NextInt(3) - 1;
            z += random.NextInt(3) - 1 + leanZ;
            Fill(random, new BlockPos(x, y, z), seen);
        }
    }

    private static void Fill(Random random, BlockPos pos, HashSet<BlockPos> seen)
    {
        for (int x = 0; x < random.NextInt(SpanRange) + LeastSpan; ++x)
        for (int y = 0; y < Thickness; ++y)
        for (int z = 0; z < random.NextInt(SpanRange) + LeastSpan; ++z)
            if (x + y + z < Roundness + random.NextInt(2))
                seen.Add(pos.Offset(x, y, z));
    }
}
