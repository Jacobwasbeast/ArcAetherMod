using ConsolesForever.Items.Materials;

namespace ArcAether.Records;

internal static class AetherRecords
{
    private static readonly string[] s_names =
    {
        "aether_tune", "ascending_dawn", "chinchilla", "high", "klepto", "sliders_wrath"
    };

    internal static void Register()
    {
        foreach (string name in s_names)
            AetherRegistry.AddItem("music_disc_" + name,
                new RecordItem(name, "jukebox_song.aether." + name, AetherRegistry.AddSound("item.music_disc." + name)),
                AetherShelves.EquipmentAndUtilities);
    }
}
