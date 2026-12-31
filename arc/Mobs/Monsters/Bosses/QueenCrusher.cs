using ConsolesForever.Core;

namespace ArcAether.Mobs.Monsters.Bosses;

internal sealed class QueenCrusher
{
    private readonly ValkyrieQueen _queen;
    private readonly RoomBreaker _breaker;

    internal QueenCrusher(ValkyrieQueen queen, RoomBreaker breaker)
    {
        _queen = queen;
        _breaker = breaker;
    }

    internal void Tick()
    {
        if (!_breaker.IsAllowed)
            return;
        var eyes = new BlockPos(_queen.X, _queen.Y + _queen.GetEyeHeight(), _queen.Z);
        var feet = new BlockPos(_queen.X, _queen.Y, _queen.Z);
        Direction ahead = _queen.GetMotionDirection();
        ClearWay(eyes.Relative(ahead), feet.Relative(ahead));
        ClearWay(eyes, feet);
    }

    private void ClearWay(BlockPos upper, BlockPos lower)
    {
        if (_breaker.Smash(upper) || _breaker.Smash(lower))
            _queen.Swing(InteractionHand.MainHand);
    }
}
