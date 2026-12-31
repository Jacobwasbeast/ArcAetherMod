using System.Collections.Generic;
using Arc.Api.Entity;
using Arc.Api.Tags;
using ArcAether.Materials;
using ConsolesForever.Entities.Attributes;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Items;

namespace ArcAether.Gear;

internal sealed class GearMetal
{
    private const int WoodLevel = 0;
    private const int StoneLevel = 1;
    private const int IronLevel = 2;
    private const int DiamondLevel = 3;
    private const int ModdedOrdinal = 6;
    private const double ValkyrieReach = 3.5;

    private static readonly ModifierId s_blockReach =
        AttributeModifierIds.Get(AetherRegistry.Id("valkyrie_tool_block_interaction_range"));

    private static readonly ModifierId s_entityReach =
        AttributeModifierIds.Get(AetherRegistry.Id("valkyrie_tool_entity_interaction_range"));

    private readonly Tag<Item> _repairs;
    private readonly bool _isLoot;
    private readonly double _extraReach;

    private GearMetal(string name, int level, int uses, float speed, float damage, int enchantability,
        bool isLoot = false, double extraReach = 0.0)
    {
        Tier = new ItemTier(level, uses, speed, damage, enchantability, ModdedOrdinal);
        _repairs = TagRegistry.Item(AetherRegistry.Id(name + "_repairing"));
        _isLoot = isLoot;
        _extraReach = extraReach;
    }

    internal static GearMetal Skyroot { get; } = new("skyroot", WoodLevel, 59, 2.0f, 0.0f, 15);

    internal static GearMetal Holystone { get; } = new("holystone", StoneLevel, 131, 4.0f, 1.0f, 5);

    internal static GearMetal Zanite { get; } = new("zanite", IronLevel, 250, 6.0f, 2.0f, 14);

    internal static GearMetal Gravitite { get; } = new("gravitite", DiamondLevel, 1561, 8.0f, 3.0f, 10);

    internal static GearMetal Valkyrie { get; } =
        new("valkyrie", DiamondLevel, 1561, 8.0f, 3.0f, 10, true, ValkyrieReach);

    internal static GearMetal Flaming { get; } = new("flaming", DiamondLevel, 502, 8.0f, 3.0f, 10, true);

    internal static GearMetal Lightning { get; } = new("lightning", DiamondLevel, 502, 8.0f, 3.0f, 10, true);

    internal static GearMetal Holy { get; } = new("holy", DiamondLevel, 502, 8.0f, 3.0f, 10, true);

    internal static GearMetal Vampire { get; } = new("vampire", DiamondLevel, 2031, 8.0f, 3.0f, 10, true);

    internal static GearMetal PigSlayer { get; } = new("pig_slayer", IronLevel, 200, 6.0f, 2.0f, 10, true);

    internal static GearMetal KingbdogzHammer { get; } =
        new("hammer_of_kingbdogz", IronLevel, 250, 6.0f, 2.0f, 14, true);

    internal static GearMetal CandyCane { get; } = new("candy_cane", WoodLevel, 32, 12.0f, 0.0f, 22);

    internal ItemTier Tier { get; }

    internal bool Repairs(ItemInstance stack) => _repairs.Contains(stack.GetItem());

    internal Rarity GetRarity(ItemInstance stack)
    {
        if (_isLoot)
            return AetherRarity.Loot;
        return stack.IsEnchanted() ? Rarity.Rare : Rarity.Common;
    }

    internal void AddReach(Dictionary<AttributeId, AttributeModifier> modifiers)
    {
        if (_extraReach <= 0.0)
            return;
        modifiers[SharedMonsterAttributes.BlockReach.GetId()] = new AttributeModifier(s_blockReach, _extraReach, 0);
        modifiers[SharedMonsterAttributes.EntityReach.GetId()] = new AttributeModifier(s_entityReach, _extraReach, 0);
    }
}
