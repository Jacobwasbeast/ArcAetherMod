using Arc.Api.Entity;
using ConsolesForever.Sounds;

namespace ArcAether.Crystals;

internal static class AetherCrystals
{
    private const float CloudWidth = 0.5f;
    private const float ThunderWidth = 0.7f;
    private const float FireWidth = 0.85f;
    private const float IceWidth = 1.2f;
    private const int Range = 64;
    private const int Updates = 10;
    private const int HomingUpdates = 2;

    internal static EntityType<CloudCrystal> Cloud { get; private set; }

    internal static EntityType<ThunderCrystal> Thunder { get; private set; }

    internal static EntityType<FireCrystal> Fire { get; private set; }

    internal static EntityType<IceCrystal> Ice { get; private set; }
    internal static SoundEvent CloudExplode { get; private set; }
    internal static SoundEvent ThunderExplode { get; private set; }

    internal static SoundEvent FireExplode { get; private set; }

    internal static SoundEvent IceExplode { get; private set; }

    internal static void Register()
    {
        Cloud = AetherRegistry.AddEntity<CloudCrystal>("cloud_crystal", (type, level) => new CloudCrystal(level),
            CloudWidth, Range, Updates);
        Thunder = AetherRegistry.AddEntity<ThunderCrystal>("thunder_crystal",
            (type, level) => new ThunderCrystal(level), ThunderWidth, Range, HomingUpdates);
        Fire = AetherRegistry.AddEntity<FireCrystal>("fire_crystal", (type, level) => new FireCrystal(level),
            FireWidth, Range, Updates);
        Ice = AetherRegistry.AddEntity<IceCrystal>("ice_crystal", (type, level) => new IceCrystal(level), IceWidth,
            Range, Updates);
        FireExplode = AetherRegistry.AddSound("entity.fire_crystal.explode");
        IceExplode = AetherRegistry.AddSound("entity.ice_crystal.explode");
        ThunderExplode = AetherRegistry.AddSound("entity.thunder_crystal.explode");
        CloudExplode = AetherRegistry.AddSound("entity.cloud_crystal.explode");
    }
}
