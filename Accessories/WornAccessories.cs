using Arc.Api.Tags;
using ArcCurios;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Damage;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcAether.Accessories;

internal static class WornAccessories
{
    private const int DigsPerWear = 6;

    internal static ItemInstance Find(Player player, Item item)
    {
        CurioInventory worn = Curios.Of(player);
        for (int slot = 0; slot < worn.Size; ++slot)
            if (worn.GetItem((uint)slot).GetItem() == item)
                return worn.GetItem((uint)slot);
        return ItemInstance.Empty;
    }

    internal static bool HasAny(Player player, Tag<Item> items)
    {
        CurioInventory worn = Curios.Of(player);
        for (int slot = 0; slot < worn.Size; ++slot)
        {
            if (items.Contains(worn.GetItem((uint)slot).GetItem()))
                return true;
        }

        return false;
    }

    internal static void Tick(Player player)
    {
        LongStride.Shorten(player);
        CurioInventory worn = Curios.Of(player);
        for (int slot = 0; slot < worn.Size; ++slot)
            if (worn.GetItem((uint)slot) is { } stack && stack.GetItem() is AccessoryItem accessory)
                accessory.Ability.Tick(player, stack);
        if (!player.Level.IsClientSide)
            InvisibilityCloak.Tick(player);
    }

    internal static float ChangeSpeed(Player player, float speed)
    {
        CurioInventory worn = Curios.Of(player);
        for (int slot = 0; slot < worn.Size; ++slot)
            if (worn.GetItem((uint)slot) is { } stack && stack.GetItem() is AccessoryItem accessory)
                speed = accessory.Ability.ChangeSpeed(stack, speed);
        return speed;
    }

    internal static void AfterDigging(Level level, Player player, BlockPos pos, BlockState state,
        BlockEntity blockEntity)
    {
        if (level.IsClientSide || state.GetDestroySpeed(level, pos) <= 0.0f)
            return;
        CurioInventory worn = Curios.Of(player);
        for (int slot = 0; slot < worn.Size; ++slot)
            if (worn.GetItem((uint)slot) is { } stack && stack.GetItem() is AccessoryItem accessory &&
                accessory.Ability.WearsByDigging && player.GetRandom().NextInt(DigsPerWear) == 0)
                stack.HurtAndBreak(1, player);
    }

    internal static bool AllowDamage(LivingEntity wearer, DamageSource source, float amount) =>
        source != DamageSource.HotFloor || wearer is not Player player || !HasCoolFeet(player);

    private static bool HasCoolFeet(Player player)
    {
        CurioInventory worn = Curios.Of(player);
        for (int slot = 0; slot < worn.Size; ++slot)
            if (worn.GetItem((uint)slot).GetItem() is AccessoryItem accessory && accessory.Ability.CoolsFeet)
                return true;
        return false;
    }
}
