using ConsolesForever.Sounds;

namespace ArcAether.Accessories;

internal static class AccessorySounds
{
    private const string Prefix = "item.accessory.equip_";

    internal static SoundEvent Generic { get; } = AetherRegistry.AddSound(Prefix + "generic");

    internal static SoundEvent Cape { get; } = AetherRegistry.AddSound(Prefix + "cape");

    internal static SoundEvent Get(string name) => AetherRegistry.AddSound(Prefix + name.Replace("golden", "gold"));
}
