using Arc.Api.Tags;
using ArcAether.Materials;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Packs;
using ConsolesForever.Util.Text;

namespace ArcAether.Dungeons;

internal sealed class DungeonKind
{
    private readonly string _name;
    private readonly Tag<Item> _loot;

    private DungeonKind(string name, MinecraftColour titleColour)
    {
        _name = name;
        TitleColour = titleColour;
        _loot = TagRegistry.Item(AetherRegistry.Id(name + "_dungeon_loot"));
        Id = AetherRegistry.Id(name).ToString();
        StructureName = Id + "_dungeon";
        Reward = new ResourceLocation(AetherMod.Id, $"chests/dungeon/{name}/{name}_dungeon_reward");
    }

    internal static DungeonKind Bronze { get; } = new("bronze", MinecraftColour.HTMLColor6);
    internal static DungeonKind Silver { get; } = new("silver", MinecraftColour.HTMLColor7);
    internal static DungeonKind Gold { get; } = new("gold", MinecraftColour.HTMLColorE);

    internal static DungeonKind[] All { get; } = { Bronze, Silver, Gold };

    internal string Id { get; }
    internal string StructureName { get; }
    internal ResourceLocation Reward { get; }
    internal Item Key { get; private set; }
    internal MinecraftColour TitleColour { get; }
    internal string Title => L10N.GetJavaString("aether.dungeon." + _name + "_dungeon");
    internal string ChestTitle => L10N.GetJavaString("menu.aether." + _name + "_treasure_chest");
    internal string LockedNote => L10N.GetJavaString("aether." + _name + "_treasure_chest_locked");

    internal bool Yields(Item item) => _loot.Contains(item);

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
