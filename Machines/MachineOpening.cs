using Arc.Api.ScreenHandler;
using ConsolesForever.Entities.Players;
using ConsolesForever.Menus;

namespace ArcAether.Machines;

internal sealed class MachineOpening : INamedScreenHandlerFactory
{
    private readonly BurningBlockEntity _machine;

    internal MachineOpening(BurningBlockEntity machine) => _machine = machine;

    public AbstractContainerMenu CreateMenu(int syncId, Inventory inventory, Player player) =>
        _machine.CreateMenu(inventory);

    public string GetDisplayName() => _machine.GetName();
}
