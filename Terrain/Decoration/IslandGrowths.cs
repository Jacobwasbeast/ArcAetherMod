using System.Collections.Generic;
using ArcAether.Building;
using ArcAether.Ground;
using ArcAether.Ores;
using ArcAether.Plants;
using ArcAether.Terrain.Features;
using ArcAether.Trees.Features;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Levels.Biomes;
using ConsolesForever.Levels.Generation.Features;
using GameBlocks = ConsolesForever.Blocks.Blocks;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcAether.Terrain.Decoration;

internal static class IslandGrowths
{
    private const int TopStone = 128;
    private const float HalfHidden = 0.5f;
    private const double GrassScale = 200.0;
    private const double GrassThreshold = -0.8;
    private const int ExtraTreeOdds = 10;

    private static readonly List<IslandGrowth> s_all = new();

    internal static IReadOnlyList<IslandGrowth> All => s_all;

    internal static void Register()
    {
        s_all.Add(new SurfaceGrowth(new QuicksoilShelfFeature())
        {
            StartsAtCorner = true, Rarity = 5, AvoidsDungeons = true
        });
        s_all.Add(new SurfaceGrowth(new PondFeature()) { StartsAtCorner = true, Rarity = 15 });
        AddOres();
        s_all.Add(new DepthGrowth(new HolystoneSpringFeature(), 8, TopStone) { Count = 30, AvoidsDungeons = true });
        AddTrees();
        AddPlants();
        s_all.Add(new DepthGrowth(new CrystalIslandFeature(), 32, 96) { Rarity = 50, AvoidsDungeons = true });
    }

    private static void AddOres()
    {
        AddOre(AetherGround.Dirt, 33, 20, TopStone);
        AddOre(AetherMasonry.Icestone, 32, 10, TopStone);
        AddOre(AetherOres.Ambrosium, 16, 20, TopStone);
        AddOre(AetherOres.Zanite, 5, 14, 75, HalfHidden);
        AddOre(AetherOres.Gravitite, 3, 5, 74, HalfHidden);
        s_all.Add(new DepthGrowth(new HolystoneOreFeature(AetherOres.Gravitite, 4, 0.0f), -58, 74)
        {
            Count = 7, IsCentred = true
        });
    }

    private static void AddOre(Block ore, int size, int count, int highest, float hidden = 0.0f) =>
        s_all.Add(new DepthGrowth(new HolystoneOreFeature(ore, size, hidden), 0, highest) { Count = count });

    private static void AddTrees()
    {
        AddTrees(SkyBiome.Forest, 6);
        AddTrees(SkyBiome.Grove, 2);
        s_all.Add(new LayerGrowth(new IslandTreeFeature(), (random, corner) => 1)
        {
            Biome = SkyBiome.Meadow, AvoidsDungeons = true
        });
        AddTrees(SkyBiome.Woodland, 5);
        s_all.Add(new SurfaceGrowth(new HolidayTreeFeature()) { Rarity = 75 });
    }

    private static void AddTrees(SkyBiome biome, int count) =>
        s_all.Add(new LayerGrowth(new IslandTreeFeature(),
            (random, corner) => count + (random.NextInt(ExtraTreeOdds) == 0 ? 1 : 0))
        {
            Biome = biome, AvoidsDungeons = true
        });

    private static void AddPlants()
    {
        AddPatch(GameBlocks.Grass, 32, 1, (random, corner) => IsLush(corner) ? 10 : 5);
        AddPatch(GameBlocks.TallGrass, 96, 32, (random, corner) => IsLush(corner) ? 7 : 0);
        AddPatch(AetherPlants.WhiteFlower, 64, 8, (random, corner) => 1);
        AddPatch(AetherPlants.PurpleFlower, 64, 16, (random, corner) => 1);
        AddPatch(AetherPlants.BerryBush, 32, 8, (random, corner) => 1);
    }

    private static void AddPatch(Block plant, int tries, int rarity, System.Func<Random, BlockPos, int> count) =>
        s_all.Add(new LayerGrowth(new PlantPatchFeature(plant, tries), count) { Rarity = rarity });

    private static bool IsLush(BlockPos corner) =>
        Biome.BiomeInfoNoise.GetValue(corner.X / GrassScale, corner.Z / GrassScale) >= GrassThreshold;
}
