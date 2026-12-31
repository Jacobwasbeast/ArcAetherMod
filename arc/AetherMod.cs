using Arc;
using ArcAether.Accessories;
using ArcAether.Armour;
using ArcAether.Boats;
using ArcAether.Buckets;
using ArcAether.Building;
using ArcAether.Clouds;
using ArcAether.Cold;
using ArcAether.Crystals;
using ArcAether.Darts;
using ArcAether.Dungeons;
using ArcAether.Effects;
using ArcAether.Floating;
using ArcAether.Food;
using ArcAether.Furniture;
using ArcAether.Ground;
using ArcAether.LifeShards;
using ArcAether.Lore;
using ArcAether.Machines;
using ArcAether.Materials;
using ArcAether.Mobs.Animals;
using ArcAether.Mobs.Moas;
using ArcAether.Mobs.Monsters;
using ArcAether.Mobs.Monsters.Bosses;
using ArcAether.Mobs.Monsters.Dungeons;
using ArcAether.Mobs.Monsters.Valkyries;
using ArcAether.Ores;
using ArcAether.Parachutes;
using ArcAether.Plants;
using ArcAether.Portals;
using ArcAether.Presents;
using ArcAether.Records;
using ArcAether.Sounds;
using ArcAether.Terrain;
using ArcAether.Time;
using ArcAether.Tools;
using ArcAether.Trees;
using ArcAether.Utility;
using ArcAether.Weapons;
using ArcAether.Woods;

namespace ArcAether;

public sealed class AetherMod : IModInitializer
{
    internal const string Id = "aether";

    public void OnInitialize()
    {
        AetherSounds.Register();
        AetherEffects.Register();
        AetherFoods.Register();
        AetherGround.Register();
        AetherClouds.Register();
        AetherTrees.Register();
        SkyrootWood.Register();
        AetherPlants.Register();
        BerryForagers.Register();
        AetherMasonry.Register();
        FloatingBlocks.Register();
        DoubleDropsFunction.Register();
        AetherOres.Register();
        AetherTorches.Register();
        SkyrootFurniture.Register();
        SkyrootBuckets.Register();
        SkyrootBoats.Register();
        AetherPresents.Register();
        AetherPortals.Register();
        AetherMachines.Register();
        SunAltars.Register();
        AetherTools.Register();
        AetherCrystals.Register();
        AetherWeapons.Register();
        GentleLightning.Register();
        AetherArmour.Register();
        AetherAccessories.Register();
        AetherDarts.Register();
        AetherParachutes.Register();
        AetherTreasures.Register();
        BookOfLore.Register();
        LifeShardItem.Register();
        AetherRecords.Register();
        AetherMaterials.Register();
        MoaBreeds.Register();
        AetherCompost.Register();
        AetherShelves.Register();
        AetherAnimals.Register();
        AetherMonsters.Register();
        DungeonMonsters.Register();
        ValkyrieKinds.Register();
        DungeonBosses.Register();
        QueenTalks.Register();
        DungeonStones.Register();
        AetherDungeons.Register();
        AetherWorld.Register();
        AetherClocks.Register();
        ColdAir.Register();
    }
}
