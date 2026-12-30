using Arc;
using ArcAether.Armour;
using ArcAether.Boats;
using ArcAether.Buckets;
using ArcAether.Building;
using ArcAether.Clouds;
using ArcAether.Darts;
using ArcAether.Effects;
using ArcAether.Floating;
using ArcAether.Furniture;
using ArcAether.Ground;
using ArcAether.Materials;
using ArcAether.Ores;
using ArcAether.Plants;
using ArcAether.Sounds;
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
        AetherGround.Register();
        AetherClouds.Register();
        AetherTrees.Register();
        SkyrootWood.Register();
        AetherPlants.Register();
        AetherMasonry.Register();
        FloatingBlocks.Register();
        DoubleDropsFunction.Register();
        AetherOres.Register();
        AetherTorches.Register();
        SkyrootFurniture.Register();
        SkyrootBuckets.Register();
        SkyrootBoats.Register();
        AetherTools.Register();
        AetherWeapons.Register();
        AetherArmour.Register();
        AetherEffects.Register();
        AetherDarts.Register();
        AetherMaterials.Register();
        AetherCompost.Register();
        AetherShelves.Register();
    }
}
