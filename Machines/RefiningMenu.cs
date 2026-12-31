using Arc.Api.ScreenHandler;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Menus.Containers;
using ConsolesForever.Menus.Slots;

namespace ArcAether.Machines;

internal sealed class RefiningMenu : MachineMenu, ITypedScreenHandler
{
    internal RefiningMenu(RefiningKind kind, Inventory inventory, IContainer container) : base(container)
    {
        Kind = kind;
        AddSlot(new Slot(container, BurningBlockEntity.InputSlot, 0, 0));
        AddSlot(new MachineFuelSlot(container, kind.Name));
        AddSlot(new RefiningResultSlot(kind.Book, inventory.Player, container));
        AddInventory(inventory);
    }

    internal RefiningKind Kind { get; }

    public ScreenHandlerTypeBase GetHandlerType() => Kind.MenuType;

    private protected override bool TakesInput(ItemInstance stack) => Kind.Book.Find(stack) != null;
}
