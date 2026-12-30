using Arc.Api.Client.Models;
using Arc.Api.Util;
using ArcAether.Weapons;
using ConsolesForever.Entities;
using ConsolesForever.Items;

namespace ArcAether.Rendering;

internal static class PulledItems
{
    private const float TicksPerPull = 20.0f;

    internal static void Register()
    {
        Item bow = AetherWeapons.PhoenixBow;
        ItemModelRegistry.RegisterPredicate(bow, new Identifier("minecraft:pull"), (stack, level, holder) =>
            IsPulling(stack, holder) ? holder.GetTicksUsingItem() / TicksPerPull : 0.0f);
        ItemModelRegistry.RegisterPredicate(bow, new Identifier("minecraft:pulling"), (stack, level, holder) =>
            IsPulling(stack, holder) ? 1.0f : 0.0f);
    }

    private static bool IsPulling(ItemInstance stack, LivingEntity holder) =>
        holder != null && holder.IsUsingItem() && holder.UseItem == stack;
}
