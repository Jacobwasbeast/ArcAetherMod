using ArcAether.Dungeons;
using ConsolesForever.Items;

namespace ArcAether.Materials;

internal static class AetherTreasures
{
    private const int MedalStack = 10;

    internal static Item VictoryMedal { get; private set; }

    internal static void Register()
    {
        DungeonKind.RegisterKeys();
        VictoryMedal = Add("victory_medal", MedalStack);
    }

    internal static Item AddKey(string name) => Add(name, 1).FireResistant();

    private static Item Add(string name, int stackLimit) =>
        AetherRegistry.AddItem(name, new TreasureItem(stackLimit), AetherShelves.EquipmentAndUtilities);
}
