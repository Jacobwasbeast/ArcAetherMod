using Arc.Api.ScreenHandler;
using ArcAether.Materials;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Server.Players;
using ConsolesForever.Util.Text;

namespace ArcAether.Lore;

internal sealed class LoreBookItem : Item
{
    internal LoreBookItem() => SetMaxStackSize(1);

    public override Rarity GetRarity(ItemInstance itemInstance) => AetherRarity.Loot;

    public override string GetUseTooltip(ItemTooltipDataHolder tooltipData) => StringId.TooltipsRead;

    public override bool TestUse(Level level, Player player, InteractionHand hand) => true;

    public override InteractionResultHolder Use(Level level, Player player, InteractionHand hand)
    {
        if (player is ServerPlayer reader)
            reader.OpenHandledScreen(new LoreOpening());
        return new InteractionResultHolder(InteractionResult.Success, player.GetItemInHand(hand));
    }
}
