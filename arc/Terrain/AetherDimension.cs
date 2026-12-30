using ArcAether.Time;
using ConsolesForever.Levels.Dimensions;
using ConsolesForever.Levels.Generation;

namespace ArcAether.Terrain;

public sealed class AetherDimension : Dimension
{
    private const float CloudHeight = -5.0f;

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

    public override int GetMoonPhase(long time) => base.GetMoonPhase(Clock.OverworldTime);

    public override float GetCloudHeight() => CloudHeight;

    public override bool IsInfinite() => true;

    public override bool IsVast() => true;
}
