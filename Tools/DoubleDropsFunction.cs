using System;
using System.Collections.Generic;
using Arc.Api.Loot;
using ArcAether.Ground;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Items.Enchantments;
using ConsolesForever.Loot;
using ConsolesForever.Loot.Conditions;
using ConsolesForever.Loot.Functions;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcAether.Tools;

internal sealed class DoubleDropsFunction : LootItemFunction
{
    private DoubleDropsFunction(List<ILootItemCondition> conditions) : base(conditions)
    {
    }

    internal static void Register() =>
        LootFunctionRegistry.Register(AetherRegistry.Id("double_drops"),
            data => new DoubleDropsFunction(data.Conditions));

    public override ItemInstance Apply(ItemInstance item, Random random, LootTableContext context)
    {
        if (IsDoubled(context))
            item.SetCount(item.GetCount() * 2);
        return item;
    }

    private static bool IsDoubled(LootTableContext context)
    {
        if (context.BlockState == null || !context.BlockState.HasProperty(DoubleDrops.Property) ||
            !context.BlockState.GetValue(DoubleDrops.Property) || context.KillerEntity == null ||
            !context.KillerEntity.TryGetTarget(out Player player))
            return false;
        return AetherTools.AbilityOf(context.Tool).DoublesDrops && ToolFit.Harvests(player, context.BlockState) &&
               EnchantmentHelper.GetItemEnchantmentLevel(Enchantments.SilkTouch, context.Tool) == 0;
    }
}
