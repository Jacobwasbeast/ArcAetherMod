using ConsolesForever.Entities.Players;
using ConsolesForever.Items;

namespace ArcAether.Parachutes;

internal static class SpareParachutes
{
    private const double SafeFall = -1.5;

    internal static void Tick(Player player)
    {
        if (player.Level.IsClientSide || player.Yd >= SafeFall || player.Abilities.Instabuild ||
            player.IsSneaking() || player.IsFallFlying() || player.IsPassenger())
            return;
        for (int slot = 0; slot < player.Inventory.Items.Size(); ++slot)
        {
            ItemInstance stack = player.Inventory.Items[slot];
            if (stack.GetItem() is not ParachuteItem parachute)
                continue;
            parachute.Open(player.Level, player, stack);
            return;
        }
    }
}
