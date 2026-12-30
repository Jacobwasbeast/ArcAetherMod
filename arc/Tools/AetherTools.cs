using Arc.Api.Event.Player;
using Arc.Api.Content;
using Arc.Api.Registries;
using ArcAether.Gear;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcAether.Tools;

internal static class AetherTools
{
    private const int SkyrootFuel = 200;
    private const float PickaxeSwing = -2.8f;
    private const float ShovelSwing = -3.0f;
    private const float HeavySwing = 0.3f;

    internal static Item GravititePickaxe { get; private set; }

    internal static void Register()
    {
        FuelRegistry fuels = FuelRegistry.Instance;
        foreach (Item tool in AddSet("skyroot", GearMetal.Skyroot, new SkyrootAbility(), 0.0f, (6.0f, -3.2f),
                     (0.0f, -3.0f)))
            fuels.Add(tool, SkyrootFuel);
        AddSet("holystone", GearMetal.Holystone, new HolystoneAbility(), 0.0f, (7.0f, -3.2f), (-1.0f, -2.0f));
        AddSet("zanite", GearMetal.Zanite, new ZaniteAbility(), 0.0f, (6.0f, -3.1f), (-2.0f, -1.0f));
        GravititePickaxe = AddSet("gravitite", GearMetal.Gravitite, new GravititeAbility(), 0.0f, (5.0f, -3.0f),
            (-3.0f, 0.0f))[0];
        AddSet("valkyrie", GearMetal.Valkyrie, ToolAbility.None, HeavySwing, (5.0f, -3.3f), (-3.0f, -0.3f));
        PlayerBlockBreakEvents.After.Register(AfterBreaking);
    }

    internal static ToolAbility AbilityOf(ItemInstance stack) =>
        stack.GetItem() is IAetherTool tool ? tool.Ability : ToolAbility.None;

    private static Item[] AddSet(string name, GearMetal metal, ToolAbility ability, float slowness,
        (float Strength, float Swing) axe, (float Strength, float Swing) hoe) => new[]
    {
        Add(name + "_pickaxe", new AetherPickaxeItem(metal, ability, PickaxeSwing - slowness)),
        Add(name + "_axe", new AetherAxeItem(metal, ability, axe.Strength, axe.Swing)),
        Add(name + "_shovel", new AetherShovelItem(metal, ability, ShovelSwing - slowness)),
        Add(name + "_hoe", new AetherHoeItem(metal, ability, hoe.Strength, hoe.Swing))
    };

    private static Item Add(string name, Item tool) =>
        AetherRegistry.AddItem(name, tool, AetherShelves.EquipmentAndUtilities);

    private static void AfterBreaking(Level level, Player player, BlockPos pos, BlockState state,
        BlockEntity blockEntity)
    {
        if (!level.IsClientSide)
            AbilityOf(player.GetMainHandItem()).AfterBreaking(level, player, pos, state);
    }
}
