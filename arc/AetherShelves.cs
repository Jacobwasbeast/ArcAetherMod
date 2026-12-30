using ArcAether.Ground;
using ArcAether.Woods;
using ConsolesForever.Items;

namespace ArcAether;

internal static class AetherShelves
{
    internal static AetherShelf BuildingBlocks { get; } = new("building_blocks");
    internal static AetherShelf DungeonBlocks { get; } = new("dungeon_blocks");
    internal static AetherShelf NaturalBlocks { get; } = new("natural_blocks");

    internal static void Register()
    {
        BuildingBlocks.Register(() => new ItemInstance(SkyrootWood.Planks));
        DungeonBlocks.Register(() => new ItemInstance(Building.AetherMasonry.SentryStone));
        NaturalBlocks.Register(() => new ItemInstance(AetherGround.Grass));
    }
}
