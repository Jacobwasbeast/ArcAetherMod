using System.Collections.Generic;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;

namespace ArcAether.Feats;

internal static class FoundItems
{
    private static readonly Dictionary<Item, List<FeatMark>> s_marks = new();

    internal static void Add(string item, FeatMark mark)
    {
        Item key = AetherRegistry.FindItem(item);
        if (!s_marks.TryGetValue(key, out List<FeatMark> marks))
            s_marks.Add(key, marks = new List<FeatMark>());
        marks.Add(mark);
    }

    internal static void Search(Player player)
    {
        for (uint slot = 0; slot < player.Inventory.GetContainerSize(); ++slot)
        {
            ItemInstance stack = player.Inventory.GetItem(slot);
            if (stack.IsEmpty() || !s_marks.TryGetValue(stack.GetItem(), out List<FeatMark> marks))
                continue;
            foreach (FeatMark mark in marks)
                mark.Give(player);
        }
    }
}
