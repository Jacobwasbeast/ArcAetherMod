using Arc.Api.BlockEntities;
using Arc.Api.Content;
using Arc.Api.ObjectBuilder;
using Arc.Api.Tool;
using ArcAether.Building;
using ArcAether.Woods;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Building;
using ConsolesForever.Blocks.Decoration;
using ConsolesForever.Items;

namespace ArcAether.Furniture;

internal static class SkyrootFurniture
{
    internal const string SignWood = AetherMod.Id + ":skyroot";

    private const string SignName = "skyroot_sign";
    private const float ShelfHardness = 1.5f;
    private const float SignHardness = 1.0f;
    private const float BedHardness = 0.2f;
    private const int ShelfFuel = 300;
    private const int SignFuel = 200;
    private const int ShelfIgnition = 30;
    private const int ShelfBurning = 20;

    internal static Block Bookshelf { get; private set; }
    internal static SkyrootBedBlock Bed { get; private set; }
    internal static BlockEntityType<SkyrootBedBlockEntity> BedType { get; private set; }

    internal static void Register()
    {
        Bookshelf = BuildingBlocks.Add("skyroot_bookshelf", new BookshelfBlock(), Carpentry(ShelfHardness),
            AetherShelves.FunctionalBlocks);
        FlammableBlockRegistry.GetDefaultInstance().Add(Bookshelf, ShelfIgnition, ShelfBurning);
        FuelRegistry.Instance.Add(Item.ByBlock(Bookshelf), ShelfFuel);
        RegisterSign();
        RegisterBed();
    }

    private static void RegisterSign()
    {
        ArcBlockSettings settings = Carpentry(SignHardness).NonOpaque();
        Block standing = new StandingSignBlock().SetWood(SignWood, SkyrootWood.Planks);
        Block wall = AetherRegistry.AddBlock("skyroot_wall_sign",
            new WallSignBlock().SetWood(SignWood, SkyrootWood.Planks), settings);
        BuildingBlocks.Add(SignName, standing, new SignItem(standing, wall), settings, AetherShelves.FunctionalBlocks);
        Item.MapBlockItem(wall, AetherRegistry.Id(SignName).ToString());
        FuelRegistry.Instance.Add(Item.ByBlock(standing), SignFuel);
    }

    private static void RegisterBed()
    {
        SkyrootBedBlock bed = SkyrootBedBlock.Make();
        ArcBlockSettings settings = ArcBlockSettings.Of(Material.Wool, MaterialColor.ColorCyan).Strength(BedHardness)
            .Sounds(SoundType.Wood).NonOpaque();
        Bed = BuildingBlocks.Add("skyroot_bed", bed, new BedItem(bed) { MaxStackSize = 1 }, settings,
            AetherShelves.FunctionalBlocks);
        BedType = AetherRegistry.AddType("skyroot_bed", () => new SkyrootBedBlockEntity(), bed);
    }

    private static ArcBlockSettings Carpentry(float hardness) =>
        ArcBlockSettings.Of(Material.Wood, MaterialColor.Wood).Strength(hardness).Sounds(SoundType.Wood)
            .BreakByTool(ArcToolTags.Axes);
}
