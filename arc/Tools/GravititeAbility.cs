using Arc.Api.Tags;
using ArcAether.Floating;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Building;
using ConsolesForever.Blocks.Plants;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;

namespace ArcAether.Tools;

internal sealed class GravititeAbility : ToolAbility
{
    private const int Wear = 4;

    private static readonly Tag<Block> s_grounded =
        TagRegistry.Block(AetherRegistry.Id("gravitite_ability_blacklist"));

    internal override bool UseOn(Player player, Level level, BlockPos pos, InteractionHand hand, bool simulate)
    {
        BlockState state = level.GetBlockState(pos);
        if (player.IsSneaking() || !FloatingBlock.IsFree(level.GetBlockState(pos.Above())) ||
            !CanLift(level, pos, state) || !ToolFit.Digs(player, hand, state))
            return false;
        if (simulate || level.IsClientSide)
            return true;
        FloatingBlockEntity.Launch(level, pos, state, false);
        player.GetItemInHand(hand).HurtAndBreak(Wear, player);
        return true;
    }

    private static bool CanLift(Level level, BlockPos pos, BlockState state)
    {
        Block block = state.GetBlock();
        return !block.IsIndestructible() && block is not (DoorBlock or DoublePlantBlock) &&
               level.GetBlockEntity(pos) == null && !s_grounded.Contains(block);
    }
}
