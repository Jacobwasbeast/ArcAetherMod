using ArcAether.Armour;
using ArcAether.Building;
using ArcAether.Food;
using ArcAether.Ground;
using ArcAether.Materials;
using ArcAether.Mobs.Animals;
using ArcAether.Tools;
using ArcAether.Utility;
using ArcAether.Woods;
using ConsolesForever.Entities;
using ConsolesForever.Items;

namespace ArcAether;

internal static class AetherShelves
{
    private static readonly string[] s_redstone =
    {
        "skyroot_button", "holystone_button", "skyroot_pressure_plate", "holystone_pressure_plate", "altar",
        "freezer", "incubator", "treasure_chest", "skyroot_chest_boat", "skyroot_door", "skyroot_fence_gate",
        "skyroot_trapdoor", "enchanted_gravitite"
    };

    internal static AetherShelf BuildingBlocks { get; } = new("building_blocks");
    internal static AetherShelf DungeonBlocks { get; } = new("dungeon_blocks");
    internal static AetherShelf NaturalBlocks { get; } = new("natural_blocks");
    internal static AetherShelf FunctionalBlocks { get; } = new("functional_blocks");
    internal static AetherShelf RedstoneBlocks { get; } = new("redstone_blocks");
    internal static AetherShelf EquipmentAndUtilities { get; } = new("equipment_and_utilities");
    internal static AetherShelf ArmourAndAccessories { get; } = new("armor_and_accessories");

    internal static AetherShelf FoodAndDrinks { get; } = new("food_and_drinks");
    internal static AetherShelf Ingredients { get; } = new("ingredients");
    internal static AetherShelf SpawnEggs { get; } = new("spawn_eggs");

    internal static void Register()
    {
        BuildingBlocks.Register(() => new ItemInstance(SkyrootWood.Planks));
        DungeonBlocks.Register(() => new ItemInstance(AetherMasonry.SentryStone));
        NaturalBlocks.Register(() => new ItemInstance(AetherGround.Grass));
        FunctionalBlocks.Register(() => new ItemInstance(AetherTorches.Ambrosium));
        RedstoneBlocks.Register(() => new ItemInstance(AetherRegistry.FindItem("skyroot_fence_gate")));
        EquipmentAndUtilities.Register(() => new ItemInstance(AetherTools.GravititePickaxe));
        ArmourAndAccessories.Register(() =>
            new ItemInstance(AetherArmour.Get(ArmourMetal.Valkyrie, EquipmentSlot.Chest)));
        FoodAndDrinks.Register(() => new ItemInstance(AetherFoods.BlueBerry));
        Ingredients.Register(() => new ItemInstance(AetherMaterials.AmbrosiumShard));
        SpawnEggs.Register(() => new ItemInstance(AetherAnimals.Aerbunny.Egg));
    }

    internal static void GatherRedstone()
    {
        foreach (string name in s_redstone)
            RedstoneBlocks.Add(AetherRegistry.FindItem(name));
    }
}
