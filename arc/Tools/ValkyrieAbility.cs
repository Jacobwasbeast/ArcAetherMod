using System.Collections.Generic;
using Arc.Api.Entity;
using ArcAether.Materials;
using ConsolesForever.Entities.Attributes;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Items;

namespace ArcAether.Tools;

internal sealed class ValkyrieAbility : ToolAbility
{
    private const double ExtraReach = 3.5;

    private static readonly ModifierId s_blocks =
        AttributeModifierIds.Get(AetherRegistry.Id("valkyrie_tool_block_interaction_range"));

    private static readonly ModifierId s_entities =
        AttributeModifierIds.Get(AetherRegistry.Id("valkyrie_tool_entity_interaction_range"));

    internal override Rarity GetRarity(ItemInstance stack) => AetherRarity.Loot;

    internal override void AddModifiers(Dictionary<AttributeId, AttributeModifier> modifiers)
    {
        modifiers[SharedMonsterAttributes.BlockReach.GetId()] = new AttributeModifier(s_blocks, ExtraReach, 0);
        modifiers[SharedMonsterAttributes.EntityReach.GetId()] = new AttributeModifier(s_entities, ExtraReach, 0);
    }
}
