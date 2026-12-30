using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Effects;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Stats;
using ConsolesForever.Util.Text;

namespace ArcAether.Buckets;

public sealed class DosedBucketItem : Item
{
    private const int DrinkTicks = 32;

    private readonly MobEffect _effect;
    private readonly int _effectTicks;
    private readonly Rarity _rarity;

    internal DosedBucketItem(MobEffect effect, int effectTicks, Rarity rarity)
    {
        _effect = effect;
        _effectTicks = effectTicks;
        _rarity = rarity;
        SetMaxStackSize(1);
    }

    public override Rarity GetRarity(ItemInstance itemInstance) => _rarity;

    public override int GetUseDuration(ItemInstance itemInstance) => DrinkTicks;

    public override int GetUseAnimation(ItemInstance itemInstance) => (int)UseAnim.Drink;

    public override string GetUseTooltip(ItemTooltipDataHolder tooltipData) => StringId.TooltipsDrink;

    public override InteractionResultHolder Use(Level level, Player player, InteractionHand hand)
    {
        player.StartUsingItem(hand);
        return new InteractionResultHolder(InteractionResult.Success, player.GetItemInHand(hand));
    }

    public override ItemInstance FinishUsingItem(ItemInstance itemInstance, Level level, LivingEntity entity)
    {
        if (!level.IsClientSide)
            entity.AddEffect(new MobEffectInstance(_effect, _effectTicks, 0, false, false), null);
        if (entity is not Player player)
            return itemInstance;
        player.AwardStat(GenericStats.ItemsUsed(this), GenericStats.ParamItemsUsed(player, itemInstance));
        return player.Abilities.Instabuild ? itemInstance : new ItemInstance(SkyrootBuckets.Empty);
    }
}
