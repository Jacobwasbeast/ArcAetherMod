using ArcAether.Dungeons.Layout;
using ArcAether.Terrain;
using ConsolesForever.Core;
using ConsolesForever.Levels.Chunks;
using ConsolesForever.Util.Math;
using System.Collections.Generic;
using System;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcAether.Dungeons.Bronze;

internal sealed class BronzeLayout
{
    private const int MostRooms = 8;
    private const int FirstRooms = 2;
    private const int Reach = 3;
    private const int BossRoomStep = 2;
    private const int LongestTunnel = 100;
    private const int RuinsInset = 3;
    private const int RuinsHeight = 4;

    private static readonly Rotation[] s_turns = { Rotation.Counterclockwise90, Rotation.None, Rotation.Clockwise90 };

    private readonly IslandColumns _ground;
    private readonly Random _random;
    private readonly ChunkPos _home;
    private readonly List<DungeonPiece> _rooms = new();
    private readonly List<BronzeLink> _links = new();

    internal BronzeLayout(IslandColumns ground, Random random, ChunkPos home)
    {
        _ground = ground;
        _random = random;
        _home = home;
    }

    internal DungeonPlan Build(BlockPos start)
    {
        if (FindBossRotation(start) is not { } rotation)
            return null;
        BossRoomPiece bossRoom = BronzeRooms.MakeBossRoom(start, rotation);
        Direction direction = bossRoom.Facing;
        BlockPos pos = RoomWalls.FindOpening(bossRoom.Box, direction, BronzeRooms.HallwaySize.X).Above(BossRoomStep);
        TemplatePiece hallway = BronzeRooms.MakeHallway(pos, rotation);
        pos = RoomWalls.FindOpening(hallway.Box, direction, BronzeRooms.RoomSize.X);
        TemplatePiece firstRoom = BronzeRooms.MakeRoom(pos, rotation);
        _rooms.Add(bossRoom);
        _rooms.Add(firstRoom);
        _links.Add(new BronzeLink(bossRoom, firstRoom, hallway, direction));
        for (int i = FirstRooms; i < MostRooms - 1; ++i)
            Grow(firstRoom, false);
        Grow(firstRoom, true);
        DigTunnel((TemplatePiece)_rooms[^1], start);
        AddRuins();
        _rooms.RemoveAt(0);
        foreach (BronzeLink link in _links)
            _rooms.Add(link.Hallway);
        _rooms.Add(bossRoom);
        return new DungeonPlan(DungeonKind.Bronze, start, _rooms);
    }

    private Rotation FindBossRotation(BlockPos start)
    {
        BlockPos size = BronzeRooms.BossRoomSize;
        var box = new BoundingBox(start.X, start.Y, start.Z, start.X + size.X, start.Y + size.Y, start.Z + size.Z);
        var rotations = new List<Rotation>(Rotation.Values);
        while (rotations.Count > 0)
        {
            Rotation rotation = Draw(rotations);
            Direction direction = rotation.Rotate(Direction.South);
            BlockPos pos = RoomWalls.FindOpening(box, direction, BronzeRooms.RoomSize.X).Offset(
                direction.StepX * (BronzeRooms.HallwaySize.Z + box.GetXSpan()), 0,
                direction.StepZ * (BronzeRooms.HallwaySize.Z + box.GetZSpan()));
            if (_ground.IsCovered(BronzeRooms.FindRoomBox(pos, rotation)))
                return rotation;
        }

        return null;
    }

