using Arc.Api.ObjectBuilder;
using ArcAether.Building;
using ArcAether.Mobs;
using ArcAether.Mobs.Monsters.Bosses;
using ArcAether.Woods;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;

namespace ArcAether.Dungeons;

internal static class DungeonStones
{
    private const int Glow = 11;
    private const float Hardness = -1.0f;
    private const float Resistance = 3600000.0f;

    private static DungeonStone[] s_all;

    internal static DungeonStone Carved { get; private set; }

    internal static DungeonStone Sentry { get; private set; }

    internal static DungeonStone Angelic { get; private set; }

    internal static DungeonStone LightAngelic { get; private set; }

    internal static DungeonStone Hellfire { get; private set; }

    internal static DungeonStone LightHellfire { get; private set; }

    internal static void Register()
    {
        Carved = Add("carved_stone", AetherMasonry.CarvedStone, MaterialColor.Stone, false, DungeonBosses.Slider,
            SkyrootWood.Trapdoor);
        Sentry = Add("sentry_stone", AetherMasonry.SentryStone, MaterialColor.Stone, true, DungeonBosses.Slider,
            SkyrootWood.Trapdoor);
        Angelic = Add("angelic_stone", AetherMasonry.AngelicStone, MaterialColor.Sand, false,
            DungeonBosses.ValkyrieQueen, SkyrootWood.Trapdoor);
        LightAngelic = Add("light_angelic_stone", AetherMasonry.LightAngelicStone, MaterialColor.Sand, true,
            DungeonBosses.ValkyrieQueen, SkyrootWood.Trapdoor);
        Hellfire = Add("hellfire_stone", AetherMasonry.HellfireStone, MaterialColor.Nether, false,
            DungeonBosses.SunSpirit, Blocks.Air);
        LightHellfire = Add("light_hellfire_stone", AetherMasonry.LightHellfireStone, MaterialColor.Nether, true,
            DungeonBosses.SunSpirit, Blocks.Air);
        s_all = new[]
        {
            Carved,
            Sentry,
            Angelic,
            LightAngelic,
            Hellfire,
            LightHellfire,
        };
    }

    internal static BlockState Unlock(BlockState state)
    {
        foreach (DungeonStone stone in s_all)
            if (stone.Unlock(state) is { } unlocked)
                return unlocked;
        return null;
    }

    private static DungeonStone Add(string name, Block open, MaterialColor color, bool glows, MobKind boss,
        Block treasureDoor)
    {
        var doorway = new DoorwayBlock(open, boss);
        BuildingBlocks.Add("boss_doorway_" + name, doorway, Settings(color, glows).NonOpaque(),
            AetherShelves.DungeonBlocks);
        doorway.SetLightBlock(0);
        return new DungeonStone(open,
            BuildingBlocks.AddCube("locked_" + name, Settings(color, glows), AetherShelves.DungeonBlocks),
            doorway,
            BuildingBlocks.Add("treasure_doorway_" + name, new TreasureDoorwayBlock(open), Settings(color, glows),
                AetherShelves.DungeonBlocks), treasureDoor);
    }

    private static ArcBlockSettings Settings(MaterialColor color, bool glows)
    {
        ArcBlockSettings settings =
            ArcBlockSettings.Of(Material.Stone, color).Strength(Hardness, Resistance);
        return glows ? settings.Luminance(Glow) : settings;
    }
}
