using System;
using System.Collections.Generic;
using ArcAether.Dungeons.Layout;
using ArcAether.Terrain;
using ConsolesForever.Core;
using ConsolesForever.Util.Math;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcAether.Dungeons.Gold;

internal sealed class GoldLayout
{
    private const int FewestStubs = 8;
    private const int ExtraStubs = 5;
    private const float Radius = 24.0f;
    private const float NearestStub = 0.7f;
    private const float StubSpread = 0.125f;
    private const float StubDrop = 0.3f;
    private const int Caves = 18;
    private const int CaveReach = 24;
    private const int IslandOdds = 16;
    private const int StubOdds = 64;

    private readonly IslandColumns _ground;
    private readonly Random _random;
    private readonly List<DungeonPiece> _pieces = new();
    private readonly List<DungeonPiece> _groves = new();

    internal GoldLayout(IslandColumns ground, Random random)
    {
        _ground = ground;
        _random = random;
    }

    internal DungeonPlan Build(BlockPos start)
    {
        Rotation rotation = Rotation.Values[_random.NextInt(Rotation.Values.Length)];
        start = start.Above(FindRise(start, rotation));
        TemplatePiece island = GoldRooms.MakeLand("island", start);
        BlockPos center = island.Box.GetCenter();
        _pieces.Add(island);
        _groves.Add(new GoldenGrove(island.Box, IslandOdds, true));
        AddStubs(center);
        for (int i = 0; i < Caves; ++i)
            _pieces.Add(new GumdropCave(center.Offset(Stray(), Stray(), Stray()), _random));
        BossRoomPiece bossRoom = GoldRooms.MakeBossRoom(center, rotation);
        _pieces.Add(GoldRooms.MakeTunnel(bossRoom.Box, rotation));
        _pieces.Add(bossRoom);
        _pieces.AddRange(_groves);
        return new DungeonPlan(DungeonKind.Gold, start, _pieces);
    }

    private int FindRise(BlockPos start, Rotation rotation)
    {
        BlockPos center = GoldRooms.MakeLand("island", start).Box.GetCenter();
        TemplatePiece tunnel = GoldRooms.MakeTunnel(GoldRooms.MakeBossRoom(center, rotation).Box, rotation);
        BlockPos mouth = RoomWalls.FindOpening(tunnel.Box, tunnel.Facing, GoldRooms.TunnelWidth);
        return Math.Max(_ground.Get(mouth.X, mouth.Z).FindTop() - tunnel.Box.Y0, 0);
    }

    private void AddStubs(BlockPos center)
    {
        for (int left = FewestStubs + _random.NextInt(ExtraStubs); left > 0; --left)
        {
            float angle = _random.NextFloat() * MathF.PI * 2.0f;
            float distance = (_random.NextFloat() * StubSpread + NearestStub) * Radius;
            int drop = Mth.Floor(Radius * _random.NextFloat() * StubDrop);
            TemplatePiece stub = GoldRooms.MakeStub(center.Offset(Mth.Floor(Mth.Cos(angle) * distance), -drop,
                Mth.Floor(-Mth.Sin(angle) * distance)));
            _pieces.Add(stub);
            _groves.Add(new GoldenGrove(stub.Box, StubOdds, false));
        }
    }

    private int Stray() => _random.NextInt(CaveReach) - _random.NextInt(CaveReach);
}
