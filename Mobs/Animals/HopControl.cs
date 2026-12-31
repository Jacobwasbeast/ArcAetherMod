using ConsolesForever.Core;
using ConsolesForever.Entities.Ai.Control;
using ConsolesForever.Util.Math;

namespace ArcAether.Mobs.Animals;

internal sealed class HopControl : MoveControl
{
    private readonly Aerbunny _aerbunny;

    internal HopControl(Aerbunny aerbunny) : base(aerbunny) => _aerbunny = aerbunny;

    public override void Tick()
    {
        base.Tick();
        if (_aerbunny.Zza == 0.0f)
            return;
        if (_aerbunny.OnGround)
            _aerbunny.GetJumpControl().Jump();
        else if (!_aerbunny.HorizontalCollision && IsAboveGround())
            _aerbunny.HopInAir();
    }

    private bool IsAboveGround()
    {
        var feet = new BlockPos(Mth.Floor(_aerbunny.X), Mth.Floor(_aerbunny.BoundingBox.MinY),
            Mth.Floor(_aerbunny.Z));
        return !_aerbunny.Level.IsEmptyBlock(feet.Below()) && _aerbunny.Level.IsEmptyBlock(feet.Above()) &&
               _aerbunny.Level.IsEmptyBlock(feet.Above(2));
    }
}
