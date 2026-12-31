using System;
using ArcAether.Time;
using ConsolesForever.Levels.Dimensions;
using ConsolesForever.Levels.Generation;
using ConsolesForever.Util.Math;

namespace ArcAether.Terrain;

public sealed class AetherDimension : Dimension
{
    private const float CloudHeight = 9.5f;
    private const float TwilightReach = 0.4f;
    private const float FaintestTwilight = 0.01f;

    internal AetherClock Clock { get; } = new();

    public override void Init()
    {
        HasSkyLight = 1;
        SeaLevel = 0;
        BiomeSource = new AetherBiomeSource(Level.GetSeed());
    }

    public override ChunkGenerator CreateRandomLevelGenerator() => new AetherGenerator(Level);

    public override ChunkGenerator CreateFlatLevelSource() => CreateRandomLevelGenerator();

    public override float GetTimeOfDay(long time, float partialTick) =>
        base.GetTimeOfDay(Clock.OverworldTime, Clock.GetOverworldFraction(partialTick));

    public override float[] GetSunriseColor(float celestialAngle, float timeOfDay)
    {
        float height = Mth.Cos(celestialAngle * MathF.Tau);
        if (Math.Abs(height) > TwilightReach)
            return null;
        float blend = height / TwilightReach * 0.5f + 0.5f;
        float strength = Mth.Lerp(FaintestTwilight, 1.0f, Mth.Sin(blend * MathF.PI));
        SunriseColor[0] = blend * 0.3f + 0.65f;
        SunriseColor[1] = blend * blend * 0.7f + 0.25f;
        SunriseColor[2] = 0.4f;
        SunriseColor[3] = strength * strength;
        return SunriseColor;
    }

    public override int GetMoonPhase(long time) => base.GetMoonPhase(Clock.OverworldTime);

    public override float GetCloudHeight() => CloudHeight;

    public override bool IsInfinite() => true;

    public override bool IsVast() => true;
}
