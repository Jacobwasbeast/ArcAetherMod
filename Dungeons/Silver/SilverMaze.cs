using System;
using System.Collections.Generic;
using ConsolesForever.Core;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcAether.Dungeons.Silver;

internal sealed class SilverMaze
{
    internal const int Size = 3;

    private const int LoopOdds = 3;
    private const int BareOdds = 3;

    private static readonly Direction[] s_sides =
        { Direction.North, Direction.West, Direction.South, Direction.East };

    private readonly Random _random;
    private readonly SilverRoom[,,] _rooms = new SilverRoom[Size, Size, Size];

    internal SilverMaze(Random random)
    {
        _random = random;
        AddStairs();
        for (int y = 0; y < Size; ++y)
        {
            Connect(1, y, 1, SilverRoom.None);
            for (int z = 0; z < Size; ++z)
            for (int x = 0; x < Size; ++x)
                if ((_rooms[x, y, z] & SilverRoom.Used) == 0 && _random.NextInt(BareOdds) != 0)
                    _rooms[x, y, z] |= SilverRoom.Chest;
        }
    }

    internal SilverRoom Get(int x, int y, int z) => _rooms[x, y, z];

    private void AddStairs()
    {
        int last = _random.NextInt(Size);
        _rooms[last, 0, 0] = SilverRoom.FinalStairs;
        _rooms[last, 1, 0] = SilverRoom.StairsMiddle;
        _rooms[last, 2, 0] = SilverRoom.StairsTop;
        int first = _random.NextInt(Size);
        _rooms[first, 0, 1] = SilverRoom.Stairs;
        _rooms[first, 1, 1] = SilverRoom.StairsTop;
        int second = _random.NextInt(Size);
        _rooms[second, 1, 2] = SilverRoom.Stairs;
        _rooms[second, 2, 2] = SilverRoom.StairsTop;
    }

    private bool Connect(int x, int y, int z, SilverRoom avoided)
    {
        if (x is < 0 or >= Size || z is < 0 or >= Size)
            return false;
        SilverRoom room = _rooms[x, y, z];
        if ((room & avoided) != 0)
            return false;
        if (room.HasFlag(SilverRoom.Visited))
            return _random.NextInt(LoopOdds) == 0;
        _rooms[x, y, z] |= SilverRoom.Visited;
        SilverRoom kept = FindClashes(room);
        var sides = new List<Direction>(s_sides);
        while (sides.Count > 0)
        {
            int index = _random.NextInt(sides.Count);
            Direction side = sides[index];
            sides.RemoveAt(index);
            if (Connect(x + side.StepX, y, z + side.StepZ, kept))
                Open(x + Math.Max(side.StepX, 0), y, z + Math.Max(side.StepZ, 0), side);
        }

        return true;
    }

    private void Open(int x, int y, int z, Direction side) =>
        _rooms[x, y, z] |= side.StepX == 0 ? SilverRoom.NorthDoor : SilverRoom.WestDoor;

    private static SilverRoom FindClashes(SilverRoom room)
    {
        SilverRoom clashes = SilverRoom.FinalStairs | SilverRoom.StairsMiddle;
        if (room.HasFlag(SilverRoom.StairsTop))
            clashes |= SilverRoom.Stairs;
        if (room.HasFlag(SilverRoom.Stairs))
            clashes |= SilverRoom.StairsTop;
        return clashes;
    }
}
