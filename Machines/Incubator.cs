using Arc.Api.BlockEntities;
using Arc.Api.ObjectBuilder;
using Arc.Api.ScreenHandler;
using Arc.Api.Tool;
using ArcAether.Building;
using ConsolesForever.Blocks;
using ConsolesForever.Sounds;

namespace ArcAether.Machines;

internal static class Incubator
{
    internal const string Name = "incubator";

    private const float Hardness = 2.0f;

    internal static MachineBook<IncubationRecipe> Book { get; } = new("incubation", IncubationRecipe.Read);

    internal static IncubatorBlock Block { get; private set; }
    internal static BlockEntityType<IncubatorBlockEntity> EntityType { get; private set; }
    internal static ScreenHandlerType<IncubatorMenu> MenuType { get; private set; }
    internal static SoundEvent Crackle { get; private set; }

    internal static void Register()
    {
        Crackle = AetherRegistry.AddSound("block.incubator.crackle");
        Block = BuildingBlocks.Add(Name, new IncubatorBlock(),
            ArcBlockSettings.Of(Material.Wood, MaterialColor.Wood).Strength(Hardness).Sounds(SoundType.Stone)
                .BreakByTool(ArcToolTags.Pickaxes), AetherShelves.FunctionalBlocks);
        EntityType = AetherRegistry.AddType(Name, () => new IncubatorBlockEntity(), Block);
        MenuType = ScreenHandlerRegistry.RegisterSimple(AetherRegistry.Id(Name),
            (_, inventory) => new IncubatorMenu(inventory, new MachineStorage(Name, IncubatorBlockEntity.Slots)));
    }
}