    private bool Grow(TemplatePiece from, bool isLobby)
    {
        List<Rotation> rotations = FindTurns(from);
        while (rotations.Count > 0)
        {
            Rotation rotation = Draw(rotations);
            Direction direction = rotation.Rotate(Direction.South);
            if (_links.Find(link => link.Start == from && link.Direction == direction) is { } existing)
            {
                if (Grow(existing.End, isLobby))
                    return true;
                continue;
            }

            BlockPos pos = RoomWalls.FindOpening(from.Box, direction, BronzeRooms.HallwaySize.X);
            TemplatePiece hallway = BronzeRooms.MakeHallway(pos, rotation);
            pos = RoomWalls.FindOpening(hallway.Box, direction, BronzeRooms.RoomSize.X);
            TemplatePiece room = isLobby ? BronzeRooms.MakeLobby(pos, rotation) : BronzeRooms.MakeRoom(pos, rotation);
            if (!IsNearHome(pos) || !_ground.IsCovered(room.Box))
                continue;
            DungeonPiece blocking = _rooms.Find(other => other.Box.Intersects(room.Box));
            if (blocking == null)
            {
                _links.Add(new BronzeLink(from, room, hallway, direction));
                _rooms.Add(room);
                return true;
            }

            if (blocking is not BossRoomPiece && !_links.Exists(link => link.Start == blocking && link.End == from))
                _links.Add(new BronzeLink(from, room, hallway, direction));
        }

        return false;
    }

    private void DigTunnel(TemplatePiece lobby, BlockPos origin)
    {
        List<DungeonPiece> longest = null;
        List<Rotation> rotations = FindTurns(lobby);
        while (rotations.Count > 0)
        {
            var tunnel = new List<DungeonPiece>();
            bool reachesAir = DigTunnel(lobby, tunnel, Draw(rotations), origin);
            if (reachesAir || longest == null || tunnel.Count > longest.Count)
                longest = tunnel;
            if (reachesAir)
                break;
        }

        _rooms.AddRange(longest);
    }

    private bool DigTunnel(TemplatePiece lobby, List<DungeonPiece> tunnel, Rotation rotation, BlockPos origin)
    {
        BlockPos size = BronzeRooms.EntranceSize;
        Direction direction = rotation.Rotate(Direction.South);
        BlockPos pos = RoomWalls.FindOpening(lobby.Box, direction, size.X);
        tunnel.Add(BronzeRooms.MakeEntrance(pos, rotation));
        for (pos = pos.Relative(direction);
             Math.Abs(origin.X - pos.X) < LongestTunnel && Math.Abs(origin.Z - pos.Z) < LongestTunnel;
             pos = pos.Relative(direction, size.Z))
        {
            TemplatePiece piece = BronzeRooms.MakeTunnel(pos, rotation);
            if (_rooms.Exists(room => room != lobby && room.Box.Intersects(piece.Box)))
                return false;
            tunnel.Add(piece);
            IslandColumn column = _ground.Get(pos.X, pos.Z);
            if (!column.IsSolid(pos.Y) && !column.IsSolid(piece.Box.Y1))
                return true;
        }

        return false;
    }

    private void AddRuins()
    {
        DungeonPiece lobby = _rooms.FindLast(room => room.Box.GetXSpan() > RuinsInset * 2 &&
                                                     room.Box.GetZSpan() > RuinsInset * 2);
        BoundingBox box = lobby.Box;
        BlockPos center = box.GetCenter();
        int surface = _ground.Get(center.X, center.Z).FindTop() - 1;
        int roof = box.Y1 + 1;
        if (roof <= surface)
            _rooms.Add(new SurfaceRuins(_ground, new BoundingBox(box.X0 + RuinsInset, roof, box.Z0 + RuinsInset,
                box.X1 - RuinsInset, surface + RuinsHeight, box.Z1 - RuinsInset)));
    }

    private bool IsNearHome(BlockPos pos) =>
        Math.Max(Math.Abs((pos.X >> 4) - _home.X), Math.Abs((pos.Z >> 4) - _home.Z)) <= Reach;

    private Rotation Draw(List<Rotation> rotations)
    {
        int index = _random.NextInt(rotations.Count);
        Rotation rotation = rotations[index];
        rotations.RemoveAt(index);
        return rotation;
    }

    private static List<Rotation> FindTurns(TemplatePiece from)
    {
        var rotations = new List<Rotation>(s_turns.Length);
        foreach (Rotation turn in s_turns)
            rotations.Add(from.Rotation.GetRotated(turn));
        return rotations;
    }
}
