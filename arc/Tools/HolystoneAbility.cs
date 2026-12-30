using ArcAether.Materials;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcAether.Tools;

internal sealed class HolystoneAbility : ToolAbility
{
    private const int ShardChance = 50;

    internal override void AfterBreaking(Level level, Player player, BlockPos pos, BlockState state)
    {
        if (state.GetDestroySpeed(level, pos) > 0.0f && ToolFit.Harvests(player, state) &&
            player.Random.NextInt(ShardChance) == 0)
            Block.PopResource(level, pos, new ItemInstance(AetherMaterials.AmbrosiumShard));
    }
}
