using ConsolesForever.Entities;
using ConsolesForever.Entities.Damage;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;

namespace ArcAether.Armour;

internal static class WornArmour
{
    internal static void Tick(LivingEntity wearer)
    {
        FindAbility(wearer).Tick(wearer);
        if (!wearer.Level.IsClientSide && wearer is Player player)
            PhoenixCooling.Tick(player);
    }

    internal static ArmourAbility FindAbility(LivingEntity wearer) =>
        wearer.GetItemSlot(EquipmentSlot.Feet).GetItem() is AetherArmourItem boots && HasSet(wearer, boots.Metal)
            ? boots.Metal.Ability
            : ArmourAbility.None;

    internal static bool AllowDamage(LivingEntity wearer, DamageSource source, float amount) =>
        !source.Fire || !FindAbility(wearer).StopsFire;

    internal static bool Steers(LivingEntity wearer) =>
        wearer is Player player ? player.IsLocalPlayer() : !wearer.Level.IsClientSide;

    internal static bool HasAny(LivingEntity wearer, ArmourMetal metal)
    {
        foreach (EquipmentSlot slot in metal.Slots)
            if (Is(wearer.GetItemSlot(slot), metal))
                return true;
        return false;
    }

    internal static bool Is(ItemInstance stack, ArmourMetal metal) =>
        stack.GetItem() is AetherArmourItem armour && armour.Metal == metal;

    private static bool HasSet(LivingEntity wearer, ArmourMetal metal)
    {
        foreach (EquipmentSlot slot in metal.Slots)
            if (!Is(wearer.GetItemSlot(slot), metal))
                return false;
        return true;
    }
}
