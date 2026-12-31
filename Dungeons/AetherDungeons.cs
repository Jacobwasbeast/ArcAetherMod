using Arc.Api.BlockEntities;
using Arc.Api.ObjectBuilder;
using Arc.Api.Tool;
using ArcAether.Building;
using ArcAether.Mobs;
using ArcAether.Mobs.Monsters.Dungeons;
using ArcAether.Mobs.Monsters.Valkyries;
using ConsolesForever.Blocks;
using ConsolesForever.Sounds;

namespace ArcAether.Dungeons;

internal static class AetherDungeons
{
    private const int StoneLevel = 1;
    private const float MimicHardness = 2.5f;
    private const float ChestHardness = 3.0f;
    private const float LockedResistance = 3600000.0f;

    internal static Block TrappedCarvedStone { get; private set; }

    internal static Block TrappedSentryStone { get; private set; }

    internal static Block TrappedAngelicStone { get; private set; }

    internal static Block TrappedLightAngelicStone { get; private set; }

    internal static TreasureChestBlock TreasureChest { get; private set; }
    internal static BlockEntityType<TreasureChestBlockEntity> TreasureChestType { get; private set; }
    internal static ChestMimicBlock ChestMimic { get; private set; }
    internal static BlockEntityType<ChestMimicBlockEntity> ChestMimicType { get; private set; }
    internal static SoundEvent MimicOpen { get; private set; }
    internal static SoundEvent TrapTrigger { get; private set; }

    internal static void Register()
    {
        MimicOpen = AetherRegistry.AddSound("block.chest_mimic.open");
        TrapTrigger = AetherRegistry.AddSound("block.dungeon_trap.trigger");
        TreasureLockFunction.Register();
        TrappedCarvedStone = AddTrap("trapped_carved_stone", AetherMasonry.CarvedStone, DungeonMonsters.Sentry);
        TrappedSentryStone = AddTrap("trapped_sentry_stone", AetherMasonry.SentryStone, DungeonMonsters.Sentry);
        TrappedAngelicStone =
            AddTrap("trapped_angelic_stone", DungeonStones.Angelic.Locked, ValkyrieKinds.Valkyrie);
        TrappedLightAngelicStone =
            AddTrap("trapped_light_angelic_stone", DungeonStones.LightAngelic.Locked, ValkyrieKinds.Valkyrie);
        AddTrap("trapped_hellfire_stone", DungeonStones.Hellfire.Locked, DungeonMonsters.FireMinion);
        AddTrap("trapped_light_hellfire_stone", DungeonStones.LightHellfire.Locked, DungeonMonsters.FireMinion);
        ChestMimic = BuildingBlocks.Add("chest_mimic", new ChestMimicBlock(),
            ArcBlockSettings.Of(Material.Wood).Strength(MimicHardness).Sounds(SoundType.Wood),
            AetherShelves.DungeonBlocks);
        TreasureChest = BuildingBlocks.Add("treasure_chest", new TreasureChestBlock(),
            ArcBlockSettings.Of(Material.Stone, MaterialColor.Stone).Strength(ChestHardness, LockedResistance)
                .BreakByTool(ArcToolTags.Pickaxes, StoneLevel).BreakByHand(false),
            AetherShelves.DungeonBlocks);
        TreasureChestType = AetherRegistry.AddType("treasure_chest", () => new TreasureChestBlockEntity(),
            TreasureChest);
        ChestMimicType = AetherRegistry.AddType("chest_mimic", () => new ChestMimicBlockEntity(), ChestMimic);
    }

    private static Block AddTrap(string name, Block facade, MobKind mob) =>
        BuildingBlocks.Add(name, new TrappedBlock(facade, mob), ArcBlockSettings.CopyOf(facade),
            AetherShelves.DungeonBlocks);
}
