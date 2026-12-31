using Arc.Api.ObjectBuilder;
using Arc.Api.Tool;
using ArcAether.Building;
using ArcAether.Floating;
using ConsolesForever.Blocks;

namespace ArcAether.Ores;

internal static class AetherOres
{
    private const int StoneLevel = 1;
    private const int IronLevel = 2;
    private const float OreHardness = 3.0f;
    private const float BlockHardness = 5.0f;
    private const float BlockResistance = 6.0f;
    private const int AmbrosiumMost = 2;
    private const int ZaniteLeast = 3;
    private const int ZaniteMost = 5;

    internal static Block Ambrosium { get; private set; }
    internal static Block Zanite { get; private set; }
    internal static Block Gravitite { get; private set; }
    internal static Block AmbrosiumBlock { get; private set; }
    internal static Block ZaniteBlock { get; private set; }
    internal static Block EnchantedGravitite { get; private set; }

    internal static void Register()
    {
        Ambrosium = BuildingBlocks.Add("ambrosium_ore", new AetherOreBlock(0, AmbrosiumMost),
            Mined(MaterialColor.Cloth, 0).Strength(OreHardness), AetherShelves.NaturalBlocks);
        Zanite = BuildingBlocks.Add("zanite_ore", new AetherOreBlock(ZaniteLeast, ZaniteMost),
            Mined(MaterialColor.Cloth, StoneLevel).Strength(OreHardness), AetherShelves.NaturalBlocks);
        Gravitite = BuildingBlocks.Add("gravitite_ore", new FloatingBlock(Material.Stone, false),
            Mined(MaterialColor.Cloth, IronLevel).Strength(OreHardness).TicksRandomly(),
            AetherShelves.NaturalBlocks);
        AmbrosiumBlock = AddStorage("ambrosium_block", new Block(Material.Stone), MaterialColor.ColorYellow, 0);
        ZaniteBlock = AddStorage("zanite_block", new Block(Material.Stone), MaterialColor.ColorPurple, StoneLevel);
        EnchantedGravitite = AddStorage("enchanted_gravitite", new FloatingBlock(Material.Stone, true),
            MaterialColor.ColorPink, IronLevel);
    }

    private static Block AddStorage(string name, Block block, MaterialColor color, int level) =>
        BuildingBlocks.Add(name, block, Mined(color, level).Strength(BlockHardness, BlockResistance)
            .Sounds(SoundType.Metal), AetherShelves.BuildingBlocks);

    private static ArcBlockSettings Mined(MaterialColor color, int level) =>
        ArcBlockSettings.Of(Material.Stone, color).BreakByTool(ArcToolTags.Pickaxes, level).BreakByHand(false);
}
