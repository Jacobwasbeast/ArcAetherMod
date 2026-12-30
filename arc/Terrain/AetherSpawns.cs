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
        AddHerd(biome, AetherAnimals.Aerbunny, 11, 3, 3);
        AddHerd(biome, AetherAnimals.Moa, 8, 1, 3);
        biome.AmbientCreatures.Add(new MobSpawnerData(10, AetherAnimals.Aerwhale.GameType, 1, 1));
        biome.SpawnCosts[AetherAnimals.Aerwhale.GameType] = new MobSpawnCost(0.5, 0.11);
    }

    private static void AddHerd(Biome biome, MobKind kind, int weight, int fewest, int most) =>
        biome.Creatures.Add(new MobSpawnerData(weight, kind.GameType, fewest, most));
}
