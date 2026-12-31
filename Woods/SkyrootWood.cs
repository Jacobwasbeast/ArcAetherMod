using Arc.Api.Content;
using Arc.Api.ObjectBuilder;
using Arc.Api.Tool;
using ArcAether.Building;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Building;
using ConsolesForever.Blocks.Redstone;
using ConsolesForever.Items;

namespace ArcAether.Woods;

internal static class SkyrootWood
{
    private const string Name = "skyroot";
    private const float LogHardness = 2.0f;
    private const float PlankResistance = 3.0f;
    private const float DoorHardness = 3.0f;
    private const float SwitchHardness = 0.5f;
    private const int FuelTicks = 300;
    private const int Ignition = 5;
    private const int LogBurning = 5;
    private const int PlankBurning = 20;

    internal static SkyrootLogBlock Log { get; private set; }
    internal static SkyrootLogBlock Bark { get; private set; }
    internal static SkyrootLogBlock GoldenOakLog { get; private set; }
    internal static SkyrootLogBlock GoldenOakBark { get; private set; }
    internal static Block Planks { get; private set; }
    internal static DoorBlock Door { get; private set; }
    internal static TrapDoorBlock Trapdoor { get; private set; }

    internal static void Register()
    {
        Log = AddLog("skyroot_log", new NaturalLogBlock(MaterialColor.Wood, MaterialColor.Podzol));
        Bark = AddLog("skyroot_wood", new NaturalLogBlock(MaterialColor.Wood, MaterialColor.Wood));
        SkyrootLogBlock bareLog = AddLog("stripped_skyroot_log",
            new SkyrootLogBlock(MaterialColor.Wood, MaterialColor.Wood));
        SkyrootLogBlock bareWood = AddLog("stripped_skyroot_wood",
            new SkyrootLogBlock(MaterialColor.Wood, MaterialColor.Wood));
        RegisterBoards();
        GoldenOakLog = AddLog("golden_oak_log", new NaturalLogBlock(MaterialColor.Wood, MaterialColor.Podzol));
        GoldenOakBark = AddLog("golden_oak_wood", new NaturalLogBlock(MaterialColor.Wood, MaterialColor.Wood));
        StrippableBlockRegistry.Register(Log, bareLog);
        StrippableBlockRegistry.Register(Bark, bareWood);
        StrippableBlockRegistry.Register(GoldenOakLog, bareLog);
        StrippableBlockRegistry.Register(GoldenOakBark, bareWood);
    }

    private static void RegisterBoards()
    {
        ArcBlockSettings boards = Carpentry().Strength(LogHardness, PlankResistance);
        Planks = AddBoards("skyroot_planks", new Block(Material.Wood), boards);
        BurnLikePlanks(BuildingBlocks.AddStairs("skyroot_stairs", Planks, boards));
        SlabBlock slab = BuildingBlocks.AddSlab("skyroot_slab", MaterialColor.Wood, boards);
        BurnLikePlanks(slab);
        BurnLikePlanks(slab.Double);
        Kindle(AddBoards("skyroot_fence", new FenceBlock(Name, Material.Wood, MaterialColor.Wood), boards));
        Kindle(AddBoards("skyroot_fence_gate", new FenceGateBlock(Name, Material.Wood, MaterialColor.Wood), boards));
        ArcBlockSettings hung = Carpentry().Strength(DoorHardness).NonOpaque();
        var door = new DoorBlock(Material.Wood);
        Door = BuildingBlocks.Add("skyroot_door", door, new DoorItem(door), hung, AetherShelves.BuildingBlocks);
        Trapdoor = Add("skyroot_trapdoor", new TrapDoorBlock(Material.Wood, MaterialColor.Wood), hung);
        ArcBlockSettings switches = Carpentry().Strength(SwitchHardness).NonOpaque();
        Add("skyroot_pressure_plate",
            new PressurePlateBlock(Name, Material.Wood, PressurePlateBlockSensitivity.Everything), switches);
        Add("skyroot_button", new WoodButtonBlock(), switches);
    }

    private static T Add<T>(string name, T block, ArcBlockSettings settings) where T : Block =>
        BuildingBlocks.Add(name, block, settings, AetherShelves.BuildingBlocks);

    private static SkyrootLogBlock AddLog(string name, SkyrootLogBlock log)
    {
        Add(name, log, Carpentry().Strength(LogHardness));
        FlammableBlockRegistry.GetDefaultInstance().Add(log, Ignition, LogBurning);
        return log;
    }

    private static T AddBoards<T>(string name, T block, ArcBlockSettings settings) where T : Block
    {
        Add(name, block, settings);
        BurnLikePlanks(block);
        return block;
    }

    private static void Kindle(Block block) => FuelRegistry.Instance.Add(Item.ByBlock(block), FuelTicks);

    private static void BurnLikePlanks(Block block) =>
        FlammableBlockRegistry.GetDefaultInstance().Add(block, Ignition, PlankBurning);

    private static ArcBlockSettings Carpentry() =>
        ArcBlockSettings.Of(Material.Wood, MaterialColor.Wood).Sounds(SoundType.Wood).BreakByTool(ArcToolTags.Axes);
}
