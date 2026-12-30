using System;

namespace ArcAether.Time;

public sealed class AetherClock
{
    internal const int TicksPerDay = OverworldDay * Slowness;

    private const int OverworldDay = 24000;
    private const int Slowness = 3;
    private const int Noon = TicksPerDay / 4;
    private const int LateNight = TicksPerDay / 4 * 3;
    private const long Drift = 10;

    internal long DayTime { get; private set; } = Noon;

    internal bool IsEternalDay { get; private set; } = true;

    internal int TimeOfDay => (int)(DayTime % TicksPerDay);

    internal long OverworldTime => DayTime / Slowness;

    internal ClockReading Reading => new(DayTime, IsEternalDay);

    internal ClockReading Shared { get; private set; }

    internal float GetOverworldFraction(float partialTick) => (DayTime % Slowness + partialTick) / Slowness;

    internal void Tick()
    {
        if (!IsEternalDay)
        {
            ++DayTime;
            return;
        }

        int time = TimeOfDay;
        if (time > LateNight)
            time -= TicksPerDay;
        DayTime += Math.Clamp(Noon - time, -Drift, Drift);
    }

    internal void Adopt(ClockReading reading)
    {
        DayTime = reading.DayTime;
        IsEternalDay = reading.IsEternalDay;
        Shared = reading;
    }

    internal void MarkShared() => Shared = Reading;

    internal void SetDayTime(long time) => DayTime = Math.Max(time, 0);

    internal void SetTimeOfDay(int time) => DayTime += Math.Clamp(time, 0, TicksPerDay - 1) - TimeOfDay;

    internal void SetEternalDay(bool isEternal) => IsEternalDay = isEternal;

    internal void SkipToMorning() => DayTime += TicksPerDay - TimeOfDay;
}
