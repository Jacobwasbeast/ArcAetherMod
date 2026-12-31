using Arc.Api.Entity;
using ArcAether.Mobs.Monsters.Valkyries;
using ConsolesForever.Sounds;

namespace ArcAether.Mobs.Monsters.Bosses;

internal static class DungeonBosses
{
    private const float SliderSize = 2.0f;
    private const float SunSpiritWidth = 2.5f;
    private const float SunSpiritHeight = 3.4f;

    internal static MobKind Slider { get; private set; }

    internal static MobKind ValkyrieQueen { get; private set; }

    internal static MobKind SunSpirit { get; private set; }

    internal static SoundEvent SunSpiritInteract { get; private set; }

    internal static SoundEvent SunSpiritActivate { get; private set; }

    internal static SoundEvent SunSpiritShootFire { get; private set; }

    internal static SoundEvent SunSpiritShootIce { get; private set; }

    internal static SoundEvent QueenInteract { get; private set; }
    internal static SoundEvent SliderAwaken { get; private set; }

    internal static SoundEvent SliderCollide { get; private set; }

    internal static SoundEvent SliderMove { get; private set; }

    internal static SoundEvent WaterEvaporate { get; private set; }

    internal static void Register()
    {
        WaterEvaporate = AetherRegistry.AddSound("block.water.evaporate");
        SliderAwaken = MobVoice.Sound("slider", "awaken");
        SliderCollide = MobVoice.Sound("slider", "collide");
        SliderMove = MobVoice.Sound("slider", "move");
        Slider = MobRegistry.Add("slider",
            MobRegistry.Build<Slider>(SpawnGroup.Monster, (type, level) => new Slider(level), SliderSize, SliderSize),
            MobVoice.Of("slider"), 0xA7A7A7, 0x5C9FF2);
        Bosses.Slider.DefineData();
        QueenInteract = MobVoice.Sound("valkyrie_queen", "interact");
        ValkyrieQueen = MobRegistry.Add("valkyrie_queen",
            MobRegistry.Build<ValkyrieQueen>(SpawnGroup.Monster, (type, level) => new ValkyrieQueen(level),
                ValkyrieKinds.Width, ValkyrieKinds.Height), MobVoice.OfQuiet("valkyrie_queen"), 0xF2D200, 0xF9F5E3);
        Bosses.ValkyrieQueen.DefineData();
        RegisterSunSpirit();
    }

    private static void RegisterSunSpirit()
    {
        SunSpiritInteract = MobVoice.Sound("sun_spirit", "interact");
        SunSpiritActivate = MobVoice.Sound("sun_spirit", "activate");
        SunSpiritShootFire = MobVoice.Sound("sun_spirit", "shoot_fire");
        SunSpiritShootIce = MobVoice.Sound("sun_spirit", "shoot_ice");
        SunSpirit = MobRegistry.Add("sun_spirit",
            MobRegistry.Build<SunSpirit>(SpawnGroup.Monster, (type, level) => new SunSpirit(level), SunSpiritWidth,
                SunSpiritHeight), MobVoice.OfQuiet("sun_spirit"), 0xFEF500, 0xFF6D01);
        Bosses.SunSpirit.DefineData();
    }
}
