using Arc.Api.Content;
using ArcAether.Food;
using ArcAether.Plants;
using ArcAether.Trees;
using ConsolesForever.Blocks;

namespace ArcAether.Materials;

internal static class AetherCompost
{
    private const float LightChance = 0.3f;
    private const float BushChance = 0.5f;
    private const float FlowerChance = 0.65f;

    internal static void Register()
    {
        Add(LightChance, AetherTrees.SkyrootLeaves, AetherTrees.GoldenOakLeaves, AetherTrees.CrystalLeaves,
            AetherTrees.CrystalFruitLeaves, AetherTrees.HolidayLeaves, AetherTrees.DecoratedHolidayLeaves,
            AetherPlants.SkyrootSapling, AetherPlants.GoldenOakSapling);
        Add(BushChance, AetherPlants.BerryBush, AetherPlants.BerryBushStem);
        Add(FlowerChance, AetherPlants.PurpleFlower, AetherPlants.WhiteFlower);
        CompostingChanceRegistry.Instance.Add(AetherFoods.BlueBerry, LightChance);
    }

    private static void Add(float chance, params Block[] blocks)
    {
        foreach (Block block in blocks)
            CompostingChanceRegistry.Instance.Add(block, chance);
    }
}
