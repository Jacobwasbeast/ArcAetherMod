using Arc.Api.BlockEntities;
using Arc.Api.ObjectBuilder;
using Arc.Api.ScreenHandler;
using Arc.Api.Tool;
using ArcAether.Building;
using ConsolesForever.Blocks;
using ConsolesForever.Sounds;

namespace ArcAether.Machines;

internal sealed class RefiningKind
{
    private readonly float _hardness;

    private RefiningKind(string name, string book, float hardness, bool isCold)
    {
        Name = name;
        Book = new RefiningBook(book);
        _hardness = hardness;
        IsCold = isCold;
    }

    internal static RefiningKind Altar { get; } = new("altar", "enchanting", 2.5f, false);

    internal static RefiningKind Freezer { get; } = new("freezer", "freezing", 2.0f, true);

    internal string Name { get; }

    internal RefiningBook Book { get; }

    internal bool IsCold { get; }

    internal RefiningBlock Block { get; private set; }

    internal BlockEntityType<RefiningBlockEntity> EntityType { get; private set; }

    internal ScreenHandlerType<RefiningMenu> MenuType { get; private set; }

    internal SoundEvent Crackle { get; private set; }

    internal void Register()
    {
        Crackle = AetherRegistry.AddSound("block." + Name + ".crackle");
        Block = BuildingBlocks.Add(Name, new RefiningBlock(this),
            ArcBlockSettings.Of(Material.Wood, MaterialColor.Wood).Strength(_hardness).Sounds(SoundType.Stone)
                .BreakByTool(ArcToolTags.Pickaxes), AetherShelves.FunctionalBlocks);
        EntityType = AetherRegistry.AddType(Name, () => new RefiningBlockEntity(this), Block);
        MenuType = ScreenHandlerRegistry.RegisterSimple(AetherRegistry.Id(Name),
            (_, inventory) => new RefiningMenu(this, inventory,
                new MachineStorage(Name, RefiningBlockEntity.Slots)));
    }
}
