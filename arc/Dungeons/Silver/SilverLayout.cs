using System.Collections.Generic;
using ArcAether.Dungeons.Layout;
using ConsolesForever.Core;
using ConsolesForever.Util.Math;

namespace ArcAether.Dungeons.Silver;

internal sealed class SilverLayout
{
    private const int BossRoomInset = 5;
    private const int BossRoomRise = 3;
    private const int RoomsRise = 5;
    private const int RoomStep = 7;
    private const int FloorStep = 5;
    private const int DoorInset = 3;
    private const int StairsInset = 2;
    private const int ChestInset = 3;

    private readonly Random _random;
    private readonly Rotation _rotation;
    private readonly Direction _ahead;
    private readonly Direction _side;
    private readonly List<DungeonPiece> _pieces = new();

    internal SilverLayout(Random random, Rotation rotation)
    {
        _random = random;
        _rotation = rotation;
        _ahead = rotation.Rotate(Direction.South);
        _side = rotation.Rotate(Direction.East);
    }

    internal DungeonPlan Build(BlockPos start, BlockPos corner)
    {
        CloudBed.Spread(_random, corner, _ahead, _pieces);
        TemplatePiece rear = SilverRooms.MakeTemple("rear", corner, _rotation);
        BossRoomPiece bossRoom =
            SilverRooms.MakeBossRoom(Step(corner, BossRoomInset, BossRoomInset).Above(BossRoomRise), _rotation);
        BlockPos front = corner.Relative(_ahead, SilverRooms.RearLength);
        _pieces.Add(rear);
        _pieces.Add(bossRoom);
        _pieces.Add(SilverRooms.MakeTemple("skeleton", front, _rotation));
        AddRooms(Step(front, FloorStep, -1).Above(RoomsRise));
        var plan = new DungeonPlan(DungeonKind.Silver, start, _pieces);
        bossRoom.Dungeon = plan.Bounds;
        return plan;
    }

    private void AddRooms(BlockPos corner)
    {
        var maze = new SilverMaze(_random);
        Rotation sideways = _rotation.GetRotated(Rotation.Clockwise90);
        for (int y = SilverMaze.Size - 1; y >= 0; --y)
        for (int z = 0; z < SilverMaze.Size; ++z)
        for (int x = 0; x < SilverMaze.Size; ++x)
        {
            BlockPos pos = Step(corner, x * RoomStep, z * RoomStep).Above(y * FloorStep);
            SilverRoom room = maze.Get(x, y, z);
            _pieces.Add(SilverRooms.MakeFloor(Step(pos, 1, 1).Below(), _rotation));
            AddWall(Step(pos, 1, 0), _rotation, room.HasFlag(SilverRoom.NorthDoor));
            AddWall(Step(pos, 0, 1), sideways, room.HasFlag(SilverRoom.WestDoor));
            Furnish(pos, room);
        }
    }

    private void AddWall(BlockPos pos, Rotation rotation, bool isOpen) =>
        _pieces.Add(SilverRooms.MakeTemple(isOpen ? "door" : "wall", pos, rotation));

    private void Furnish(BlockPos pos, SilverRoom room)
    {
        if (room.HasFlag(SilverRoom.FinalStairs))
        {
            _pieces.Add(SilverRooms.MakeStairs("tall_staircase", pos.Offset(StairsInset, 0, StairsInset), _rotation));
            _pieces.Add(SilverRooms.MakeTemple("boss_door", Step(pos, DoorInset, 0), _rotation));
        }
        else if (room.HasFlag(SilverRoom.Stairs))
            _pieces.Add(SilverRooms.MakeStairs("staircase", pos.Offset(StairsInset, 0, StairsInset), _rotation));
        else if (room.HasFlag(SilverRoom.Chest))
            _pieces.Add(SilverRooms.MakeChestRoom(pos.Offset(ChestInset, 0, ChestInset), _rotation));
    }

    private BlockPos Step(BlockPos pos, int side, int ahead) => pos.Relative(_side, side).Relative(_ahead, ahead);
}
