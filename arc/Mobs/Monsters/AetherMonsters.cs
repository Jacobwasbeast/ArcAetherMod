using Arc.Api.Entity;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Sounds;

namespace ArcAether.Mobs.Monsters;

internal static class AetherMonsters
{
    private const int MostOnSurface = 15;
    private const int MostInDark = 5;

    internal static MobKind AechorPlant { get; private set; }

    internal static MobKind Cockatrice { get; private set; }

    internal static Crowd Surface { get; } = new(MostOnSurface);

    internal static Crowd Dark { get; } = new(MostInDark);

    internal static SoundEvent AechorPlantShoot { get; private set; }

    internal static SoundEvent CockatriceShoot { get; private set; }

    internal static SoundEvent CockatriceFlap { get; private set; }

    internal static void Register()
    {
        AechorPlantShoot = MobVoice.Sound("aechor_plant", "shoot");
        CockatriceShoot = MobVoice.Sound("cockatrice", "shoot");
        CockatriceFlap = MobVoice.Sound("cockatrice", "flap");
        AechorPlant = Add<AechorPlant>("aechor_plant", (type, level) => new AechorPlant(level), 1.0f, 1.0f,
            MobVoice.OfQuiet("aechor_plant"), 0x076178, 0x4BC69E);
        Cockatrice = Add<Cockatrice>("cockatrice", (type, level) => new Cockatrice(level), 0.9f, 2.15f,
            MobVoice.Of("cockatrice"), 0x6CB15C, 0x6C579D).MakeFallProof();
        Surface.Add(AechorPlant);
        Dark.Add(Cockatrice);
        Monsters.AechorPlant.DefineData(AechorPlant.GameType);
        Monsters.Cockatrice.DefineData(Cockatrice.GameType);
    }

    private static MobKind Add<T>(string name, EntityType<T>.EntityFactory create, float width, float height,
        MobVoice voice, int shell, int spots) where T : Mob
    {
        return MobRegistry.Add(name, MobRegistry.Build(SpawnGroup.Monster, create, width, height), voice, shell,
            spots);
    }
}
