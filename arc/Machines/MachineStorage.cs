using ConsolesForever.Menus.Containers;
using ConsolesForever.Util.Text;

namespace ArcAether.Machines;

internal sealed class MachineStorage : SimpleContainer
{
    private readonly int[] _data = new int[Burning.DataCount];

    internal MachineStorage(string machine, int size) : base("", L10N.GetJavaString("menu.aether." + machine), false,
        size)
    {
    }

    public override int GetContainerData(int id) => _data[id];

    public override void SetContainerData(int id, int value) => _data[id] = value;

    public override int GetContainerDataCount() => Burning.DataCount;
}
