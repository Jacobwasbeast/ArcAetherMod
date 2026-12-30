using Arc.Api.Tags;
using ConsolesForever.Items;

namespace ArcAether.Tools;

internal sealed class ToolMetal
{
    private const int WoodLevel = 0;
    private const int StoneLevel = 1;
    private const int IronLevel = 2;
    private const int DiamondLevel = 3;
    private const int ModdedOrdinal = 6;

    private readonly Tag<Item> _repairs;

    private ToolMetal(string name, ItemTier tier, ToolAbility ability)
    {
        Tier = tier;
        Ability = ability;
        _repairs = TagRegistry.Item(AetherRegistry.Id(name + "_repairing"));
    }

    internal static ToolMetal Skyroot { get; } =
        new("skyroot", Make(WoodLevel, 59, 2.0f, 0.0f, 15), new SkyrootAbility());

    internal static ToolMetal Holystone { get; } =
        new("holystone", Make(StoneLevel, 131, 4.0f, 1.0f, 5), new HolystoneAbility());

    internal static ToolMetal Zanite { get; } =
        new("zanite", Make(IronLevel, 250, 6.0f, 2.0f, 14), new ZaniteAbility());

    internal static ToolMetal Gravitite { get; } =
        new("gravitite", Make(DiamondLevel, 1561, 8.0f, 3.0f, 10), new GravititeAbility());

    internal static ToolMetal Valkyrie { get; } =
        new("valkyrie", Make(DiamondLevel, 1561, 8.0f, 3.0f, 10), new ValkyrieAbility());

    internal ItemTier Tier { get; }

    internal ToolAbility Ability { get; }

    internal bool Repairs(ItemInstance stack) => _repairs.Contains(stack.GetItem());

    private static ItemTier Make(int level, int uses, float speed, float damage, int enchantability) =>
        new(level, uses, speed, damage, enchantability, ModdedOrdinal);
}
