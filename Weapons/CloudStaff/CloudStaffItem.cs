using ArcAether.Materials;
using ArcAether.Mobs;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Util.Text;

namespace ArcAether.Weapons.CloudStaff;

public sealed class CloudStaffItem : Item
{
    private const int Uses = 60;
    private const int SummonPuffs = 20;
    private const int UseCooldown = 10;

    internal CloudStaffItem()
    {
        SetMaxStackSize(1);
        SetMaxDamage(Uses);
    }

    public override Rarity GetRarity(ItemInstance itemInstance) => AetherRarity.Loot;

    public override bool CanAttackBlock(BlockState state, Level level, BlockPos pos, Player player) =>
        !player.Abilities.Instabuild;

    public override string GetUseTooltip(ItemTooltipDataHolder tooltipData) =>
        CanUse(tooltipData.Player) ? StringId.TooltipsUse : null;

    public override InteractionResultHolder Use(Level level, Player player, InteractionHand hand)
    {
        ItemInstance held = player.GetItemInHand(hand);
        if (player.Field0x738.IsOnCooldown(this) || !CanUse(player))
            return new InteractionResultHolder(InteractionResult.Pass, held);
        if (CloudStaffs.HasMinions(player))
        {
            if (!level.IsClientSide)
                CloudStaffs.Dismiss(player);
        }
        else
            Summon(level, player, held);

        player.Field0x738.AddCooldown(this, UseCooldown);
        return new InteractionResultHolder(InteractionResult.Success, held);
    }

    private static bool CanUse(Player player) => player.IsSneaking() || !CloudStaffs.HasMinions(player);

    private static void Summon(Level level, Player player, ItemInstance held)
    {
        if (level.IsClientSide)
        {
            Puffs.Surround(player, SummonPuffs);
            return;
        }

        if (!player.Abilities.Instabuild)
            held.HurtAndBreak(1, player);
        level.AddEntity(new CloudMinion(player, true));
        level.AddEntity(new CloudMinion(player, false));
    }
}
