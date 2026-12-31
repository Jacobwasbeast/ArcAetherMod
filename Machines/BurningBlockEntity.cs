using Arc.Api.Util;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Menus;
using ConsolesForever.Menus.Containers;
using ConsolesForever.Nbt;
using ConsolesForever.Network.Packets.Clientbound.Containers;
using ConsolesForever.Util;
using ConsolesForever.Util.Text;

namespace ArcAether.Machines;

public abstract class BurningBlockEntity : LockableContainerBlockEntity, IWorldlyContainer, ITickable
{
    internal const int InputSlot = 0;
    internal const int FuelSlot = 1;

    private const int StackLimit = 64;

    private readonly CensoredString _name = new();
    private readonly Burning _burning = new();
    private NonNullList<ItemInstance> _items;

    private protected BurningBlockEntity(int slots) =>
        _items = NonNullList<ItemInstance>.WithSize((uint)slots, ItemInstance.Empty);

    private protected abstract string MachineName { get; }

    public override uint GetContainerSize() => (uint)_items.Size();

    public override int GetMaxStackSize() => StackLimit;

    public override bool IsEmpty()
    {
        for (int slot = 0; slot < _items.Size(); ++slot)
            if (!_items[slot].IsEmpty())
                return false;
        return true;
    }

    public override ItemInstance GetItem(uint slot) => _items[(int)slot];

    public override ItemInstance RemoveItem(uint slot, int count) =>
        ContainerHelper.RemoveItem(_items, slot, (uint)count);

    public override ItemInstance RemoveItemNoUpdate(int slot) => ContainerHelper.TakeItem(_items, (uint)slot);

    public override void SetItem(uint slot, ItemInstance itemInstance)
    {
        bool isSame = !itemInstance.IsEmpty() && itemInstance.SameItemNotShared(_items[(int)slot]);
        _items[(int)slot] = itemInstance;
        if (itemInstance.GetCount() > StackLimit)
            itemInstance.SetCount(StackLimit);
        if (slot != InputSlot || isSame)
            return;
        _burning.Restart(GetWorkTicks());
        SetChanged();
    }

    public override void ClearContent() => _items.Clear();

    public override bool StillValid(Player player) =>
        Level.GetBlockEntity(Pos) == this && player.ReachesMenu(Pos);

    public override void StartOpen(Player player)
    {
    }

    public override void StopOpen(Player player)
    {
    }

    public override bool CanPlaceItem(int slot, ItemInstance itemInstance) =>
        slot == InputSlot || (slot == FuelSlot && FuelTable.GetTicks(MachineName, itemInstance) > 0);

    public abstract int[] GetSlotsForFace(Direction face);

    public bool CanPlaceItemThroughFace(int slot, ItemInstance item, Direction face) => CanPlaceItem(slot, item);

    public abstract bool CanTakeItemThroughFace(int slot, ItemInstance item, Direction face);

    public override int GetContainerData(int id) => _burning[id];

    public override void SetContainerData(int id, int value) => _burning[id] = value;

    public override int GetContainerDataCount() => Burning.DataCount;

    public override string GetName() =>
        HasCustomName() ? _name.Get() : L10N.GetJavaString("menu.aether." + MachineName);

    public override string GetCustomName() => HasCustomName() ? _name.Get() : "";

    public override bool HasCustomName() =>
        _name.CheckParentalFilter() != 0 && _name.Raw().Length > 0;

    public override NameData GetNetworkNameData() =>
        new(GetName(), _name.Uuid, _name.UuidLocal, _name.ChatCensored);

    public override int GetTypeId(bool large) => ClientboundContainerOpenPacket.Container;

    public override void Load(CompoundTag tag)
    {
        base.Load(tag);
        _items = NonNullList<ItemInstance>.WithSize((uint)_items.Size(), ItemInstance.Empty);
        ContainerHelper.LoadAllItems(tag, _items);
        _burning.Load(tag);
        _name.LoadFromTag(tag);
    }

    public override CompoundTag Save(CompoundTag tag)
    {
        base.Save(tag);
        ContainerHelper.SaveAllItems(tag, _items);
        _burning.Save(tag);
        _name.SaveToTag(tag);
        return tag;
    }

    public override void Tick()
    {
        if (Level == null || Level.IsClientSide)
            return;
        bool wasLit = _burning.IsLit;
        _burning.Fade();
        bool canWork = CanWork();
        bool hasChanged = canWork && !_burning.IsLit && BurnFuel();
        if (_burning.IsLit && canWork)
            hasChanged |= Work();
        else if (_burning.IsLit)
            _burning.Stop();
        else
            _burning.Cool();
        if (wasLit != _burning.IsLit)
        {
            BurningBlock.SetLit(Level, Pos, _burning.IsLit);
            hasChanged = true;
        }

        if (hasChanged)
            SetChanged();
    }

    internal abstract AbstractContainerMenu CreateMenu(Inventory inventory);

    internal void TakeName(ItemInstance placed) => _name.Set(placed.GetHoverNameUnfiltered(), placed.GetOwnerUUID(),
        placed.WasCreatedByRestrictedPlayer(), placed.WasCreatedOnHost());

    public override AbstractContainerMenu CreateMenu(Inventory inventory, Player player) => CreateMenu(inventory);

    private protected abstract bool CanWork();

    private protected abstract int GetWorkTicks();

    private protected abstract void Finish();

    private protected void CopyTo(BurningBlockEntity copy)
    {
        Clone(copy);
        for (int slot = 0; slot < _items.Size(); ++slot)
            copy._items[slot] = _items[slot].Copy();
        _burning.CopyTo(copy._burning);
        copy._name.Set(_name.Raw(), _name.Uuid, _name.ChatCensored, _name.UuidLocal);
    }

    private protected ItemInstance this[int slot]
    {
        get => _items[slot];
        set => _items[slot] = value;
    }

    private bool BurnFuel()
    {
        ItemInstance fuel = _items[FuelSlot];
        int ticks = FuelTable.GetTicks(MachineName, fuel);
        if (ticks == 0)
            return false;
        _burning.Light(ticks);
        fuel.Shrink(1);
        return true;
    }

    private bool Work()
    {
        if (!_burning.Advance())
            return false;
        Finish();
        _burning.Restart(GetWorkTicks());
        return true;
    }
}
