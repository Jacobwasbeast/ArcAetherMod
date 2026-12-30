using ConsolesForever.Items;

namespace ArcAether.Materials;

internal static class AetherTreasures
{
    private const int MedalStack = 10;

    internal static void Register()
    {
        AddKey("bronze_dungeon_key");
        AddKey("silver_dungeon_key");
        AddKey("gold_dungeon_key");
        Add("victory_medal", MedalStack);
    }

    private static void AddKey(string name) => Add(name, 1).FireResistant();

    private static Item Add(string name, int stackLimit) =>
        AetherRegistry.AddItem(name, new TreasureItem(stackLimit), AetherShelves.EquipmentAndUtilities);
}
