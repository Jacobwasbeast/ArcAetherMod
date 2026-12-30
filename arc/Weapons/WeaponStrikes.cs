using System.Collections.Generic;
using Arc.Api.Util;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Attributes;
using ConsolesForever.Entities.Damage;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Items;
using ConsolesForever.Loot;

namespace ArcAether.Weapons;

internal static class WeaponStrikes
{
    internal static float GetExtraDamage(LivingEntity target, DamageSource source) =>
        !target.Level.IsClientSide && FindWeapon(source, out LivingEntity attacker) is { } ability
            ? ability.GetExtraDamage(attacker.GetMainHandItem(), target)
            : 0.0f;

    internal static void AfterDamage(LivingEntity target, DamageSource source, float dealt, float taken,
        bool isBlocked)
    {
        if (taken > 0.0f && FindWeapon(source, out LivingEntity attacker) is { } ability)
            ability.AfterDamage(target, attacker);
    }

    internal static void RepeatDrops(Identifier table, LootTableContext context, List<ItemInstance> drops)
    {
        if (context.DamageSource == null || context.GetEntity(EntityTarget.This) is not LivingEntity target ||
            FindWeapon(context.DamageSource, out _) is not { } ability || !ability.RepeatsDrops(target))
            return;
        for (int i = drops.Count - 1; i >= 0; --i)
            if (ability.Repeats(drops[i]))
                drops.Add(drops[i].Copy());
    }

    internal static void ChangeDamage(ItemInstance weapon, Dictionary<AttributeId, AttributeModifier> modifiers)
    {
        if (weapon.GetItem() is not AetherSwordItem sword ||
            !modifiers.TryGetValue(SharedMonsterAttributes.AttackDamage.GetId(), out AttributeModifier plain))
            return;
        modifiers[SharedMonsterAttributes.AttackDamage.GetId()] = new AttributeModifier(plain.Id,
            sword.Ability.ChangeDamage(weapon, plain.Amount), plain.Operation);
    }

    private static WeaponAbility FindWeapon(DamageSource source, out LivingEntity attacker)
    {
        attacker = source.GetDirectEntity() as LivingEntity;
        return attacker != null && attacker.GetMainHandItem().GetItem() is AetherSwordItem sword &&
               FullSwing.IsFull(attacker)
            ? sword.Ability
            : null;
    }
}
