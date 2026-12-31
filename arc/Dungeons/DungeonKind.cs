using ArcAether.Materials;
using ConsolesForever.Items;
using ConsolesForever.Util.Text;

namespace ArcAether.Dungeons;

internal sealed class DungeonKind
{
    private readonly string _name;

    private DungeonKind(string name)
    {
        _name = name;
        Id = AetherRegistry.Id(name).ToString();
    }

    internal static DungeonKind Bronze { get; } = new("bronze");
    internal static DungeonKind Silver { get; } = new("silver");
    internal static DungeonKind Gold { get; } = new("gold");

    private static DungeonKind[] All { get; } = { Bronze, Silver, Gold };

    internal string Id { get; }
    internal Item Key { get; private set; }
    internal string ChestTitle => L10N.GetJavaString("menu.aether." + _name + "_treasure_chest");
    internal string LockedNote => L10N.GetJavaString("aether." + _name + "_treasure_chest_locked");

    internal static void RegisterKeys()
    {
        foreach (DungeonKind kind in All)
            kind.Key = AetherTreasures.AddKey(kind._name + "_dungeon_key");
    }

    internal static DungeonKind Find(string id)
    {
        foreach (DungeonKind kind in All)
        {
            if (kind.Id == id)
                return kind;
        }

        return Bronze;
    }
}
