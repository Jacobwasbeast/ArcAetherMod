using Arc.Api.ObjectBuilder;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Building;
using ConsolesForever.Items;

namespace ArcAether.Building;

internal static class BuildingBlocks
{
    internal static T Add<T>(string name, T block, ArcBlockSettings settings, AetherShelf shelf) where T : Block
    {
        return Add(name, block, new BlockItem(block), settings, shelf);
    }

    internal static T Add<T>(string name, T block, Item item, ArcBlockSettings settings, AetherShelf shelf)
        where T : Block
    {
        AetherRegistry.AddBlock(name, block, settings);
        AetherRegistry.AddItem(name, item, shelf);
        Item.MapBlockItem(block, AetherRegistry.Id(name).ToString());
        return block;
    }

    internal static Block AddCube(string name, ArcBlockSettings settings, AetherShelf shelf)
    {
        return Add(name, new Block(settings.GetMaterial()), settings, shelf);
    }

    internal static StairBlock AddStairs(string name, Block full, ArcBlockSettings settings)
    {
        return Add(name, new StairBlock(full.DefaultBlockState), settings, AetherShelves.BuildingBlocks);
    }

    internal static WallBlock AddWall(string name, Block full, ArcBlockSettings settings)
    {
        return Add(name, new WallBlock(full), settings, AetherShelves.BuildingBlocks);
    }

    internal static SlabBlock AddSlab(string name, MaterialColor color, ArcBlockSettings settings)
    {
        var half = new SlabBlock(settings.GetMaterial(), color, LegacyFamily.None, 0);
        AddSlab(name, half, new SlabBlock(half, null), new SlabBlockItem(half), settings);
        return half;
    }

    internal static void AddSlab(string name, SlabBlock half, SlabBlock whole, Item item, ArcBlockSettings settings)
    {
        AetherRegistry.AddBlock(name, half, settings);
        AetherRegistry.AddBlock("double_" + name, whole, settings);
        whole.SetIdentity(AetherMod.Id + ":" + name, "");
        AetherRegistry.AddItem(name, item, AetherShelves.BuildingBlocks);
    }
}
