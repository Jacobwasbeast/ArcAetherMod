using System;
using ArcAether.Weapons;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Attributes;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Entities.Projectiles;
using ConsolesForever.Items;

namespace ArcAether.Combat;

internal static class OutsideGear
{
    private const double StrongHitCurve = 0.6;
    private const double WeakHitCurve = 1.6;
    private const float ArmourShare = 1.0f / 15.0f;

    private static readonly string s_namespace = AetherMod.Id + ":";

    private static readonly EquipmentSlot[] s_armour =
    {
        EquipmentSlot.Head, EquipmentSlot.Chest, EquipmentSlot.Legs, EquipmentSlot.Feet
    };

    internal static float ChangeDamage(LivingEntity target, Entity source, float damage)
    {
        if (source == null || target.Level.IsClientSide)
            return damage;
        if (IsFromAether(target) && IsOutsideWeapon(source))
            damage = (float)Math.Max(Math.Pow(damage, damage > 1.0f ? StrongHitCurve : WeakHitCurve), 1.0);
        return IsFromAether(source) ? damage + GetArmourGap(target) : damage;
    }

    private static bool IsFromAether(Entity entity) =>
        entity.GetEncodeId()?.StartsWith(s_namespace, StringComparison.Ordinal) == true;

    private static bool IsOutsideWeapon(Entity source)
    {
        if (source is not LivingEntity attacker)
            return source is IProjectile or Fireball && !IsFromAether(source) &&
                   !(source is Arrow arrow && PhoenixArrows.Is(arrow));
        ItemInstance held = attacker.GetMainHandItem();
        return !held.IsEmpty() && !AetherRegistry.Owns(held.GetItem()) &&
               attacker.GetAttribute(SharedMonsterAttributes.AttackDamage) is { } strength &&
               Sum(held, EquipmentSlot.Mainhand, SharedMonsterAttributes.AttackDamage.GetId()) >
               strength.GetBaseValue();
    }

    private static float GetArmourGap(LivingEntity target)
    {
        double armour = 0.0;
        foreach (EquipmentSlot slot in s_armour)
        {
            ItemInstance worn = target.GetItemSlot(slot);
            if (!worn.IsEmpty() && !AetherRegistry.Owns(worn.GetItem()))
                armour += Sum(worn, slot, SharedMonsterAttributes.Armor.GetId());
        }

        return (float)armour * ArmourShare;
    }

    private static double Sum(ItemInstance stack, EquipmentSlot slot, AttributeId attribute) =>
        stack.GetAttributeModifiers(slot).TryGetValue(attribute, out AttributeModifier modifier)
            ? modifier.Amount
            : 0.0;
}
