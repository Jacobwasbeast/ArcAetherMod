using System.Collections.Generic;
using Arc.Api.Content;
using Arc.Api.ObjectBuilder;
using ArcAether.Building;
using ArcAether.Trees;
using ArcAether.Trees.Features;
using ConsolesForever.Blocks;

namespace ArcAether.Plants;

internal static class AetherPlants
{
    private const float BushHardness = 0.2f;
    private const int BushIgnition = 30;
    private const int StemIgnition = 60;
    private const int BushBurning = 60;
    private const int StemBurning = 100;

    private static readonly List<Block> s_pots = new();

    internal static BerryBushBlock BerryBush { get; private set; }
    internal static BerryBushStemBlock BerryBushStem { get; private set; }
    internal static Block PurpleFlower { get; private set; }
    internal static Block WhiteFlower { get; private set; }
    internal static Block SkyrootSapling { get; private set; }
    internal static Block GoldenOakSapling { get; private set; }
    internal static IReadOnlyList<Block> Pots => s_pots;

    internal static void Register()
    {
        BerryBush = Add("berry_bush", new BerryBushBlock(), Leafy().Strength(BushHardness));
        BerryBushStem = Add("berry_bush_stem", new BerryBushStemBlock(), Leafy().Strength(BushHardness));
        PurpleFlower = Add("purple_flower", new AetherFlowerBlock(), Leafy().BreakInstantly());
        WhiteFlower = Add("white_flower", new AetherFlowerBlock(), Leafy().BreakInstantly());
        SkyrootSapling = Add("skyroot_sapling", new AetherSaplingBlock(new SkyrootTreeFeature(true)),
            Leafy().BreakInstantly());
        GoldenOakSapling = Add("golden_oak_sapling", new AetherSaplingBlock(new GoldenOakTreeFeature(true)),
            Leafy().BreakInstantly());
        FlammableBlockRegistry fire = FlammableBlockRegistry.GetDefaultInstance();
        fire.Add(BerryBush, BushIgnition, BushBurning);
        fire.Add(BerryBushStem, StemIgnition, StemBurning);
        fire.Add(PurpleFlower, StemIgnition, StemBurning);
        fire.Add(WhiteFlower, StemIgnition, StemBurning);
    }

    private static T Add<T>(string name, T plant, ArcBlockSettings settings) where T : Block
    {
        BuildingBlocks.Add(name, plant, settings, AetherShelves.NaturalBlocks);
        s_pots.Add(AetherRegistry.AddBlock("potted_" + name, new PottedPlantBlock(plant),
            ArcBlockSettings.Of(Material.Decoration).BreakInstantly().NonOpaque()));
        return plant;
    }

    private static ArcBlockSettings Leafy() =>
        ArcBlockSettings.Of(Material.Plant, MaterialColor.Grass).Sounds(SoundType.Grass).NonOpaque();
}
