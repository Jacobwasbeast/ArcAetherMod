using System;
using ArcAether.Materials;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;

namespace ArcAether.Mobs.Monsters.Bosses;

internal static class VictoryMedals
{
    internal static int Count(Inventory inventory)
    {
        int count = 0;
        for (uint slot = 0; slot < inventory.GetContainerSize(); slot++)
            if (inventory.GetItem(slot) is { } stack && stack.GetItem() == AetherTreasures.VictoryMedal)
                count += stack.GetCount();
        return count;
    }

    internal static bool Take(Inventory inventory, int price)
    {
        if (Count(inventory) < price)
            return false;
        for (uint slot = 0; slot < inventory.GetContainerSize() && price > 0; slot++)
        {
            ItemInstance stack = inventory.GetItem(slot);
            if (stack.GetItem() != AetherTreasures.VictoryMedal)
                continue;
            int paid = Math.Min(price, stack.GetCount());
            stack.Shrink(paid);
            price -= paid;
        }

        inventory.SetChanged();
        return true;
    }
}
