using ConsolesForever.Items;

namespace ArcAether.Mobs.Moas;

internal sealed class MoaBreed
{
    internal MoaBreed(string name, string saddle, int jumps, int weight, int shell)
    {
        Id = AetherMod.Id + ":" + name;
        Coat = "moa/" + name + "_moa";
        Saddle = "moa/" + saddle;
        Jumps = jumps;
        Weight = weight;
        Shell = shell;
        Egg = AetherRegistry.AddItem(name + "_moa_egg", new MoaEggItem(this), AetherShelves.EquipmentAndUtilities);
    }

    internal string Id { get; }
    internal string Coat { get; }
    internal string Saddle { get; }
    internal int Jumps { get; }
    internal int Weight { get; }
    internal int Shell { get; }
    internal Item Egg { get; }
}
