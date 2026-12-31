using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Menus;
using ArcAether.Feats;

namespace ArcAether.Machines;

public sealed class IncubatorBlockEntity : BurningBlockEntity
{
    internal const int Slots = 2;

    private static readonly int[] s_eggFace = { InputSlot };
    private static readonly int[] s_fuelFace = { FuelSlot };

    private string _keeper;

    internal IncubatorBlockEntity() : base(Slots)
    {
    }

    private protected override string MachineName => Incubator.Name;

    public override ulong GetType() => Incubator.EntityType.GetGameType();

    public override int[] GetSlotsForFace(Direction face) =>
        face == Direction.North || face == Direction.South ? s_eggFace : s_fuelFace;

    public override bool CanTakeItemThroughFace(int slot, ItemInstance item, Direction face) => false;

    public override BlockEntity Clone()
    {
        var copy = new IncubatorBlockEntity();
        CopyTo(copy);
        return copy;
    }

    internal override AbstractContainerMenu CreateMenu(Inventory inventory)
    {
        _keeper = inventory.Player.GetUUID();
        return new IncubatorMenu(inventory, this);
    }

    private protected override bool CanWork() => FindRecipe() != null;

    private protected override int GetWorkTicks() => FindRecipe()?.Ticks ?? 0;

    private protected override void Finish()
    {
        FindRecipe().Hatch(Level, Pos.Above(), this[InputSlot]);
        this[InputSlot].Shrink(1);
        if (_keeper != null && Level.GetPlayerByUUID(_keeper) is { } keeper)
            AetherFeats.MoaHatched.Give(keeper);
    }

    private IncubationRecipe FindRecipe() =>
        this[InputSlot].IsEmpty() ? null : Incubator.Book.Get(this[InputSlot].GetItem());
}
