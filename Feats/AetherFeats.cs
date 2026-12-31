using Arc.Api.Event.Lifecycle;
using Arc.Api.Event.Player;
using ArcAether.Mobs.Monsters.Bosses;
using ArcAether.Sounds;

namespace ArcAether.Feats;

internal static class AetherFeats
{
    internal static FeatMark Entered { get; private set; }

    internal static FeatMark Bounced { get; private set; }

    internal static FeatMark PhygRidden { get; private set; }

    internal static FeatMark MoaHatched { get; private set; }

    internal static FeatMark BlackMoaRidden { get; private set; }

    internal static FeatMark PlantsWarded { get; private set; }

    internal static FeatMark SwetsWarded { get; private set; }

    internal static FeatMark LoreRead { get; private set; }

    internal static FeatMark BookInBook { get; private set; }

    internal static FeatMark FieldTilled { get; private set; }

    internal static FeatMark Slept { get; private set; }

    internal static void Register()
    {
        var page = new FeatPage("aether", "aether_portal_frame");
        AddDiscoveries(page);
        AddMounts(page);
        AddDungeons(page);
        FeatLog.Register();
        FeatKills.Register();
        PlayerBlockPlaceEvents.After.Register((level, player, pos, _) => GardenFeats.Note(level, player, pos.Below()));
        ServerTickEvents.EndWorldTick.Register(FeatWatch.Tick);
    }

    private static void AddDiscoveries(FeatPage page)
    {
        Entered = page.Add("enter_aether", "minecraft:glowstone", null);
        LoreRead = page.Add("read_lore", "book_of_lore");
        BookInBook = page.Add("loreception", "book_of_lore", true);
        page.AddFound("zanite", "zanite_gemstone", "zanite_gemstone");
        page.AddFound("craft_altar", "altar", "altar");
        page.AddFound("icestone", "icestone", "icestone");
        page.AddFound("ice_accessory", "ice_pendant", "ice_pendant", "ice_ring");
        page.AddFound("enchanted_gravitite", "enchanted_gravitite", "enchanted_gravitite");
        page.AddSet("gravitite_armor", "gravitite_chestplate", false, "gravitite_helmet", "gravitite_chestplate",
            "gravitite_leggings", "gravitite_boots", "gravitite_gloves");
    }

    private static void AddMounts(FeatPage page)
    {
        Bounced = page.Add("blue_aercloud", "blue_aercloud");
        PhygRidden = page.Add("mount_phyg", "minecraft:saddle");
        page.AddFound("obtain_egg", "blue_moa_egg", "blue_moa_egg", "white_moa_egg", "black_moa_egg");
        MoaHatched = page.Add("incubate_moa", "incubator");
        BlackMoaRidden = page.Add("black_moa", "minecraft:feather");
        page.AddFound("obtain_petal", "aechor_petal", "aechor_petal");
        PlantsWarded = page.Add("prevent_aechor_petal_spawning", "purple_flower");
        SwetsWarded = page.Add("prevent_swet_spawning", "minecraft:black_banner");
    }

    private static void AddDungeons(FeatPage page)
    {
        FeatKills.Add(DungeonBosses.Slider, page.Add("bronze_dungeon", "bronze_dungeon_key", AetherSounds.BronzeChime));
        page.AddFound("hammer_loot", "hammer_of_kingbdogz", "hammer_of_kingbdogz");
        FeatKills.ZephyrHammered = page.Add("zephyr_hammer", "minecraft:snowball", true);
        page.AddFound("lance_loot", "valkyrie_lance", "valkyrie_lance");
        FeatKills.Add(DungeonBosses.ValkyrieQueen,
            page.Add("silver_dungeon", "silver_dungeon_key", AetherSounds.SilverChime));
        page.AddFound("valkyrie_loot", "valkyrie_helmet", "valkyrie_pickaxe", "valkyrie_hoe", "valkyrie_axe",
            "valkyrie_shovel", "valkyrie_helmet", "valkyrie_chestplate", "valkyrie_leggings", "valkyrie_boots",
            "valkyrie_gloves");
        FieldTilled = page.Add("valkyrie_hoe", "aether_farmland", true);
        page.AddFound("regen_stone", "regeneration_stone", "regeneration_stone");
        FeatKills.Add(DungeonBosses.SunSpirit, page.Add("gold_dungeon", "gold_dungeon_key", AetherSounds.GoldChime));
        page.AddFound("phoenix_armor", "phoenix_helmet", "phoenix_helmet", "phoenix_chestplate", "phoenix_leggings",
            "phoenix_boots", "phoenix_gloves");
        page.AddSet("obsidian_armor", "obsidian_chestplate", true, "obsidian_helmet", "obsidian_chestplate",
            "obsidian_leggings", "obsidian_boots", "obsidian_gloves");
        Slept = page.Add("aether_sleep", "skyroot_bed", true);
    }
}
