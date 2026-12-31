using System;
using System.Collections.Generic;
using Arc.Api.Tags;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Levels.Chunks;

namespace ArcAether.Portals;

internal sealed class PortalGround
{
    private const int Reach = 64;
    private const int LeastRoom = 3;
    private const int Headroom = 4;
    private const int FrameLeft = -1;
    private const int FrameRight = 2;
    private const int FrameTop = 3;

    private static readonly Tag<Block> s_unfit = TagRegistry.Block(AetherRegistry.Id("aether_portal_blacklist"));

    private readonly Level _level;
    private readonly BlockPos _wanted;
    private readonly Direction _along;
    private readonly Direction _across;
    private readonly HashSet<ChunkPos> _ready = new();
    private BlockPos? _roomy;
    private BlockPos? _tight;
    private long _roomyDistance = long.MaxValue;
    private long _tightDistance = long.MaxValue;

    private PortalGround(Level level, BlockPos wanted, DirectionAxis axis)
    {
        _level = level;
        _wanted = wanted;
        _along = PortalShape.AlongOf(axis);
        _across = _along.GetClockWise();
    }

    internal static BlockPos? Find(Level level, BlockPos wanted, DirectionAxis axis)
    {
        var search = new PortalGround(level, wanted, axis);
        for (int ring = 0; ring <= Reach && (long)ring * ring < search._roomyDistance; ++ring)
            search.SearchRing(ring);
        return search._roomy ?? search._tight;
    }

    private void SearchRing(int ring)
    {
        for (int x = -ring; x <= ring; ++x)
        {
            int step = x == -ring || x == ring || ring == 0 ? 1 : 2 * ring;
            for (int z = -ring; z <= ring; z += step)
                SearchColumn(_wanted.X + x, _wanted.Z + z);
        }
    }

    private void SearchColumn(int x, int z)
    {
        if (!_level.WorldBorder.IsWithinBounds(new BlockPos(x, 0, z)))
            return;
        Prepare(new ChunkPos(x >> 4, z >> 4));
        int top = Level.MaxBuildHeight - 1;
        for (int y = Math.Min(top, _level.GetHeightmapHeight(x, z) + 1); y > 0; --y)
        {
            if (!_level.IsEmptyBlock(new BlockPos(x, y, z)))
                continue;
            int ceiling = y;
            while (y > 0 && _level.IsEmptyBlock(new BlockPos(x, y - 1, z)))
                --y;
            int room = ceiling - y;
            if (y > 0 && y + Headroom <= top && (room == 0 || room >= LeastRoom))
                Consider(new BlockPos(x, y, z));
        }
    }

    private void Prepare(ChunkPos chunk)
    {
        if (!_ready.Add(chunk))
            return;
        for (int x = -1; x <= 1; ++x)
        for (int z = -1; z <= 1; ++z)
            _level.ChunkSource.Create(chunk.X + x, chunk.Z + z);
    }

    private void Consider(BlockPos pos)
    {
        long x = pos.X - _wanted.X;
        long y = pos.Y - _wanted.Y;
        long z = pos.Z - _wanted.Z;
        long distance = x * x + y * y + z * z;
        if (distance >= _roomyDistance || !CanHold(pos))
            return;
        if (CanHold(pos.Relative(_across)) && CanHold(pos.Relative(_across, -1)))
        {
            _roomy = pos;
            _roomyDistance = distance;
        }
        else if (distance < _tightDistance)
        {
            _tight = pos;
            _tightDistance = distance;
        }
    }

    private bool CanHold(BlockPos pos)
    {
        for (int i = FrameLeft; i <= FrameRight; ++i)
        {
            BlockPos column = pos.Relative(_along, i);
            if (_level.IsEmptyBlock(column.Below()) || s_unfit.Contains(_level.GetBlock(column.Below())))
                return false;
            for (int y = 0; y <= FrameTop; ++y)
            {
                if (!_level.IsEmptyBlock(column.Above(y)))
                    return false;
            }
        }

        return true;
    }
}
