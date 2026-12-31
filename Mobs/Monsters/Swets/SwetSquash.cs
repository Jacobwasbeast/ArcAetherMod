using System;
using ConsolesForever.Util.Math;

namespace ArcAether.Mobs.Monsters.Swets;

internal sealed class SwetSquash
{
    private const float TallHeight = 1.425f;
    private const float TallWidth = 0.875f;
    private const float Settling = 0.25f;
    private const float EarlyFlattening = 0.04f;
    private const float LateFlattening = 0.06f;
    private const int EarlyTicks = 2;
    private const int LateTicks = 3;
    private const int MostTicks = 10;

    private int _airTicks;
    private float _height = 1.0f;
    private float _lastHeight = 1.0f;
    private float _width = 1.0f;
    private float _lastWidth = 1.0f;

    internal float GetHeight(float partialTicks) => Mth.Lerp(partialTicks, _lastHeight, _height);

    internal float GetWidth(float partialTicks) => Mth.Lerp(partialTicks, _lastWidth, _width);

    internal void Tick(bool isInAir)
    {
        _lastHeight = _height;
        _lastWidth = _width;
        _airTicks = isInAir ? _airTicks + 1 : 0;
        if (_airTicks < EarlyTicks)
        {
            _height = _height < 1.0f ? _height + Settling : 1.0f;
            _width = _width > 1.0f ? _width - Settling : 1.0f;
            return;
        }

        float rate = _airTicks > LateTicks ? LateFlattening : _airTicks > EarlyTicks ? EarlyFlattening : 0.0f;
        float flattening = rate * Math.Min(_airTicks, MostTicks);
        _height = TallHeight - flattening;
        _width = TallWidth + flattening;
    }
}
