using Arc.Api.ScreenHandler;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Menus.Containers;
using ConsolesForever.Menus.Slots;

namespace ArcAether.Machines;

internal sealed class IncubatorMenu : MachineMenu, ITypedScreenHandler
{
    internal const int InventoryStart = IncubatorBlockEntity.Slots;

    internal IncubatorMenu(Inventory inventory, IContainer container) : base(container)
    {
        AddSlot(new Slot(container, BurningBlockEntity.InputSlot, 0, 0));
        AddSlot(new MachineFuelSlot(container, Incubator.Name));
        AddInventory(inventory);
    }

    public ScreenHandlerTypeBase GetHandlerType() => Incubator.MenuType;

    private protected override bool TakesInput(ItemInstance stack) => Incubator.Book.Get(stack.GetItem()) != null;
}
