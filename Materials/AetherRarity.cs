using ConsolesForever.Items;
using ConsolesForever.Packs;

namespace ArcAether.Materials;

internal static class AetherRarity
{
    private const int Weight = 2;

    internal static Rarity Loot { get; } = new(MinecraftColour.HTMLColorA, "Loot", Weight);
}
