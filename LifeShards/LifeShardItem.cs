using Arc.Api.Entity.Event;
using ArcAether.Materials;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Stats;
using ConsolesForever.Util.Text;

namespace ArcAether.LifeShards;

public sealed class LifeShardItem : Item
{
    private const string LimitKey = "aether.life_shard_limit";

    internal LifeShardItem() => SetMaxStackSize(1);

    public override Rarity GetRarity(ItemInstance itemInstance) => AetherRarity.Loot;

    public override string GetUseTooltip(ItemTooltipDataHolder tooltipData) =>
        !tooltipData.Player.Abilities.Instabuild && ExtraHealth.CountShards(tooltipData.Player) < ExtraHealth.MostShards
            ? StringId.TooltipsUse
            : null;

    public override InteractionResultHolder Use(Level level, Player player, InteractionHand hand)
    {
        ItemInstance held = player.GetItemInHand(hand);
        int shards = ExtraHealth.CountShards(player);
        if (player.Abilities.Instabuild)
            return new InteractionResultHolder(InteractionResult.Pass, held);
        if (shards >= ExtraHealth.MostShards)
        {
            if (!level.IsClientSide)
                player.DisplayClientMessage(
                    L10N.GetJavaString(LimitKey).Replace("%s", ExtraHealth.MostShards.ToString()), true);
            return new InteractionResultHolder(InteractionResult.Pass, held);
        }

        player.AwardStat(GenericStats.ItemsUsed(this), GenericStats.ParamItemsUsed(player, held));
        if (!level.IsClientSide)
        {
            ExtraHealth.SetShards(player, shards + 1);
            held.Shrink(1);
        }

        return new InteractionResultHolder(InteractionResult.Success, held);
    }

    internal static void Register()
    {
        AetherRegistry.AddItem("life_shard", new LifeShardItem(), AetherShelves.FoodAndDrinks);
        ServerPlayerEvents.CopyFrom.Register(ExtraHealth.Keep);
        ServerPlayerEvents.AfterRespawn.Register(ExtraHealth.Refill);
    }
}
