using Arc.Api.Entity;
using ConsolesForever.Sounds;

namespace ArcAether.Crystals;

internal static class AetherCrystals
{
    private const float CloudWidth = 0.5f;
    private const float ThunderWidth = 0.7f;
    private const int Range = 64;
    private const int Updates = 10;
    private const int HomingUpdates = 2;

    internal static EntityType<CloudCrystal> Cloud { get; private set; }

    internal static EntityType<ThunderCrystal> Thunder { get; private set; }
    internal static SoundEvent CloudExplode { get; private set; }
    internal static SoundEvent ThunderExplode { get; private set; }

    internal static void Register()
    {
        Cloud = AetherRegistry.AddEntity<CloudCrystal>("cloud_crystal", (type, level) => new CloudCrystal(level),
            CloudWidth, Range, Updates);
        Thunder = AetherRegistry.AddEntity<ThunderCrystal>("thunder_crystal",
            (type, level) => new ThunderCrystal(level), ThunderWidth, Range, HomingUpdates);
        ThunderExplode = AetherRegistry.AddSound("entity.thunder_crystal.explode");
        CloudExplode = AetherRegistry.AddSound("entity.cloud_crystal.explode");
    }
}
