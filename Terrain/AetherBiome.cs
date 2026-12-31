using Arc.Api.Biomes;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Levels.Biomes;
using ConsolesForever.Util.Math;

namespace ArcAether.Terrain;

public sealed class AetherBiome : ArcBiome
{
    private const uint Leaves = 0xB1FFCB;

    internal AetherBiome(BiomeIDs number, BiomeProperties properties) : base(number, properties)
    {
        Monsters.Clear();
        Creatures.Clear();
        WaterCreatures.Clear();
        Chickens.Clear();
        Wolves.Clear();
        Squid.Clear();
        MushroomCows.Clear();
        Slimes.Clear();
        AmbientCreatures.Clear();
        AetherSpawns.Fill(this);
    }

    public override float GetTemperature(BlockPos pos) => Temperature;

    public override uint GetGrassColor(BlockPos pos) => Leaves;

    public override uint GetFoliageColor(BlockPos pos) => Leaves;

    public override void Decorate(Level level, Random random, BlockPos pos)
    {
    }
}
