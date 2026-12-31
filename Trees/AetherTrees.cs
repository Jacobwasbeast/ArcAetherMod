using Arc.Api.Content;
using Arc.Api.ObjectBuilder;
using ArcAether.Building;
using ConsolesForever.Blocks;

namespace ArcAether.Trees;

internal static class AetherTrees
{
    private const float LeafHardness = 0.2f;
    private const int LeafIgnition = 30;
    private const int LeafBurning = 60;

    internal static AetherLeafBlock SkyrootLeaves { get; private set; }
    internal static AetherLeafBlock GoldenOakLeaves { get; private set; }
    internal static AetherLeafBlock CrystalLeaves { get; private set; }
    internal static AetherLeafBlock CrystalFruitLeaves { get; private set; }
    internal static AetherLeafBlock HolidayLeaves { get; private set; }
    internal static AetherLeafBlock DecoratedHolidayLeaves { get; private set; }

    internal static void Register()
    {
        SkyrootLeaves = Add("skyroot_leaves", MaterialColor.Grass);
        GoldenOakLeaves = Add("golden_oak_leaves", MaterialColor.Gold);
        CrystalLeaves = Add("crystal_leaves", MaterialColor.Diamond);
        CrystalFruitLeaves = Add("crystal_fruit_leaves", MaterialColor.Diamond);
        HolidayLeaves = Add("holiday_leaves", MaterialColor.ColorPurple);
        DecoratedHolidayLeaves = Add("decorated_holiday_leaves", MaterialColor.ColorPurple);
    }

    private static AetherLeafBlock Add(string name, MaterialColor color)
    {
        AetherLeafBlock leaves = BuildingBlocks.Add(name, new AetherLeafBlock(color),
            ArcBlockSettings.Of(Material.Leaves, color).Strength(LeafHardness).Sounds(SoundType.Grass)
                .TicksRandomly().NonOpaque(), AetherShelves.NaturalBlocks);
        FlammableBlockRegistry.GetDefaultInstance().Add(leaves, LeafIgnition, LeafBurning);
        return leaves;
    }
}
