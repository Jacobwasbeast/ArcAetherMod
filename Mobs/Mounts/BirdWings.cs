using System;
using ConsolesForever.Util.Math;

namespace ArcAether.Mobs.Mounts;

internal sealed class BirdWings
{
    private const float Opening = 0.45f;
    private const float TurnPerTick = 3.0f;
    private const float BeatSpeed = 0.225f;

    private float _spread;
    private float _lastSpread;
    private float _turn;
    private float _lastTurn;

    internal void Tick(bool isGrounded)
    {
        _lastSpread = _spread;
        _lastTurn = _turn;
        _spread = isGrounded ? 0.0f : Math.Min(_spread + Opening, 1.0f);
        _turn = isGrounded ? TurnPerTick : _turn + TurnPerTick;
    }

    internal float GetAngle(float partialTicks) =>
        (Mth.Sin(Mth.Lerp(partialTicks, _lastTurn, _turn) * BeatSpeed) + 1.0f) *
        Mth.Lerp(partialTicks, _lastSpread, _spread);
}
