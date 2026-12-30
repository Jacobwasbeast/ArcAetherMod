using ArcAether.Mobs;
using ArcAether.Mobs.Animals;
using ConsolesForever.Levels.Biomes;

namespace ArcAether.Terrain;

internal static class AetherSpawns
{
    internal static void Fill(Biome biome)
    {
        AddHerd(biome, AetherAnimals.Phyg, 10, 3, 4);
        AddHerd(biome, AetherAnimals.Sheepuff, 12, 3, 4);
        AddHerd(biome, AetherAnimals.FlyingCow, 12, 2, 5);
    }

    private static void AddHerd(Biome biome, MobKind kind, int weight, int fewest, int most) =>
        biome.Creatures.Add(new MobSpawnerData(weight, kind.GameType, fewest, most));
}
