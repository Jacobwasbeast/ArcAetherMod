using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;

namespace ArcAether.Tools;

internal static class ToolFit
{
    private const float BareHandSpeed = 1.0f;

    internal static bool Harvests(Player player, BlockState state) =>
        player.Inventory.GetDestroySpeed(state) > BareHandSpeed && player.CanDestroy(state);

    internal static bool Digs(Player player, InteractionHand hand, BlockState state)
    {
        ItemInstance tool = player.GetItemInHand(hand);
        float speed = hand == InteractionHand.MainHand
            ? player.Inventory.GetDestroySpeed(state)
            : tool.GetDestroySpeed(state);
        return speed > BareHandSpeed || tool.CanDestroySpecial(state);
    }
}
