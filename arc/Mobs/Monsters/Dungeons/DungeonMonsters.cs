using Arc.Api.Entity;
using ConsolesForever.Core;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Sounds;

namespace ArcAether.Mobs.Monsters.Dungeons;

internal static class DungeonMonsters
{
    internal static MobKind Mimic { get; private set; }
    internal static MobKind Sentry { get; private set; }

    internal static MobKind FireMinion { get; private set; }
    internal static SoundEvent MimicAttack { get; private set; }
    internal static SoundEvent MimicKill { get; private set; }
    internal static SoundEvent SentryJump { get; private set; }
    internal static SoundEvent SentrySquish { get; private set; }
    internal static ParticleType SentryChips { get; private set; }

    internal static void Register()
    {
        MimicAttack = MobVoice.Sound("mimic", "attack");
        MimicKill = MobVoice.Sound("mimic", "kill");
        SentryJump = MobVoice.Sound("sentry", "jump");
        SentrySquish = MobVoice.Sound("sentry", "squish");
        SentryChips = AetherRegistry.AddParticle("sentry_chips");
        Mimic = Add<Mimic>("mimic", (type, level) => new Mimic(level), 1.0f, 2.0f, MobVoice.OfQuiet("mimic"),
            0xB18132, 0x605A4E);
        Sentry = Add<Sentry>("sentry", (type, level) => new Sentry(level), 0.9f, 0.9f, MobVoice.Of("sentry"),
            0x808080, 0x3A8AEC);
        Dungeons.Sentry.DefineData();
        FireMinion = Add<FireMinion>("fire_minion", (type, level) => new FireMinion(level), 1.1f, 1.95f,
            MobVoice.OfQuiet("fire_minion"), 0xFF6D01, 0xFEF500);
    }

    private static MobKind Add<T>(string name, EntityType<T>.EntityFactory create, float width, float height,
        MobVoice voice, int shell, int spots) where T : Mob
    {
        return MobRegistry.Add(name, MobRegistry.Build(SpawnGroup.Monster, create, width, height), voice, shell,
            spots);
    }
}
