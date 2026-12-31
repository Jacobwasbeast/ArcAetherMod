using ArcAether.Materials;
using ArcAether.Sounds;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Stats;
using ConsolesForever.Util.Text;

namespace ArcAether.Weapons;

public sealed class KnifeItem : Item
{
    private const int StackLimit = 16;
    private const float Speed = 0.8f;

    internal KnifeItem() => SetMaxStackSize(StackLimit);

    public override Rarity GetRarity(ItemInstance itemInstance) => AetherRarity.Loot;

    public override string GetUseTooltip(ItemTooltipDataHolder tooltipData) => StringId.TooltipsThrow;

    public override InteractionResultHolder Use(Level level, Player player, InteractionHand hand)
    {
        ItemInstance held = player.GetItemInHand(hand);
        AetherSounds.PlayThrow(level, player, AetherSounds.KnifeThrow);
        if (!level.IsClientSide)
        {
            var knife = new ThrownKnife(level, player);
            knife.ShootFromRotation(player, player.XRot, player.YRot, 0.0f, Speed, 1.0f);
            level.AddEntity(knife);
            if (!player.Abilities.Instabuild)
                held.Shrink(1);
        }

        player.AwardStat(GenericStats.ItemsUsed(this), GenericStats.ParamItemsUsed(player, held));
        return new InteractionResultHolder(InteractionResult.Success, held);
    }
}
