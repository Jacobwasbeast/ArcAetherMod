using ConsolesForever.Util.Math;

namespace ArcAether.Mobs.Mounts;

internal sealed class WingBeat
{
    private const float Folded = 0.1f;
    private const float Eagerness = 0.078f;
    private const float Period = 15.9f;

    private float _spread;
    private float _lastSpread;

    internal void Tick(bool isGrounded)
    {
        _lastSpread = _spread;
        _spread += ((isGrounded ? Folded : 1.0f) - _spread) * Eagerness;
    }

    internal float GetSpread(float partialTicks) => Mth.Lerp(partialTicks, _lastSpread, _spread);

    internal static float GetAngle(float spread, float age) => spread * Mth.Sin(age / Period);
}
