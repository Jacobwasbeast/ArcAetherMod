using ConsolesForever.Entities.Ai.Control;
using ConsolesForever.Entities.Mobs;

namespace ArcAether.Mobs.Monsters.Swets;

internal sealed class SwetMoveControl : MoveControl
{
    private const float MostTurn = 90.0f;
    private const int ShortestWait = 10;
    private const int WaitSpread = 20;
    private const int HuntingShare = 6;

    private readonly Swet _swet;

    private int _wait;
    private bool _isHunting;

    internal SwetMoveControl(Swet swet) : base(swet)
    {
        _swet = swet;
        Heading = swet.YRot;
    }

    internal float Heading { get; private set; }

    internal bool CanHop { get; set; }

    internal void Head(float heading, bool isHunting)
    {
        Heading = heading;
        _isHunting = isHunting;
    }

    internal void Hop()
    {
        SpeedModifier = 1.0;
        Operation = MoveControlOperation.MoveTo;
    }

    public override void Tick()
    {
        if (_swet.IsFriendly)
            return;
        _swet.YRot = Rotlerp(_swet.YRot, Heading, MostTurn);
        _swet.YHeadRot = _swet.YRot;
        _swet.YBodyRot = _swet.YRot;
        if (Operation != MoveControlOperation.MoveTo)
        {
            _swet.SetZza(0.0f);
            return;
        }

        Operation = MoveControlOperation.Wait;
        if (_swet.OnGround && _wait-- > 0)
        {
            _swet.Xxa = 0.0f;
            _swet.Zza = 0.0f;
            _swet.SetSpeed(0.0f);
            return;
        }

        _swet.SetSpeed((float)(SpeedModifier *
                               _swet.GetAttribute(SharedMonsterAttributes.MovementSpeed).GetValue()));
        if (!_swet.OnGround)
            return;
        _wait = (ShortestWait + _swet.GetRandom().NextInt(WaitSpread)) / (_isHunting ? HuntingShare : 1);
        _swet.GetJumpControl().Jump();
        _swet.PlayJump();
    }
}
