using ConsolesForever.Core;
using ConsolesForever.Entities.Mobs.Animals;
using ConsolesForever.Items;
using ConsolesForever.Items.Materials;
using ConsolesForever.Items.Recipes;
using ConsolesForever.Levels;
using ConsolesForever.Menus;
using ConsolesForever.Menus.Containers;
using ConsolesForever.Util.Math;

namespace ArcAether.Mobs.Animals;

internal static class Fleece
{
    private const int ColourCount = 16;

    private static readonly ResourceLocation[] s_loot = new ResourceLocation[ColourCount];

    internal static void Register()
    {
        for (int i = 0; i < ColourCount; ++i)
            s_loot[i] = new ResourceLocation(AetherMod.Id,
                "entities/sheepuff/" + DyeColor.FromBlockData(i).GetJavaName());
    }

    internal static ResourceLocation GetLoot(DyeColor colour) => s_loot[colour.BlockData];

    internal static DyeColor Pick(Random random) => random.NextInt(100) switch
    {
        < 5 => DyeColor.LightBlue,
        < 10 => DyeColor.Cyan,
        < 15 => DyeColor.Lime,
        < 18 => DyeColor.Pink,
        _ => random.NextInt(500) == 0 ? DyeColor.Purple : DyeColor.White
    };

    internal static DyeColor Blend(Level level, DyeColor first, DyeColor second)
    {
        var bench = new CraftingContainer(new SheepContainer(), 2, 1);
        bench.SetItem(0, new ItemInstance(DyeItem.FromColor(first)));
        bench.SetItem(1, new ItemInstance(DyeItem.FromColor(second)));
        ItemInstance blend = Recipes.GetInstance().GetItemFor(bench, level, null, RecipeCategory.Crafting);
        return DyeItem.GetColor(blend.GetItem()) ?? (level.Random.NextBoolean() ? first : second);
    }
}
