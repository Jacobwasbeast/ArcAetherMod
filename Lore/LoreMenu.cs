using Arc.Api.ScreenHandler;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Menus;
using ConsolesForever.Menus.Containers;
using ConsolesForever.Menus.Slots;

namespace ArcAether.Lore;

internal sealed class LoreMenu : AbstractContainerMenu, ITypedScreenHandler
{
    internal const int SubjectSlot = 0;
    internal const int InventoryStart = 1;
    internal const int HotbarStart = InventoryStart + PackSlots;

    private const int PackSlots = 27;
    private const int HotbarSlots = 9;
    private const int End = HotbarStart + HotbarSlots;

    private readonly IContainer _pages;

    internal LoreMenu(Inventory inventory, IContainer pages)
    {
        _pages = pages;
        AddSlot(new Slot(pages, SubjectSlot, 0, 0));
        for (int slot = 0; slot < PackSlots; ++slot)
            AddSlot(new Slot(inventory, slot + HotbarSlots, 0, 0));
        for (int slot = 0; slot < HotbarSlots; ++slot)
            AddSlot(new Slot(inventory, slot, 0, 0));
    }

    internal ItemInstance Subject => _pages.GetItem(SubjectSlot);

    public ScreenHandlerTypeBase GetHandlerType() => BookOfLore.MenuType;

    public override bool StillValid(Player player) => true;

    public override ItemInstance QuickMoveStack(Player player, int index)
    {
        Slot slot = Slots[index];
        if (slot == null || !slot.HasItem())
            return ItemInstance.Empty;
        ItemInstance stack = slot.GetItem();
        ItemInstance before = stack.Copy();
        bool hasMoved = index == SubjectSlot
            ? MoveItemStackTo(stack, InventoryStart, End, true, true, true)
            : MoveItemStackTo(stack, SubjectSlot, InventoryStart, false, true, true);
        if (!hasMoved)
            return ItemInstance.Empty;
        if (stack.IsEmpty())
            slot.Set(ItemInstance.Empty);
        else
            slot.SetChanged();
        slot.OnTake(player, stack);
        return before;
    }

    public override void Removed(Player player)
    {
        base.Removed(player);
        if (!player.Level.IsClientSide)
            ClearContainer(player, player.Level, _pages);
    }
}
