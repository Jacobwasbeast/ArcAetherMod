using System.Collections.Generic;
using Arc.Api.Util;
using ConsolesForever.Items;

namespace ArcAether.Machines;

internal sealed class RefiningIndex
{
    private readonly Dictionary<Item, RefiningRecipe> _recipes = new();

    internal RefiningIndex(IReadOnlyDictionary<Identifier, RefiningRecipe> source)
    {
        Source = source;
        foreach (KeyValuePair<Identifier, RefiningRecipe> entry in source)
            foreach (Item input in entry.Value.Inputs)
                _recipes.TryAdd(input, entry.Value);
    }

    internal IReadOnlyDictionary<Identifier, RefiningRecipe> Source { get; }

    internal RefiningRecipe Find(Item input) => _recipes.GetValueOrDefault(input);
}
