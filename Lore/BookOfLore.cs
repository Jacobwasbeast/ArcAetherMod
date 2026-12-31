using Arc.Api.ScreenHandler;
using ConsolesForever.Menus.Containers;

namespace ArcAether.Lore;

internal static class BookOfLore
{
    internal const string Name = "book_of_lore";

    internal static LoreBookItem Item { get; private set; }

    internal static ScreenHandlerType<LoreMenu> MenuType { get; private set; }

    internal static void Register()
    {
        Item = AetherRegistry.AddItem(Name, new LoreBookItem(), AetherShelves.EquipmentAndUtilities);
        MenuType = ScreenHandlerRegistry.RegisterSimple(AetherRegistry.Id(Name),
            (_, inventory) => new LoreMenu(inventory, new SimpleContainer(Name, LoreMenu.InventoryStart)));
    }
}
