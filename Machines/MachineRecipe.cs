using System.Collections.Generic;
using ConsolesForever.Items;

namespace ArcAether.Machines;

internal abstract class MachineRecipe
{
    protected MachineRecipe(List<Item> inputs, int ticks)
    {
        Inputs = inputs;
        Ticks = ticks;
    }

    internal IReadOnlyList<Item> Inputs { get; }
    internal int Ticks { get; }
}
