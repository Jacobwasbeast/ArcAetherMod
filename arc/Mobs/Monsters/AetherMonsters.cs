using Arc.Api.Entity;
using ArcAether.Mobs.Monsters.Swets;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Sounds;

namespace ArcAether.Mobs.Monsters;

internal static class AetherMonsters
{
    private const int MostOnSurface = 15;
    private const int MostInDark = 5;

    internal static MobKind AechorPlant { get; private set; }

    internal static MobKind Cockatrice { get; private set; }

    internal static MobKind BlueSwet { get; private set; }

    internal static MobKind GoldenSwet { get; private set; }

    internal static Crowd Surface { get; } = new(MostOnSurface);

    internal static Crowd Dark { get; } = new(MostInDark);

    internal static SoundEvent AechorPlantShoot { get; private set; }

    internal static SoundEvent CockatriceShoot { get; private set; }

    internal static SoundEvent CockatriceFlap { get; private set; }

    internal static SoundEvent SwetAttack { get; private set; }

    internal static SoundEvent SwetJump { get; private set; }

    internal static SoundEvent SwetSquish { get; private set; }

    internal static void Register()
    {
        SwetAttack = MobVoice.Sound("swet", "attack");
        SwetJump = MobVoice.Sound("swet", "jump");
        SwetSquish = MobVoice.Sound("swet", "squish");
        AechorPlantShoot = MobVoice.Sound("aechor_plant", "shoot");
        CockatriceShoot = MobVoice.Sound("cockatrice", "shoot");
        CockatriceFlap = MobVoice.Sound("cockatrice", "flap");
        AechorPlant = Add<AechorPlant>("aechor_plant", (type, level) => new AechorPlant(level), 1.0f, 1.0f,
            MobVoice.OfQuiet("aechor_plant"), 0x076178, 0x4BC69E);
        Cockatrice = Add<Cockatrice>("cockatrice", (type, level) => new Cockatrice(level), 0.9f, 2.15f,
            MobVoice.Of("cockatrice"), 0x6CB15C, 0x6C579D).MakeFallProof();
        MobVoice swetVoice = MobVoice.OfQuiet("swet");
        BlueSwet = Add<BlueSwet>("blue_swet", (type, level) => new BlueSwet(level), 0.9f, 0.9f, swetVoice, 0x4FB1DA,
            0xCDDA4F);
        GoldenSwet = Add<GoldenSwet>("golden_swet", (type, level) => new GoldenSwet(level), 0.9f, 0.9f, swetVoice,
            0xCDDA4F, 0x4FB1DA);
        Surface.Add(AechorPlant);
        Surface.Add(BlueSwet);
        Surface.Add(GoldenSwet);
        Dark.Add(Cockatrice);
        Monsters.AechorPlant.DefineData(AechorPlant.GameType);
        Monsters.Cockatrice.DefineData(Cockatrice.GameType);
        Swet.DefineData(BlueSwet.GameType);
        Swet.DefineData(GoldenSwet.GameType);
    }

    private static MobKind Add<T>(string name, EntityType<T>.EntityFactory create, float width, float height,
        MobVoice voice, int shell, int spots) where T : Mob
    {
        return MobRegistry.Add(name, MobRegistry.Build(SpawnGroup.Monster, create, width, height), voice, shell,
            spots);
    }
}
