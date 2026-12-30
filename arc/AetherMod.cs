using Arc;
using ArcAether.Boats;
using ArcAether.Buckets;
using ArcAether.Building;
using ArcAether.Clouds;
using ArcAether.Floating;
using ArcAether.Furniture;
using ArcAether.Ground;
using ArcAether.Materials;
using ArcAether.Ores;
using ArcAether.Plants;
using ArcAether.Tools;
using ArcAether.Trees;
using ArcAether.Utility;
using ArcAether.Woods;

namespace ArcAether;

public sealed class AetherMod : IModInitializer
{
    internal const string Id = "aether";

    public void OnInitialize()
    {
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
        AetherMaterials.Register();
        AetherCompost.Register();
        AetherShelves.Register();
    }
}
