using System;
using ConsolesForever.Entities;

namespace ArcAether.Effects;

internal sealed class Stagger
{
    private const double PushScale = 0.1;
    private const double PushBlend = 0.2;
    private const double TurnScale = Math.PI / 4.0;
    private const double TurnBlend = 0.125;

    private double _push;
    private double _turn;

    internal void Sway(LivingEntity entity)
    {
        double gust = entity.Level.Random.NextGaussian();
        _push = PushBlend * PushScale * gust + (1.0 - PushBlend) * _push;
        _turn = TurnBlend * TurnScale * gust + (1.0 - TurnBlend) * _turn;
        entity.Xd += _push;
        entity.Zd += _push;
        entity.YRot += (float)_turn;
        entity.XRot += (float)_turn;
    }
}
