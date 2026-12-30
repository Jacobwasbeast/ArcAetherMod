using Arc.Api.Entity;
using ArcAether.Mobs.Mounts;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Sounds;

namespace ArcAether.Mobs.Animals;

internal static class AetherAnimals
{
    internal static MobKind FlyingCow { get; private set; }
    internal static MobKind Phyg { get; private set; }
    internal static MobKind Sheepuff { get; private set; }
    internal static SoundEvent Milk { get; private set; }
    internal static SoundEvent Shear { get; private set; }

    internal static void Register()
    {
        Milk = MobVoice.Sound("flying_cow", "milk");
        Shear = MobVoice.Sound("sheepuff", "shear");
        FlyingCow = Add<FlyingCow>("flying_cow", (type, level) => new FlyingCow(level), 0.9f, 1.4f,
            MobVoice.OfMount("flying_cow"), 0xD8D8D8, 0xFFD939).MakeFallProof();
        Phyg = Add<Phyg>("phyg", (type, level) => new Phyg(level), 0.9f, 0.9f, MobVoice.OfMount("phyg"), 0xFFC1D0,
            0xFFD939).MakeFallProof();
        Sheepuff = Add<Sheepuff>("sheepuff", (type, level) => new Sheepuff(level), 0.9f, 1.3f,
            MobVoice.OfWalker("sheepuff"), 0xE2FCFF, 0xCB9090);
        Fleece.Register();
        SaddledAnimal.DefineData(FlyingCow.GameType);
        SaddledAnimal.DefineData(Phyg.GameType);
        Animals.Sheepuff.DefineData(Sheepuff.GameType);
    }

    private static MobKind Add<T>(string name, EntityType<T>.EntityFactory create, float width, float height,
        MobVoice voice, int shell, int spots) where T : Mob
    {
        return MobRegistry.Add(name, MobRegistry.Build(SpawnGroup.Creature, create, width, height), voice, shell,
            spots);
    }
}
