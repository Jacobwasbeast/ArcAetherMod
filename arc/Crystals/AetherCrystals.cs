using Arc.Api.Entity;
using ConsolesForever.Sounds;

namespace ArcAether.Crystals;

internal static class AetherCrystals
{
    private const float CloudWidth = 0.5f;
    private const int Range = 64;
    private const int Updates = 10;

    internal static EntityType<CloudCrystal> Cloud { get; private set; }

    internal static SoundEvent CloudExplode { get; private set; }

    internal static void Register()
    {
        Cloud = AetherRegistry.AddEntity<CloudCrystal>("cloud_crystal", (type, level) => new CloudCrystal(level),
            CloudWidth, Range, Updates);
        CloudExplode = AetherRegistry.AddSound("entity.cloud_crystal.explode");
    }
}
