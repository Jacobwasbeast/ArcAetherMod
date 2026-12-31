using ArcAether.Mobs.Animals;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Entities.Mobs.Animals;
using ConsolesForever.Entities.Mobs.Animals.Water;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Items.Tools;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;
using ConsolesForever.Stats;

namespace ArcAether.Buckets;

internal static class AnimalBuckets
{
    internal static InteractionResult Fill(Player player, Level level, InteractionHand hand, Entity entity,
        HitResult hitResult)
    {
        ItemInstance held = player.GetItemInHand(hand);
        if (held.GetItem() is not SkyrootBucketItem bucket)
            return InteractionResult.Pass;
        if (CanMilk(entity, held))
            Milk(player, hand, entity, held);
        else if (CanCatch(entity, held))
            player.SetItemInHand(hand, bucket.CollectFish(player, entity, held));
        else
            return InteractionResult.Pass;
        return InteractionResult.Success;
    }

    internal static bool CanMilk(Entity entity, ItemInstance held) =>
        entity is Cow or FlyingCow && !((AgableMob)entity).IsBaby() &&
        SkyrootBuckets.IsHolding(held, BucketFillType.Empty);

    internal static bool CanCatch(Entity entity, ItemInstance held) =>
        entity is Fish && entity.IsInWater() && !entity.Removed &&
        (SkyrootBuckets.IsHolding(held, BucketFillType.Empty) || SkyrootBuckets.IsHolding(held, BucketFillType.Water));

    private static void Milk(Player player, InteractionHand hand, Entity cow, ItemInstance held)
    {
        player.AwardStat(GenericStats.CowsMilked(), GenericStats.ParamCowsMilked());
        cow.PlaySound(cow is FlyingCow ? AetherAnimals.Milk : SoundEvents.CowMilk, 1.0f, 1.0f);
        player.SetItemInHand(hand,
            ((SkyrootBucketItem)held.GetItem()).CreateResultItem(held, player, Items.MilkBucket, null));
    }
}
