using System;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Menus;
using ConsolesForever.Menus.Containers;
using ConsolesForever.Menus.Slots;

namespace ArcAether.Machines;

public abstract class MachineMenu : AbstractContainerMenu
{
    private const int PackSlots = 27;
    private const int HotbarSlots = 9;

    private readonly int[] _sent = new int[Burning.DataCount];
    private int _packStart;

    private protected MachineMenu(IContainer container) => Container = container;

    internal IContainer Container { get; }

    internal float FuelShare => GetShare(Burning.FuelLeftData, Burning.FuelTotalData);
    internal float WorkShare => GetShare(Burning.ProgressData, Burning.WorkTicksData);

    private int HotbarStart => _packStart + PackSlots;

    private int End => HotbarStart + HotbarSlots;

    public override bool StillValid(Player player) => Container.StillValid(player);

    public override void AddSlotListener(IMenuListener listener)
    {
        base.AddSlotListener(listener);
        listener.SetAllContainerData(this, Container);
    }

    public override void BroadcastChanges()
    {
        base.BroadcastChanges();
        for (int id = 0; id < _sent.Length; ++id)
        {
            int value = Container.GetContainerData(id);
            if (_sent[id] == value)
                continue;
            _sent[id] = value;
            foreach (IMenuListener listener in Listeners)
                listener.SetContainerData(this, id, value);
        }
    }

    public override void SetData(int id, int value) => Container.SetContainerData(id, value);

    public override ItemInstance QuickMoveStack(Player player, int index)
    {
        Slot slot = Slots[index];
        if (slot == null || !slot.HasItem())
            return ItemInstance.Empty;
        ItemInstance stack = slot.GetItem();
        ItemInstance before = stack.Copy();
        if (!Move(stack, index))
            return ItemInstance.Empty;
        if (index < _packStart)
            slot.OnQuickCraft(stack, before);
        if (stack.IsEmpty())
            slot.Set(ItemInstance.Empty);
        else
            slot.SetChanged();
        if (stack.GetCount() == before.GetCount())
            return ItemInstance.Empty;
        slot.OnTake(player, stack);
        return before;
    }

    private protected abstract bool TakesInput(ItemInstance stack);

    private protected void AddInventory(Inventory inventory)
    {
        _packStart = Slots.Count;
        for (int slot = 0; slot < PackSlots; ++slot)
            AddSlot(new Slot(inventory, slot + HotbarSlots, 0, 0));
        for (int slot = 0; slot < HotbarSlots; ++slot)
            AddSlot(new Slot(inventory, slot, 0, 0));
    }

    private bool Move(ItemInstance stack, int index)
    {
        if (index < _packStart)
            return MoveItemStackTo(stack, _packStart, End, index == RefiningBlockEntity.ResultSlot, true, true);
        if (TakesInput(stack))
            return MoveTo(stack, BurningBlockEntity.InputSlot);
        if (Slots[BurningBlockEntity.FuelSlot].MayPlace(stack))
            return MoveTo(stack, BurningBlockEntity.FuelSlot);
        return index < HotbarStart
            ? MoveItemStackTo(stack, HotbarStart, End, false, true, true)
            : MoveItemStackTo(stack, _packStart, HotbarStart, false, true, true);
    }

    private float GetShare(int part, int whole)
    {
        int most = Container.GetContainerData(whole);
        return most <= 0 ? 0.0f : Math.Clamp((float)Container.GetContainerData(part) / most, 0.0f, 1.0f);
    }

    private bool MoveTo(ItemInstance stack, int slot) => MoveItemStackTo(stack, slot, slot + 1, false, true, true);
}
