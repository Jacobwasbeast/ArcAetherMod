using System.Collections.Generic;
using Arc.Api.Loot;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Loot;
using ConsolesForever.Loot.Conditions;
using ConsolesForever.Loot.Functions;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcAether.Machines;

internal sealed class BlockNameFunction : LootItemFunction
{
    private BlockNameFunction(List<ILootItemCondition> conditions) : base(conditions)
    {
    }

    internal static void Register() => LootFunctionRegistry.Register(AetherRegistry.Id("copy_name"),
        data => new BlockNameFunction(data.Conditions));

    public override ItemInstance Apply(ItemInstance item, Random random, LootTableContext context)
    {
        if (context.BlockEntity is INameable block && block.HasCustomName())
            item.SetHoverName(block.GetCustomName());
        return item;
    }
}
