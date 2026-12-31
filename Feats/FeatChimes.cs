using System.Collections.Generic;
using ConsolesForever.Sounds;
using ConsolesForever.Stats;

namespace ArcAether.Feats;

internal static class FeatChimes
{
    private static readonly Dictionary<Stat, SoundEvent> s_chimes = new();

    internal static void Set(Stat achievement, SoundEvent chime) => s_chimes[achievement] = chime;

    internal static SoundEvent Find(Stat achievement) => s_chimes.GetValueOrDefault(achievement);
}
