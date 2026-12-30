using Arc.Api.ObjectBuilder;
using Arc.Api.Tool;
using ArcAether.Building;
using ConsolesForever.Blocks;

namespace ArcAether.Ground;

internal static class AetherGround
{
    private const float SoilHardness = 0.2f;
    private const float QuicksoilHardness = 0.5f;

    internal static Block Dirt { get; private set; }
    internal static AetherGrassBlock Grass { get; private set; }
    internal static AetherGrassBlock EnchantedGrass { get; private set; }
    internal static Block Quicksoil { get; private set; }

    internal static void Register()
    {
        Grass = Add("aether_grass_block", new AetherGrassBlock(MaterialColor.WarpedWartBlock, true),
            Dug(Material.Grass, SoilHardness).Sounds(SoundType.Grass).TicksRandomly());
        EnchantedGrass = Add("enchanted_aether_grass_block", new AetherGrassBlock(MaterialColor.Gold, false),
            Dug(Material.Grass, SoilHardness).Sounds(SoundType.Grass).TicksRandomly());
        Dirt = Add("aether_dirt", new DoubleDropBlock(Material.Dirt, MaterialColor.TerracottaCyan),
            Dug(Material.Dirt, SoilHardness).Sounds(SoundType.Gravel));
        Quicksoil = Add("quicksoil", new QuicksoilBlock(),
            Dug(Material.Sand, QuicksoilHardness).Sounds(SoundType.Sand).Slipperiness(SlickGround.Friction));
    }

    private static T Add<T>(string name, T block, ArcBlockSettings settings) where T : Block =>
        BuildingBlocks.Add(name, block, settings, AetherShelves.NaturalBlocks);

    private static ArcBlockSettings Dug(Material material, float hardness) =>
        ArcBlockSettings.Of(material).Strength(hardness).BreakByTool(ArcToolTags.Shovels).BreakByHand(true);
}
