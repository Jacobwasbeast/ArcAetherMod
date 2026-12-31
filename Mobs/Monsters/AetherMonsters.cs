using Arc.Api.Entity;
using ArcAether.Mobs.Monsters.Swets;
using ArcAether.Mobs.Monsters.Whirlwinds;
using ArcAether.Mobs.Monsters.Zephyrs;
using ConsolesForever.Core;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Sounds;

namespace ArcAether.Mobs.Monsters;

internal static class AetherMonsters
{
    private const int MostOnSurface = 15;
    private const int MostInDark = 5;
    private const int MostInSky = 4;
    private const int WhirlwindRange = 128;
    private const int SnowballRange = 64;
    private const int SnowballUpdates = 10;

    internal static MobKind AechorPlant { get; private set; }

    internal static MobKind Cockatrice { get; private set; }

    internal static MobKind BlueSwet { get; private set; }

    internal static MobKind GoldenSwet { get; private set; }

    internal static MobKind Whirlwind { get; private set; }

    internal static MobKind EvilWhirlwind { get; private set; }

    internal static MobKind Zephyr { get; private set; }

    internal static EntityType<ZephyrSnowball> ZephyrSnowball { get; private set; }

    internal static Crowd Surface { get; } = new(MostOnSurface);

    internal static Crowd Dark { get; } = new(MostInDark);

    internal static Crowd Sky { get; } = new(MostInSky);

    internal static SoundEvent AechorPlantShoot { get; private set; }

    internal static SoundEvent CockatriceShoot { get; private set; }

    internal static SoundEvent CockatriceFlap { get; private set; }

    internal static SoundEvent SwetAttack { get; private set; }

    internal static SoundEvent SwetJump { get; private set; }

    internal static SoundEvent SwetSquish { get; private set; }

    internal static SoundEvent WhirlwindDrop { get; private set; }

    internal static SoundEvent ZephyrShoot { get; private set; }

    internal static ParticleType ZephyrSnowflake { get; private set; }

    internal static ParticleType WhirlwindSpeck { get; private set; }

    internal static ParticleType EvilWhirlwindSpeck { get; private set; }

    internal static ResourceLocation WhirlwindJunk { get; } = new(AetherMod.Id, "selectors/whirlwind_junk");

    internal static ResourceLocation EvilWhirlwindJunk { get; } = new(AetherMod.Id, "selectors/evil_whirlwind_junk");

    internal static void Register()
    {
        RegisterWhirlwinds();
        RegisterZephyr();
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

    private static void RegisterWhirlwinds()
    {
        WhirlwindDrop = MobVoice.Sound("whirlwind", "drop");
        WhirlwindSpeck = AetherRegistry.AddParticle("passive_whirlwind");
        EvilWhirlwindSpeck = AetherRegistry.AddParticle("evil_whirlwind");
        WhirlwindSpawnFunction.Register();
        Whirlwind = AddWhirlwind<PassiveWhirlwind>("whirlwind", (type, level) => new PassiveWhirlwind(level), 0xFFFFFF);
        EvilWhirlwind = AddWhirlwind<EvilWhirlwind>("evil_whirlwind", (type, level) => new EvilWhirlwind(level),
            0x111111);
    }

    private static void RegisterZephyr()
    {
        ZephyrShoot = MobVoice.Sound("zephyr", "shoot");
        ZephyrSnowflake = AetherRegistry.AddParticle("zephyr_snowflake");
        ZephyrSnowball = AetherRegistry.AddEntity<ZephyrSnowball>("zephyr_snowball",
            (type, level) => new ZephyrSnowball(level), Zephyrs.ZephyrSnowball.Width, SnowballRange, SnowballUpdates);
        Zephyr = Add<Zephyr>("zephyr", (type, level) => new Zephyr(level), 4.5f, 3.5f, MobVoice.Of("zephyr"),
            0xDFDFDF, 0x99CFE8);
        Sky.Add(Zephyr);
        Zephyrs.Zephyr.DefineData();
    }

    private static MobKind AddWhirlwind<T>(string name, EntityType<T>.EntityFactory create, int spots)
        where T : Whirlwinds.Whirlwind
    {
        MobKind kind = MobRegistry.Add(name,
            MobRegistry.Build(SpawnGroup.Monster, create, 0.6f, 0.8f).FireImmune().TrackRangeBlocks(WhirlwindRange),
            new MobVoice(), 0x9FC3F7, spots).MakeFallProof();
        Whirlwinds.Whirlwind.DefineData(kind.GameType);
        Surface.Add(kind);
        return kind;
    }

    private static MobKind Add<T>(string name, EntityType<T>.EntityFactory create, float width, float height,
        MobVoice voice, int shell, int spots) where T : Mob
    {
        return MobRegistry.Add(name, MobRegistry.Build(SpawnGroup.Monster, create, width, height), voice, shell,
            spots);
    }
}
