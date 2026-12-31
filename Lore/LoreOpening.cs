using Arc.Api.ScreenHandler;
using ConsolesForever.Entities.Players;
using ConsolesForever.Menus;
using ConsolesForever.Menus.Containers;
using ConsolesForever.Util.Text;

namespace ArcAether.Lore;

internal sealed class LoreOpening : INamedScreenHandlerFactory
{
    private const string TitleKey = "menu.aether.book_of_lore";

    public AbstractContainerMenu CreateMenu(int syncId, Inventory inventory, Player player) =>
        new LoreMenu(inventory, new SimpleContainer(BookOfLore.Name, LoreMenu.InventoryStart));

    public string GetDisplayName() => L10N.GetString(TitleKey);
}
