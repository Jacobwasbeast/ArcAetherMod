using Arc;
using ArcAether.Buckets;
using ConsolesForever.Blocks.Crafting;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Items.Tools;

namespace ArcAether.Hooks;

[Mixin(typeof(CauldronBlock))]
public static class CauldronBucketHooks
{
    [WrapCall("Use", "ItemInstance::GetItem", Ordinal = 0)]
    public static bool Using(ItemInstance stack, ref Item result) => Disguise(stack, ref result);

    [WrapCall("GetInteractTooltip", "ItemInstance::GetItem")]
    public static bool Hinting(ItemInstance stack, ref Item result) => Disguise(stack, ref result);

    [Inject("UseInventory", At.Head)]
    public static void KeepSkyroot(CauldronBlock self, Player player, ItemInstance item, ref ItemInstance replacement,
        int count, ref CallbackInfo ci)
    {
        if (item.GetItem() is SkyrootBucketItem)
            replacement = SkyrootBuckets.Refit(replacement);
    }

    private static bool Disguise(ItemInstance stack, ref Item result)
    {
        if (SkyrootBuckets.IsHolding(stack, BucketFillType.Empty))
            result = Items.Bucket;
        else if (SkyrootBuckets.IsHolding(stack, BucketFillType.Water))
            result = Items.WaterBucket;
        else
            return true;
        return false;
    }
}
