using ConsolesForever.Entities.Mobs;
using ConsolesForever.Sounds;
using ConsolesForever.Util.Java;
using ConsolesForever.Util.Math;

namespace ArcAether.Mobs.Mounts;

internal sealed class FlapSound
{
    private const float Volume = 0.15f;
    private const float Range = 16.0f;
    private const int TicksBetween = 15;
    private const float LowPitch = 0.7f;
    private const float PitchSpread = 0.3f;

    private int _wait;

    internal void Restart() => _wait = 0;

    internal void Tick(Mob mob, SoundEvent sound, bool isFlying)
    {
        if (_wait > 0)
        {
            --_wait;
            return;
        }

        if (!isFlying)
            return;
        _wait = TicksBetween;
        Random random = mob.GetRandom();
        mob.Level.PlaySound(null, mob.X, mob.Y, mob.Z, sound, SoundSource.Neutral, Volume,
            Math.Max(random.NextFloat(), LowPitch) + Math.Min(random.NextFloat(), PitchSpread), Range);
    }
}
