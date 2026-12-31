using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Items.Tools;
using ConsolesForever.Levels;

namespace ArcAether.Buckets;

internal sealed class SkyrootBucketItem : BucketItem
{
    internal SkyrootBucketItem(BucketFillType fill) : base(fill)
    {
    }

    public override bool TestUse(Level level, Player player, InteractionHand hand) =>
        !WouldBurn(level, player) && base.TestUse(level, player, hand);

    public override InteractionResultHolder Use(Level level, Player player, InteractionHand hand)
    {
        if (WouldBurn(level, player))
            return new InteractionResultHolder(InteractionResult.Fail, player.GetItemInHand(hand));
        InteractionResultHolder used = base.Use(level, player, hand);
        used.Object = SkyrootBuckets.Refit(used.Object);
        return used;
    }

    public override ItemInstance FinishUsingItem(ItemInstance itemInstance, Level level, LivingEntity entity) =>
        SkyrootBuckets.Refit(base.FinishUsingItem(itemInstance, level, entity));

    private bool WouldBurn(Level level, Player player)
    {
        if (FillType != BucketFillType.Empty)
            return false;
        HitResult hit = GetPlayerHitResult(player, level, true);
        return hit is { Type: HitResultType.Block } &&
            level.GetLiquidBlockState(hit.AsBlockPos).GetMaterial() == Material.Lava;
    }
}
