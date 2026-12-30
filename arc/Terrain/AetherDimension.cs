using ConsolesForever.Levels.Dimensions;
using ConsolesForever.Levels.Generation;

namespace ArcAether.Terrain;

public sealed class AetherDimension : Dimension
{
    private const float CloudHeight = -5.0f;

    public override void Init()
    {
        HasSkyLight = 1;
        SeaLevel = 0;
        BiomeSource = new AetherBiomeSource(Level.GetSeed());
    }

    public override ChunkGenerator CreateRandomLevelGenerator() => new AetherGenerator(Level);

    public override ChunkGenerator CreateFlatLevelSource() => CreateRandomLevelGenerator();

    public override float GetCloudHeight() => CloudHeight;

    public override bool IsInfinite() => true;

    public override bool IsVast() => true;
}
