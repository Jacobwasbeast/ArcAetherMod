using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Menus;

namespace ArcAether.Machines;

public sealed class RefiningBlockEntity : BurningBlockEntity
{
    internal const int ResultSlot = 2;
    internal const int Slots = 3;

    private static readonly int[] s_above = { InputSlot };
    private static readonly int[] s_below = { ResultSlot, InputSlot };
    private static readonly int[] s_beside = { FuelSlot };

    private readonly RefiningKind _kind;

    internal RefiningBlockEntity(RefiningKind kind) : base(Slots) => _kind = kind;

    private protected override string MachineName => _kind.Name;

    public override ulong GetType() => _kind.EntityType.GetGameType();

    public override int[] GetSlotsForFace(Direction face) =>
        face == Direction.Down ? s_below : face == Direction.UP ? s_above : s_beside;

    public override bool CanTakeItemThroughFace(int slot, ItemInstance item, Direction face) =>
        face != Direction.Down || slot != InputSlot || !_kind.Book.Takes(item);

    public override BlockEntity Clone()
    {
        var copy = new RefiningBlockEntity(_kind);
        CopyTo(copy);
        return copy;
    }

    internal override AbstractContainerMenu CreateMenu(Inventory inventory) =>
        new RefiningMenu(_kind, inventory, this);

    private protected override bool CanWork()
    {
        ItemInstance input = this[InputSlot];
        if (_kind.Book.Find(input) is not { } recipe)
            return false;
        ItemInstance output = this[ResultSlot];
        if (output.IsEmpty())
            return true;
        ItemInstance made = recipe.Make(input);
        return output.SameItemNotShared(made) && ItemInstance.TagMatches(output, made) &&
            output.GetCount() + made.GetCount() <= output.GetMaxStackSize();
    }

    private protected override int GetWorkTicks() => _kind.Book.Find(this[InputSlot])?.Ticks ?? 0;

    private protected override void Finish()
    {
        ItemInstance input = this[InputSlot];
        ItemInstance made = _kind.Book.Find(input).Make(input);
        if (this[ResultSlot].IsEmpty())
            this[ResultSlot] = made;
        else
            this[ResultSlot].Grow(made.GetCount());
        Item left = input.GetItem().CraftingRemainingItem;
        if (left != null && left != made.GetItem().CraftingRemainingItem)
            this[InputSlot] = new ItemInstance(left);
        else
            input.Shrink(1);
    }
}
