using Arc.Api.ObjectBuilder;
using Arc.Api.Tool;
using ArcAether.Freezing;
using ArcAether.Ground;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Building;
using ConsolesForever.Blocks.Redstone;

namespace ArcAether.Building;

internal static class AetherMasonry
{
    private const int StoneLevel = 1;
    private const int DiamondLevel = 3;
    private const int Glow = 11;
    private const float SoftHardness = 0.5f;
    private const float StoneResistance = 6.0f;
    private const float BrickHardness = 2.0f;
    private const float AerogelHardness = 1.0f;
    private const float AerogelResistance = 2000.0f;
    private const float LockedHardness = -1.0f;
    private const float LockedResistance = 3600000.0f;
    private const float GlassHardness = 0.2f;
    private const int AerogelShade = 3;

    internal static Block Holystone { get; private set; }
    internal static Block MossyHolystone { get; private set; }
    internal static Block HolystoneBricks { get; private set; }
    internal static Block Icestone { get; private set; }
    internal static Block Aerogel { get; private set; }
    internal static StoneFamily AerogelFamily { get; private set; }
    internal static Block QuicksoilGlass { get; private set; }
    internal static Block QuicksoilPane { get; private set; }
    internal static Block CarvedStone { get; private set; }
    internal static Block SentryStone { get; private set; }
    internal static Block AngelicStone { get; private set; }
    internal static Block LightAngelicStone { get; private set; }
    internal static Block HellfireStone { get; private set; }
    internal static Block LightHellfireStone { get; private set; }

    internal static void Register()
    {
        RegisterGlass();
        RegisterHolystone();
        RegisterIcestone();
        RegisterAerogel();
        RegisterDungeonStone();
        RegisterPillars();
        RegisterLockedStone();
    }

    private static void RegisterGlass()
    {
        QuicksoilGlass = BuildingBlocks.Add("quicksoil_glass", new QuicksoilGlassBlock(), Glazed(),
            AetherShelves.BuildingBlocks);
        QuicksoilPane = BuildingBlocks.Add("quicksoil_glass_pane", new QuicksoilPaneBlock(), Glazed(),
            AetherShelves.BuildingBlocks);
    }

    private static void RegisterHolystone()
    {
        ArcBlockSettings soft = Mined(MaterialColor.Cloth, 0).Strength(SoftHardness);
        ArcBlockSettings slab = Mined(MaterialColor.Cloth, 0).Strength(SoftHardness, StoneResistance);
        Holystone = BuildingBlocks.Add("holystone", new DoubleDropBlock(Material.Stone, MaterialColor.Cloth), soft,
            AetherShelves.BuildingBlocks);
        StoneFamily.Register("holystone", Holystone, MaterialColor.Cloth, soft, slab);
        ArcBlockSettings switches = Mined(MaterialColor.Cloth, 0).Strength(SoftHardness).NonOpaque();
        BuildingBlocks.Add("holystone_pressure_plate",
            new PressurePlateBlock("holystone", Material.Stone, PressurePlateBlockSensitivity.Mobs), switches,
            AetherShelves.BuildingBlocks);
        BuildingBlocks.Add("holystone_button", new StoneButtonBlock(), switches, AetherShelves.BuildingBlocks);
        MossyHolystone = BuildingBlocks.Add("mossy_holystone",
            new DoubleDropBlock(Material.Stone, MaterialColor.Cloth), soft, AetherShelves.BuildingBlocks);
        StoneFamily.Register("mossy_holystone", MossyHolystone, MaterialColor.Cloth, soft, slab);
        ArcBlockSettings bricks = Mined(MaterialColor.Cloth, 0).Strength(BrickHardness, StoneResistance);
        HolystoneBricks = BuildingBlocks.AddCube("holystone_bricks", bricks, AetherShelves.BuildingBlocks);
        StoneFamily.Register("holystone_brick", HolystoneBricks, MaterialColor.Cloth, bricks, bricks);
    }

    private static void RegisterIcestone()
    {
        ArcBlockSettings ice = Mined(MaterialColor.Ice, StoneLevel).Strength(SoftHardness).Sounds(SoundType.Glass)
            .TicksRandomly();
        Icestone = BuildingBlocks.Add("icestone", new IcestoneBlock(ice.GetMaterial()), ice,
            AetherShelves.BuildingBlocks);
        StoneFamily.Register("icestone", Icestone, MaterialColor.Ice, ice, Mined(MaterialColor.Ice, StoneLevel)
            .Strength(SoftHardness, StoneResistance).Sounds(SoundType.Glass).TicksRandomly());
    }

