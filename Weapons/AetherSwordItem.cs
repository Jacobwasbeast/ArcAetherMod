using System.Collections.Generic;
using ArcAether.Gear;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Attributes;
using ConsolesForever.Items;
using ConsolesForever.Items.Combat;

namespace ArcAether.Weapons;

public class AetherSwordItem : SwordItem
{
    private readonly GearMetal _metal;

    internal AetherSwordItem(GearMetal metal, WeaponAbility ability) : base(metal.Tier)
    {
        _metal = metal;
        Ability = ability;
    }

    internal WeaponAbility Ability { get; }

    internal virtual bool Sweeps => true;

    public override Rarity GetRarity(ItemInstance itemInstance) => _metal.GetRarity(itemInstance);

    public override bool IsValidRepairItem(ItemInstance itemInstance, ItemInstance repairItem) =>
        _metal.Repairs(repairItem);

    public override bool HurtEnemy(ItemInstance itemInstance, LivingEntity target, LivingEntity attacker)
    {
        if (!target.Level.IsClientSide && FullSwing.IsFull(attacker))
            Ability.Strike(itemInstance, target, attacker);
        return base.HurtEnemy(itemInstance, target, attacker);
    }

    public override Dictionary<AttributeId, AttributeModifier> GetDefaultAttributeModifiers(EquipmentSlot slot)
    {
        Dictionary<AttributeId, AttributeModifier> modifiers = base.GetDefaultAttributeModifiers(slot);
        if (slot == EquipmentSlot.Mainhand)
            _metal.AddReach(modifiers);
        return modifiers;
    }
}
