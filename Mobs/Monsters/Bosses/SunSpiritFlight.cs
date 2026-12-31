using System;
using ConsolesForever.Core;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Util.Math;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcAether.Mobs.Monsters.Bosses;

internal sealed class SunSpiritFlight
{
    private const double UsualReach = 9.0;
    private const double RoomInset = 5.0;
    private const float FullCircle = 360.0f;
    private const float HalfCircle = 180.0f;
    private const float LargestTurn = 60.0f;
    private const float FrozenPace = 0.3f;
    private const int CourseTicks = 20;
    private const int TurnOdds = 3;

    private readonly SunSpirit _spirit;
    private readonly Random _random;
    private float _course;
    private int _courseTicks;

    internal SunSpiritFlight(SunSpirit spirit)
    {
        _spirit = spirit;
        _random = spirit.GetRandom();
        _course = _random.NextFloat() * FullCircle;
    }

    internal void Tick()
    {
        if (!_spirit.IsFighting)
            return;
        bool hasTurned = TurnBack();
        double pace = _spirit.GetAttribute(SharedMonsterAttributes.MovementSpeed).GetValue();
        if (_spirit.IsFrozen)
            pace *= FrozenPace;
        _spirit.Xd = Mth.Sin(_course * Mth.DegToRad) * pace;
        _spirit.Yd = 0.0;
        _spirit.Zd = -Mth.Cos(_course * Mth.DegToRad) * pace;
        if (!hasTurned && ++_courseTicks < CourseTicks)
            return;
        if (_random.NextInt(TurnOdds) == 0)
            _course += _random.NextFloat() - _random.NextFloat() * LargestTurn;
        _course = Mth.WrapDegrees(_course);
        _courseTicks = 0;
    }

    private bool TurnBack()
    {
        Vec3 home = _spirit.Home;
        double reach = _spirit.Room is { Bounds: var room }
            ? Math.Floor((room.MaxX - room.MinX) / 2.0 - RoomInset)
            : UsualReach;
        bool hasTurned = false;
        if (IsLeaving(_spirit.Xd, _spirit.X - home.X, reach))
        {
            _course = FullCircle - _course;
            hasTurned = true;
        }

        if (IsLeaving(_spirit.Zd, _spirit.Z - home.Z, reach))
        {
            _course = HalfCircle - _course;
            hasTurned = true;
        }

        return hasTurned;
    }

    private static bool IsLeaving(double speed, double distance, double reach) =>
        speed >= 0.0 && distance >= reach || speed <= 0.0 && distance <= -reach;
}
