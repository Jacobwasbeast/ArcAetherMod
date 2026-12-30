using Arc.Api.Client.Rendering;
using ArcAether.Building;
using ArcAether.Clouds;
using ArcAether.Trees;

namespace ArcAether.Rendering;

internal static class BlockLayers
{
    internal static void Register()
    {
        BlockRenderLayerMap layers = BlockRenderLayerMap.Instance;
        layers.PutBlocks(RenderLayer.GetTranslucent(), AetherClouds.Cold, AetherClouds.Blue, AetherClouds.Golden,
            AetherMasonry.QuicksoilGlass, AetherMasonry.QuicksoilPane, AetherMasonry.Aerogel,
            AetherMasonry.AerogelFamily.Stairs, AetherMasonry.AerogelFamily.Slab,
            AetherMasonry.AerogelFamily.Slab.Double, AetherMasonry.AerogelFamily.Wall);
        layers.PutBlocks(RenderLayer.GetCutoutMipped(), AetherTrees.SkyrootLeaves, AetherTrees.GoldenOakLeaves,
            AetherTrees.CrystalLeaves, AetherTrees.CrystalFruitLeaves, AetherTrees.HolidayLeaves,
            AetherTrees.DecoratedHolidayLeaves);
    }
}
