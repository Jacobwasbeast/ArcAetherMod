using ArcAether.Ground;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;
using ConsolesForever.Stats;
using ConsolesForever.Util.Text;

namespace ArcAether.Materials;

public sealed class AmbrosiumShardItem : GroundChangingItem
{
    private const int EatTicks = 16;
    private const float Healing = 1.0f;
    private const float Pitch = 2.0f;

    internal AmbrosiumShardItem() : base(GroundChanges.ForAmbrosium(), SoundEvents.NoteChime, 1.0f, Pitch)
    {
    }

    public override int GetUseDuration(ItemInstance itemInstance) => EatTicks;

    public override int GetUseAnimation(ItemInstance itemInstance) => (int)UseAnim.Eat;

    public override string GetUseTooltip(ItemTooltipDataHolder tooltipData) =>
        base.GetUseTooltip(tooltipData) ?? (CanEat(tooltipData.Player) ? StringId.TooltipsEat : null);

    public override InteractionResultHolder Use(Level level, Player player, InteractionHand hand)
    {
        ItemInstance held = player.GetItemInHand(hand);
        if (!CanEat(player))
            return new InteractionResultHolder(InteractionResult.Fail, held);
        player.StartUsingItem(hand);
        return new InteractionResultHolder(InteractionResult.Success, held);
    }

    public override ItemInstance FinishUsingItem(ItemInstance itemInstance, Level level, LivingEntity entity)
    {
        entity.Heal(Healing);
        if (entity is not Player player)
            return itemInstance;
        player.AwardStat(GenericStats.ItemsUsed(this), GenericStats.ParamItemsUsed(player, itemInstance));
        if (!player.Abilities.Instabuild)
            itemInstance.Shrink(1);
        return itemInstance;
    }

    private static bool CanEat(Player player) =>
        player.Abilities.Instabuild || player.GetHealth() < player.GetMaxHealth();
}
