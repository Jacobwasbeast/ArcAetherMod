using ArcAether.Lore;
using ArcAether.Parachutes;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;

namespace ArcAether.Feats;

internal static class StartingGifts
{
    internal static void Give(Player player)
    {
        Give(player, ParachuteKind.Golden.Item);
        Give(player, BookOfLore.Item);
    }

    private static void Give(Player player, Item item)
    {
        var gift = new ItemInstance(item);
        if (!player.Inventory.Add(gift))
            player.Drop(gift, false);
    }
}
