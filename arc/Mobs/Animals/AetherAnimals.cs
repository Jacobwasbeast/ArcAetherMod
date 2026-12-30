using Arc.Api.Entity;
using ArcAether.Mobs.Moas;
using ArcAether.Mobs.Mounts;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Sounds;

namespace ArcAether.Mobs.Animals;

internal static class AetherAnimals
{
    internal static MobKind FlyingCow { get; private set; }
    internal static MobKind Phyg { get; private set; }
    internal static MobKind Sheepuff { get; private set; }
    internal static MobKind Aerbunny { get; private set; }

    internal static MobKind Aerwhale { get; private set; }
    internal static MobKind Moa { get; private set; }

    internal static SoundEvent Lift { get; private set; }

    internal static SoundEvent Milk { get; private set; }
    internal static SoundEvent Shear { get; private set; }
    internal static SoundEvent Flap { get; private set; }
    internal static SoundEvent LayEgg { get; private set; }

    internal static void Register()
    {
        Lift = MobVoice.Sound("aerbunny", "lift");
        Milk = MobVoice.Sound("flying_cow", "milk");
        Shear = MobVoice.Sound("sheepuff", "shear");
        Flap = MobVoice.Sound("moa", "flap");
        LayEgg = MobVoice.Sound("moa", "egg");
        FlyingCow = Add<FlyingCow>("flying_cow", (type, level) => new FlyingCow(level), 0.9f, 1.4f,
            MobVoice.OfMount("flying_cow"), 0xD8D8D8, 0xFFD939).MakeFallProof();
        Phyg = Add<Phyg>("phyg", (type, level) => new Phyg(level), 0.9f, 0.9f, MobVoice.OfMount("phyg"), 0xFFC1D0,
            0xFFD939).MakeFallProof();
        Sheepuff = Add<Sheepuff>("sheepuff", (type, level) => new Sheepuff(level), 0.9f, 1.3f,
            MobVoice.OfWalker("sheepuff"), 0xE2FCFF, 0xCB9090);
        Aerbunny = Add<Aerbunny>("aerbunny", (type, level) => new Aerbunny(level), 0.6f, 0.5f,
            MobVoice.OfQuiet("aerbunny"), 0xE2FCFF, 0xFFDFF9).MakeFallProof();
        Aerwhale = MobRegistry.Add("aerwhale", MobRegistry.Build<Aerwhale>(SpawnGroup.Ambient,
            (type, level) => new Aerwhale(level), 3.0f, 3.0f).FireImmune(), MobVoice.Of("aerwhale"), 0xC0E7FD,
            0x879EAA);
        Moa = Add<Moa>("moa", (type, level) => new Moa(level), 0.9f, 2.15f, MobVoice.OfMount("moa"), 0x87BFEF,
            0x7A7A7A).MakeFallProof();
        Fleece.Register();
        AerbunnyKeeper.Register();
        SaddledAnimal.DefineData(FlyingCow.GameType);
        SaddledAnimal.DefineData(Phyg.GameType);
        Animals.Sheepuff.DefineData(Sheepuff.GameType);
        Animals.Aerbunny.DefineData(Aerbunny.GameType);
        Animals.Aerwhale.DefineData(Aerwhale);
        Moas.Moa.DefineData(Moa.GameType);
    }

    private static MobKind Add<T>(string name, EntityType<T>.EntityFactory create, float width, float height,
        MobVoice voice, int shell, int spots) where T : Mob
    {
        return MobRegistry.Add(name, MobRegistry.Build(SpawnGroup.Creature, create, width, height), voice, shell,
            spots);
    }
}
