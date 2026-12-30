using Arc.Api.Client.Models;
using ArcAether.Building;
using ConsolesForever.Blocks.Building;
using ConsolesForever.Items;

namespace ArcAether.Rendering;

internal static class WallIcons
{
    private const string Folder = "item/";

    internal static void Register()
    {
        foreach (WallBlock wall in StoneFamily.Walls)
        {
            Item item = Item.ByBlock(wall);
            ItemModelRegistry.RegisterModel(item, AetherRegistry.Id(Folder + Item.ItemRegistry.GetKey(item).Path));
        }
    }
}
