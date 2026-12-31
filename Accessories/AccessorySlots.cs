using Arc.Api.Util;
using ArcCurios;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Items.Enchantments;

namespace ArcAether.Accessories;

internal static class AccessorySlots
{
    private const int Pairs = 2;
    private const int CapeOrder = 65;
    private const int ShieldOrder = 125;

    internal static Identifier Cape { get; } = AetherRegistry.Id("cape");

    internal static Identifier Shield { get; } = AetherRegistry.Id("shield");

    internal static void Request()
    {
        Curios.RequestSlot(CurioSlots.Necklace);
        Curios.RequestSlot(Cape, 1, CapeOrder);
        Curios.RequestSlot(Shield, 1, ShieldOrder);
        Curios.RequestSlot(CurioSlots.Hands);
        Curios.RequestSlot(CurioSlots.Ring, Pairs);
        Curios.RequestSlot(CurioSlots.Charm, Pairs);
    }

    internal static int Find(Player player, Item item)
    {
        CurioInventory worn = Curios.Of(player);
        var stack = new ItemInstance(item);
        int taken = -1;
        for (int slot = 0; slot < worn.Size; ++slot)
        {
            if (!worn.TypeAt(slot).Accepts(stack))
                continue;
            ItemInstance current = worn.GetItem((uint)slot);
            if (current.IsEmpty())
                return slot;
            if (taken < 0 && !EnchantmentHelper.HasBindingCurse(current))
                taken = slot;
        }

        return taken;
    }
}