    private static void RegisterAerogel()
    {
        ArcBlockSettings foam = Mined(MaterialColor.Diamond, DiamondLevel)
            .Strength(AerogelHardness, AerogelResistance).Sounds(SoundType.Metal).NonOpaque();
        Aerogel = BuildingBlocks.Add("aerogel",
            new ClearBlock("aerogel", Material.Stone, MaterialColor.Diamond), foam, AetherShelves.BuildingBlocks);
        Aerogel.SetLightBlock(AerogelShade);
        AerogelFamily = StoneFamily.Register("aerogel", Aerogel, MaterialColor.Diamond, foam, foam);
    }

    private static void RegisterDungeonStone()
    {
        CarvedStone = AddDungeonStone("carved_stone", MaterialColor.Stone, false);
        SentryStone = AddDungeonStone("sentry_stone", MaterialColor.Stone, true);
        AddDungeonFamily("carved", CarvedStone, MaterialColor.Stone);
        AngelicStone = AddDungeonStone("angelic_stone", MaterialColor.Sand, false);
        LightAngelicStone = AddDungeonStone("light_angelic_stone", MaterialColor.Sand, true);
        AddDungeonFamily("angelic", AngelicStone, MaterialColor.Sand);
        HellfireStone = AddDungeonStone("hellfire_stone", MaterialColor.Nether, false);
        LightHellfireStone = AddDungeonStone("light_hellfire_stone", MaterialColor.Nether, true);
        AddDungeonFamily("hellfire", HellfireStone, MaterialColor.Nether);
    }

    private static void RegisterPillars()
    {
        ArcBlockSettings pillar = Mined(MaterialColor.Quartz, StoneLevel).Strength(SoftHardness)
            .Sounds(SoundType.Metal);
        BuildingBlocks.Add("pillar", new RotatedPillarBlockImpl(Material.Stone, MaterialColor.Quartz), pillar,
            AetherShelves.DungeonBlocks);
        BuildingBlocks.Add("pillar_top", new FacingPillarBlock(), pillar, AetherShelves.DungeonBlocks);
    }

    private static void RegisterLockedStone()
    {
        AddLocked("locked_carved_stone", MaterialColor.Stone, false);
        AddLocked("locked_sentry_stone", MaterialColor.Stone, true);
        AddLocked("locked_angelic_stone", MaterialColor.Sand, false);
        AddLocked("locked_light_angelic_stone", MaterialColor.Sand, true);
        AddLocked("locked_hellfire_stone", MaterialColor.Nether, false);
        AddLocked("locked_light_hellfire_stone", MaterialColor.Nether, true);
    }

    private static Block AddDungeonStone(string name, MaterialColor color, bool glows) =>
        BuildingBlocks.AddCube(name, Lit(Mined(color, StoneLevel).Strength(SoftHardness, StoneResistance), glows),
            AetherShelves.DungeonBlocks);

    private static void AddDungeonFamily(string name, Block full, MaterialColor color)
    {
        ArcBlockSettings stone = Mined(color, StoneLevel).Strength(SoftHardness, StoneResistance);
        StoneFamily.Register(name, full, color, stone, stone);
    }

    private static void AddLocked(string name, MaterialColor color, bool glows) =>
        BuildingBlocks.AddCube(name,
            Lit(ArcBlockSettings.Of(Material.Stone, color).Strength(LockedHardness, LockedResistance), glows),
            AetherShelves.DungeonBlocks);

    private static ArcBlockSettings Lit(ArcBlockSettings settings, bool glows) =>
        glows ? settings.Luminance(Glow) : settings;

    private static ArcBlockSettings Glazed() =>
        ArcBlockSettings.Of(Material.Glass, MaterialColor.ColorYellow).Strength(GlassHardness)
            .Sounds(SoundType.Glass).Luminance(Glow).Slipperiness(SlickGround.Friction).NonOpaque();

    private static ArcBlockSettings Mined(MaterialColor color, int level) =>
        ArcBlockSettings.Of(Material.Stone, color).BreakByTool(ArcToolTags.Pickaxes, level).BreakByHand(false);
}
