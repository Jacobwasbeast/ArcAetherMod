using Arc.Api.Client.Models;
using Arc.Api.Client.Rendering;
using Arc.Api.Util;
using ArcAether.Dungeons;
using ConsolesForever.Blocks;
using ConsolesForever.Items;

namespace ArcAether.Rendering.Dungeons;

internal static class DungeonRendering
{
    internal static void Register()
    {
        var treasure = new TreasureChestRenderer();
        var mimic = new ChestMimicRenderer();
        BlockEntityRendererRegistry.Instance.Register(AetherDungeons.TreasureChestType, dispatcher => treasure);
        BlockEntityRendererRegistry.Instance.Register(AetherDungeons.ChestMimicType, dispatcher => mimic);
        DrawItem(AetherDungeons.TreasureChest, "treasure_chest",
            (renderer, stack, holder, transform, alpha, leftHand) => treasure.DrawItem());
        DrawItem(AetherDungeons.ChestMimic, "chest_mimic",
            (renderer, stack, holder, transform, alpha, leftHand) => mimic.DrawItem());
    }

    private static void DrawItem(Block block, string name, BuiltinItemRendererRegistry.Renderer draw)
    {
        Item item = Item.ByBlock(block);
        ItemModelRegistry.RegisterModel(item, new Identifier(AetherMod.Id, "item/" + name));
        BuiltinItemRendererRegistry.Register(item, draw);
    }
}
