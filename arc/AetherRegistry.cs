using System.Collections.Generic;
using Arc.Api.BlockEntities;
using Arc.Api.ObjectBuilder;
using Arc.Api.Registries;
using Arc.Api.Util;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Items;

namespace ArcAether;

internal static class AetherRegistry
{
    private static readonly HashSet<Block> s_blocks = new();
    private static readonly HashSet<Item> s_items = new();

    internal static Identifier Id(string name) => new(AetherMod.Id, name);

    internal static bool Owns(Block block) => s_blocks.Contains(block);

    internal static bool Owns(Item item) => s_items.Contains(item);

    internal static T AddBlock<T>(string name, T block, ArcBlockSettings settings) where T : Block
    {
        s_blocks.Add(block);
        return Registry.Register(Registry.Blocks, AetherMod.Id + ":" + name, settings.Apply(block));
    }

    internal static BlockEntityType<T> AddType<T>(string name, BlockEntityType<T>.Factory create,
        params Block[] blocks) where T : BlockEntity
    {
        return Registry.Register(Registry.BlockEntityTypes, AetherMod.Id + ":" + name,
            ArcBlockEntityTypeBuilder.Create(create, blocks).Build());
    }

    internal static T AddItem<T>(string name, T item, AetherShelf shelf) where T : Item
    {
        s_items.Add(item);
        shelf.Add(item);
        return Registry.Register(Registry.Items, AetherMod.Id + ":" + name, item);
    }
}
