using System.Collections.Generic;
using Arc.Api.Registries;
using Arc.Api.Util;
using ConsolesForever.Items;

namespace ArcAether.Machines;

internal sealed class RefiningBook
{
    private readonly DataRegistry<RefiningRecipe> _registry;
    private volatile RefiningIndex _index;

    internal RefiningBook(string name) =>
        _registry = DataRegistry<RefiningRecipe>.CreateSynced(AetherRegistry.Id(name), RefiningRecipe.Read);

    internal IEnumerable<RefiningRecipe> Recipes => _registry.Entries.Values;

    internal RefiningRecipe Find(ItemInstance input) =>
        !input.IsEmpty() && GetIndex().Find(input.GetItem()) is { } recipe && recipe.Fits(input) ? recipe : null;

    internal bool Takes(ItemInstance input) => GetIndex().Find(input.GetItem()) != null;

    internal float GetExperience(Item made)
    {
        foreach (RefiningRecipe recipe in Recipes)
            if (recipe.Makes(made))
                return recipe.Experience;
        return 0.0f;
    }

    private RefiningIndex GetIndex()
    {
        IReadOnlyDictionary<Identifier, RefiningRecipe> entries = _registry.Entries;
        RefiningIndex index = _index;
        if (index == null || index.Source != entries)
            _index = index = new RefiningIndex(entries);
        return index;
    }
}
