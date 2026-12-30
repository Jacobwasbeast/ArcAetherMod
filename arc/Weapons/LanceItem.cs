using System.Collections.Generic;
using ArcAether.Gear;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Attributes;
using ConsolesForever.Entities.Mobs;

namespace ArcAether.Weapons;

public sealed class LanceItem : AetherSwordItem
{
    private const double Swing = -2.7;

    internal LanceItem() : base(GearMetal.Valkyrie, WeaponAbility.None)
    {
    }

    internal override bool Sweeps => false;

    public override Dictionary<AttributeId, AttributeModifier> GetDefaultAttributeModifiers(EquipmentSlot slot)
    {
        Dictionary<AttributeId, AttributeModifier> modifiers = base.GetDefaultAttributeModifiers(slot);
        if (slot == EquipmentSlot.Mainhand)
            modifiers[SharedMonsterAttributes.AttackSpeed.GetId()] =
                new AttributeModifier(ModifierId.BaseAttackSpeed, Swing, 0);
        return modifiers;
    }
}
