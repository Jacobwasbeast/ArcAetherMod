using Arc.Api.Entity;
using ArcAether.Mobs.Monsters.Valkyries;
using ConsolesForever.Sounds;

namespace ArcAether.Mobs.Monsters.Bosses;

internal static class DungeonBosses
{
    private const float SliderSize = 2.0f;

    internal static MobKind Slider { get; private set; }

    internal static MobKind ValkyrieQueen { get; private set; }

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
    }
}
