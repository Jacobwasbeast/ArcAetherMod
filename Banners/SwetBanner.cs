using Arc.Api.Recipes;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.Decoration;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Items.Recipes;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;

namespace ArcAether.Banners;

internal static class SwetBanner
{
    private const string NameKey = "aether.block.aether.swet_banner";
    private const int Reach = 40;

    internal static void Register()
    {
        AetherShelves.FunctionalBlocks.Add(Make());
        CraftingRecipeTypeRegistry.Register(AetherRegistry.Id("swet_banner"), json =>
        {
            ShapelessRecipe recipe = CraftingRecipeTypeRegistry.ReadShapeless(json);
            recipe.ResultItem = Make();
            return recipe;
        });
    }

    internal static bool Is(ItemInstance stack) =>
        stack.GetTagElement(ItemInstance.TagDisplay) is CompoundTag display &&
        display.GetString(ItemInstance.TagLocName) == NameKey;

    internal static bool IsNear(Level level, BlockPos pos)
    {
        foreach (BlockEntity blockEntity in level.BlockEntities)
        {
            if (blockEntity is BannerBlockEntity { LocName: NameKey } banner &&
                banner.GetBlockPos().DistSqr(pos) <= Reach * Reach)
                return true;
        }

        return false;
    }

    private static ItemInstance Make()
    {
        var patterns = new ListTag();
        Add(patterns, BannerPattern.StripeDownleft, DyeColor.Cyan);
        Add(patterns, BannerPattern.StripeBottom, DyeColor.Cyan);
        Add(patterns, BannerPattern.StripeLeft, DyeColor.Cyan);
        Add(patterns, BannerPattern.HalfHorizontal, DyeColor.Black);
        Add(patterns, BannerPattern.StraightCross, DyeColor.Cyan);
        Add(patterns, BannerPattern.Border, DyeColor.White);
        Add(patterns, BannerPattern.GradientUp, DyeColor.LightBlue);
        Add(patterns, BannerPattern.Gradient, DyeColor.LightBlue);
        ItemInstance banner = BannerItem.MakeBanner(DyeColor.Black, patterns);
        BannerBlockEntity.AddTags(banner, DyeColor.Black.ItemData, null);
        banner.SetTranslatableName(NameKey);
        return banner;
    }

    private static void Add(ListTag patterns, BannerPattern pattern, DyeColor color)
    {
        var tag = new CompoundTag();
        tag.PutString(BannerBlockEntity.TagPattern, pattern.Hashname);
        tag.PutInt(BannerBlockEntity.TagColor, color.ItemData);
        patterns.Add(tag);
    }
}
