using System;
using ConsolesForever.Nbt;

namespace ArcAether.Machines;

internal sealed class Burning
{
    internal const int FuelLeftData = 0;
    internal const int FuelTotalData = 1;
    internal const int ProgressData = 2;
    internal const int WorkTicksData = 3;
    internal const int DataCount = 4;

    private const int CoolingSpeed = 2;

    private readonly int[] _data = new int[DataCount];

    internal bool IsLit => FuelLeft > 0;

    private ref int FuelLeft => ref _data[FuelLeftData];

    private ref int FuelTotal => ref _data[FuelTotalData];

    private ref int Progress => ref _data[ProgressData];

    private ref int WorkTicks => ref _data[WorkTicksData];

    internal int this[int id]
    {
        get => _data[id];
        set => _data[id] = value;
    }

    internal void Light(int ticks) => FuelLeft = FuelTotal = ticks;

    internal void Fade() => FuelLeft = Math.Max(FuelLeft - 1, 0);

    internal void Cool() => Progress = Math.Max(Progress - CoolingSpeed, 0);

    internal void Stop() => Progress = 0;

    internal void Restart(int workTicks)
    {
        Progress = 0;
        WorkTicks = workTicks;
    }

    internal bool Advance() => ++Progress >= WorkTicks;

    internal void Load(CompoundTag tag)
    {
        FuelLeft = tag.GetInt("LitTime");
        FuelTotal = tag.GetInt("LitDuration");
        Progress = tag.GetInt("Progress");
        WorkTicks = tag.GetInt("WorkTicks");
    }

    internal void Save(CompoundTag tag)
    {
        tag.PutInt("LitTime", FuelLeft);
        tag.PutInt("LitDuration", FuelTotal);
        tag.PutInt("Progress", Progress);
        tag.PutInt("WorkTicks", WorkTicks);
    }

    internal void CopyTo(Burning other) => _data.CopyTo(other._data, 0);
}
