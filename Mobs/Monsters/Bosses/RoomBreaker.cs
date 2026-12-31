using Arc.Api.Tags;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.GameRules;
using ConsolesForever.Levels;

namespace ArcAether.Mobs.Monsters.Bosses;

internal sealed class RoomBreaker
{
    private const float HardestBlock = 100.0f;

    private readonly DungeonBoss _boss;
    private readonly Tag<Block> _unbreakable;

    internal RoomBreaker(DungeonBoss boss, string unbreakable)
    {
        _boss = boss;
        _unbreakable = TagRegistry.Block(AetherRegistry.Id(unbreakable));
    }

    internal bool IsAllowed => _boss.Level.GetGameRules().GetBoolean((int)GameRulesRule.Mobgriefing);

    internal bool Spares(BlockState state) => _unbreakable.Contains(state.GetBlock());

    internal bool Smash(BlockPos pos)
    {
        Level level = _boss.Level;
        BlockState state = level.GetBlockState(pos);
        return state.GetMaterial() != Material.Air && !Spares(state) &&
               state.GetDestroySpeed(level, pos) is >= 0.0f and < HardestBlock &&
               state.GetClipAABB(level, pos) != Block.NullAABB &&
               (_boss.Room == null || _boss.Room.Contains(pos)) && level.DestroyBlock(pos, true);
    }
}
