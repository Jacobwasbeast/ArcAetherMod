using System.Collections.Generic;
using Arc.Api.Registries;
using ConsolesForever.Items;
using ConsolesForever.Packs;
using ConsolesForever.Util.Io;

namespace ArcAether.Machines;

internal sealed class FuelTable
{
    private static DataRegistry<FuelTable> s_tables;

    private readonly Dictionary<Item, int> _ticks = new();

    private FuelTable()
    {
    }

    internal static void Register() =>
        s_tables = DataRegistry<FuelTable>.CreateSynced(AetherRegistry.Id("machine_fuel"), Read);

    internal static int GetTicks(string machine, ItemInstance stack) =>
        !stack.IsEmpty() && s_tables.Get(AetherRegistry.Id(machine)) is { } table &&
        table._ticks.TryGetValue(stack.GetItem(), out int ticks)
            ? ticks
            : 0;

    internal static Item GetFirst(string machine)
    {
        if (s_tables.Get(AetherRegistry.Id(machine)) is { } table)
            foreach (Item item in table._ticks.Keys)
                return item;
        return null;
    }

    private static FuelTable Read(JsonValue json)
    {
        var table = new FuelTable();
        foreach (KeyValuePair<string, JsonValue> fuel in json.Members)
            if (Item.ByRegistryName(fuel.Key) is { } item)
                table._ticks[item] = (int)JavaData.JsonNumber(json, fuel.Key, 0.0);
        return table;
    }
}
