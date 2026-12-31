using System;
using System.Collections.Generic;
using Arc.Api.Registries;
using Arc.Api.Util;
using ConsolesForever.Items;
using ConsolesForever.Util.Io;

namespace ArcAether.Machines;

internal class MachineBook<T> where T : MachineRecipe
{
    private readonly DataRegistry<T> _registry;
    private volatile MachineIndex<T> _index;

    internal MachineBook(string name, Func<JsonValue, T> read) =>
        _registry = DataRegistry<T>.CreateSynced(AetherRegistry.Id(name), read);

    internal IEnumerable<T> Recipes => _registry.Entries.Values;

    internal T Get(Item input)
    {
        IReadOnlyDictionary<Identifier, T> entries = _registry.Entries;
        MachineIndex<T> index = _index;
        if (index == null || index.Source != entries)
            _index = index = new MachineIndex<T>(entries);
        return index.Find(input);
    }
}
