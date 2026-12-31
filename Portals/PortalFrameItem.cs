using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Server.Levels;
using ConsolesForever.Util.Text;

namespace ArcAether.Portals;

internal sealed class PortalFrameItem : Item
{
    public override string GetUseTooltip(ItemTooltipDataHolder tooltipData) =>
        tooltipData.EInteractionResult == InteractionResult.Success ? StringId.TooltipsPlace : null;

    public override InteractionResult UseOn(Player player, Level level, BlockPos pos, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool simulate)
    {
        ItemInstance held = player.GetItemInHand(hand);
        if (!level.GetBlockState(pos).GetMaterial().IsReplaceable())
            pos = pos.Relative(direction);
        DirectionAxis axis = player.GetDirection().Axis == DirectionAxis.X ? DirectionAxis.Z : DirectionAxis.X;
        BlockPos corner = pos.Above();
        if (!player.MayUseItemAt(pos, direction, held) || !HasRoom(level, corner, axis))
            return InteractionResult.Pass;
        if (simulate || level is not ServerLevel server)
            return InteractionResult.Success;
        PortalFrame.Place(level, corner, axis);
        PortalSites.Get(server).Add(corner);
        if (!player.Abilities.Instabuild)
            held.Shrink(1);
        return InteractionResult.Success;
    }

    private static bool HasRoom(Level level, BlockPos corner, DirectionAxis axis)
    {
        Direction along = PortalShape.AlongOf(axis);
        for (int i = -1; i <= PortalFrame.Width; ++i)
        for (int y = -1; y <= PortalFrame.Height; ++y)
        {
            if (!level.GetBlockState(corner.Relative(along, i).Above(y)).GetMaterial().IsReplaceable())
                return false;
        }

        return true;
    }
}
