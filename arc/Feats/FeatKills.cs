using System.Collections.Generic;
using Arc.Api.Entity.Event;
using ArcAether.Mobs;
using ArcAether.Mobs.Monsters.Zephyrs;
using ArcAether.Weapons;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Damage;
using ConsolesForever.Entities.Players;

namespace ArcAether.Feats;

internal static class FeatKills
{
    private static readonly Dictionary<ulong, FeatMark> s_marks = new();

    internal static FeatMark ZephyrHammered { get; set; }

    internal static void Register() => ServerLivingEntityEvents.AfterDeath.Register(Note);

    internal static void Add(MobKind kind, FeatMark mark) => s_marks.Add(kind.GameType, mark);

    private static void Note(LivingEntity victim, DamageSource source)
    {
        Player killer = source.GetEntity() as Player ??
                        (victim.LastHurtByPlayerTime > 0 ? victim.LastHurtByPlayer : null);
        if (killer == null)
            return;
        if (s_marks.TryGetValue(victim.GetType(), out FeatMark mark))
            mark.Give(killer);
        if (victim is Zephyr && source.GetDirectEntity() is HammerWave)
            ZephyrHammered.Give(killer);
    }
}
