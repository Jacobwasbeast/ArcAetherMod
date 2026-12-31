using Arc.Api.Tags;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.GameRules;
using ConsolesForever.Levels;

namespace ArcAether.Mobs.Monsters.Bosses;

internal sealed class QueenCrusher
{
    private const float HardestBlock = 100.0f;

    private readonly ValkyrieQueen _queen;
    private readonly Tag<Block> _unbreakable;

    internal QueenCrusher(ValkyrieQueen queen, Tag<Block> unbreakable)
    {
        _queen = queen;
        _unbreakable = unbreakable;
    }

    internal void Tick()
    {
        if (!_queen.Level.GetGameRules().GetBoolean((int)GameRulesRule.Mobgriefing))
            return;
        var eyes = new BlockPos(_queen.X, _queen.Y + _queen.GetEyeHeight(), _queen.Z);
        var feet = new BlockPos(_queen.X, _queen.Y, _queen.Z);
        Direction ahead = _queen.GetMotionDirection();
        ClearWay(eyes.Relative(ahead), feet.Relative(ahead));
        ClearWay(eyes, feet);
    }

    private void ClearWay(BlockPos upper, BlockPos lower)
    {
        if (Smash(upper) || Smash(lower))
            _queen.Swing(InteractionHand.MainHand);
    }

    private bool Smash(BlockPos pos)
    {
        Level level = _queen.Level;
        BlockState state = level.GetBlockState(pos);
        return state.GetMaterial() != Material.Air && !_unbreakable.Contains(state.GetBlock()) &&
               state.GetDestroySpeed(level, pos) is >= 0.0f and < HardestBlock &&
               state.GetClipAABB(level, pos) != Block.NullAABB &&
               (_queen.Room == null || _queen.Room.Contains(pos)) && level.DestroyBlock(pos, true);
    }
}
