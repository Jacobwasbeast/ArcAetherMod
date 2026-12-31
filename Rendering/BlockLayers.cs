using Arc.Api.Client.Rendering;
using ArcAether.Building;
using ArcAether.Clouds;
using ArcAether.Plants;
using ArcAether.Portals;
using ArcAether.Trees;
using ArcAether.Utility;
using ConsolesForever.Blocks;

namespace ArcAether.Rendering;

internal static class BlockLayers
{
    internal static void Register()
    {
        BlockRenderLayerMap layers = BlockRenderLayerMap.Instance;
        layers.PutBlocks(RenderLayer.GetTranslucent(), AetherClouds.Cold, AetherClouds.Blue, AetherClouds.Golden,
            AetherPortals.Portal,
            AetherMasonry.QuicksoilGlass, AetherMasonry.QuicksoilPane, AetherMasonry.Aerogel,
            AetherMasonry.AerogelFamily.Stairs, AetherMasonry.AerogelFamily.Slab,
            AetherMasonry.AerogelFamily.Slab.Double, AetherMasonry.AerogelFamily.Wall);
        layers.PutBlocks(RenderLayer.GetCutoutMipped(), AetherTrees.SkyrootLeaves, AetherTrees.GoldenOakLeaves,
            AetherTrees.CrystalLeaves, AetherTrees.CrystalFruitLeaves, AetherTrees.HolidayLeaves,
            AetherTrees.DecoratedHolidayLeaves);
        layers.PutBlocks(RenderLayer.GetCutout(), AetherPlants.BerryBush, AetherPlants.BerryBushStem,
            AetherPlants.PurpleFlower, AetherPlants.WhiteFlower, AetherPlants.SkyrootSapling,
            AetherPlants.GoldenOakSapling, AetherTorches.Ambrosium, AetherTorches.AmbrosiumWall);
        foreach (Block pot in AetherPlants.Pots)
            layers.PutBlock(pot, RenderLayer.GetCutout());
    }
}
