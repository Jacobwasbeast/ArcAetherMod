using System.Collections.Generic;
using ArcAether.Gear;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Attributes;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Items.Tools;
using ConsolesForever.Levels;
using ArcAether.Feats;

namespace ArcAether.Tools;

public sealed class AetherHoeItem : HoeItem, IAetherTool
{
    private readonly GearMetal _metal;
    private readonly ToolAbility _ability;

    internal AetherHoeItem(GearMetal metal, ToolAbility ability, float strength, float swing)
        : base(metal.Tier)
    {
        _metal = metal;
        _ability = ability;
        AttackDamage = strength + metal.Tier.AttackDamageBonus;
        AttackSpeed = swing;
    }

    ToolAbility IAetherTool.Ability => _ability;

    public override Rarity GetRarity(ItemInstance itemInstance) => _metal.GetRarity(itemInstance);

    public override bool IsValidRepairItem(ItemInstance itemInstance, ItemInstance repairItem) =>
        _metal.Repairs(repairItem);

    public override InteractionResult UseOn(Player player, Level level, BlockPos pos, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool simulate)
    {
        if (_ability.UseOn(player, level, pos, hand, simulate))
            return InteractionResult.Success;
        InteractionResult result = base.UseOn(player, level, pos, hand, direction, hitX, hitY, hitZ, simulate);
        if (_metal == GearMetal.Valkyrie && !simulate && result == InteractionResult.Success)
            AetherFeats.FieldTilled.Give(player);
        return result;
    }

    public override Dictionary<AttributeId, AttributeModifier> GetDefaultAttributeModifiers(EquipmentSlot slot)
    {
        Dictionary<AttributeId, AttributeModifier> modifiers = base.GetDefaultAttributeModifiers(slot);
        if (slot == EquipmentSlot.Mainhand)
            _metal.AddReach(modifiers);
        return modifiers;
    }
}
