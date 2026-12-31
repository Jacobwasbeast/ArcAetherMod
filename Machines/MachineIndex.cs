using System.Collections.Generic;
using Arc.Api.Util;
using ConsolesForever.Items;

namespace ArcAether.Machines;

internal sealed class MachineIndex<T> where T : MachineRecipe
{
    private readonly Dictionary<Item, T> _recipes = new();

    internal MachineIndex(IReadOnlyDictionary<Identifier, T> source)
    {
        Source = source;
        foreach (KeyValuePair<Identifier, T> entry in source)
            foreach (Item input in entry.Value.Inputs)
                _recipes.TryAdd(input, entry.Value);
    }

    internal IReadOnlyDictionary<Identifier, T> Source { get; }

    internal T Find(Item input) => _recipes.GetValueOrDefault(input);
}
