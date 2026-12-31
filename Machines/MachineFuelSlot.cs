using ConsolesForever.Items;
using ConsolesForever.Menus.Containers;
using ConsolesForever.Menus.Slots;

namespace ArcAether.Machines;

internal sealed class MachineFuelSlot : Slot
{
    private readonly string _machine;

    internal MachineFuelSlot(IContainer container, string machine) : base(container, BurningBlockEntity.FuelSlot, 0,
        0) => _machine = machine;

    public override bool MayPlace(ItemInstance item) => FuelTable.GetTicks(_machine, item) > 0;
}
