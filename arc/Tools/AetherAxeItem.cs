using System.Collections.Generic;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Attributes;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Items.Tools;
using ConsolesForever.Levels;

namespace ArcAether.Tools;

public sealed class AetherAxeItem : AxeItem, IAetherTool
{
    private readonly ToolMetal _metal;

    internal AetherAxeItem(ToolMetal metal, float strength, float swing) : base(metal.Tier)
    {
        _metal = metal;
        AttackDamage = strength + metal.Tier.AttackDamageBonus;
        AttackSpeed = swing;
    }

    ToolAbility IAetherTool.Ability => _metal.Ability;

    public override Rarity GetRarity(ItemInstance itemInstance) => _metal.Ability.GetRarity(itemInstance);

    public override bool IsValidRepairItem(ItemInstance itemInstance, ItemInstance repairItem) =>
        _metal.Repairs(repairItem);

    public override InteractionResult UseOn(Player player, Level level, BlockPos pos, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool simulate) =>
        _metal.Ability.UseOn(player, level, pos, hand, simulate)
            ? InteractionResult.Success
            : base.UseOn(player, level, pos, hand, direction, hitX, hitY, hitZ, simulate);

    public override Dictionary<AttributeId, AttributeModifier> GetDefaultAttributeModifiers(EquipmentSlot slot)
    {
        Dictionary<AttributeId, AttributeModifier> modifiers = base.GetDefaultAttributeModifiers(slot);
        if (slot == EquipmentSlot.Mainhand)
            _metal.Ability.AddModifiers(modifiers);
        return modifiers;
    }
}
